using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;
using GestaoMotos.Infrastructure.Data;
using GestaoMotos.Domain.Entities;

namespace GestaoMotos.Infrastructure.Services
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConsumer<string, string> _consumer;
        private readonly string _topicName;

        public KafkaConsumerService(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;

            var config = new ConsumerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"],
                GroupId = configuration["Kafka:GroupId"],
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            _consumer = new ConsumerBuilder<string, string>(config).Build();
            _topicName = configuration["Kafka:TopicName"] ?? "moto-cadastrada";
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _consumer.Subscribe(_topicName);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var consumeResult = _consumer.Consume(stoppingToken);

                        if (consumeResult?.Message?.Value != null)
                        {
                            await ProcessarMensagem(consumeResult.Message.Value);
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        Console.WriteLine($"Erro ao consumir mensagem: {ex.Error.Reason}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Erro inesperado: {ex.Message}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Esperado quando o serviço é cancelado
            }
            finally
            {
                _consumer.Close();
            }
        }

        private async Task ProcessarMensagem(string mensagem)
        {
            try
            {
                var evento = JsonSerializer.Deserialize<EventoMotoCadastrada>(mensagem);

                if (evento != null && evento.Ano == 2024)
                {
                    using var scope = _serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<GestaoMotosDbContext>();

                    var notificacao = new Notificacao
                    {
                        MotoId = evento.MotoId,
                        Mensagem = $"Nova moto do ano 2024 cadastrada: {evento.Modelo} - {evento.Placa}",
                        DataCriacao = DateTime.UtcNow,
                        Processada = false
                    };

                    context.Notificacoes.Add(notificacao);
                    await context.SaveChangesAsync();

                    Console.WriteLine($"Notificação salva para moto {evento.MotoId} do ano 2024");
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Erro ao deserializar mensagem: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao processar mensagem: {ex.Message}");
            }
        }

        public override void Dispose()
        {
            _consumer?.Dispose();
            base.Dispose();
        }
    }

    public class EventoMotoCadastrada
    {
        public string MotoId { get; set; } = string.Empty;
        public int Ano { get; set; }
        public string Modelo { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public DateTime DataEvento { get; set; }
    }
}

