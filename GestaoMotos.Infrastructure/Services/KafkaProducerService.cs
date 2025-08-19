using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace GestaoMotos.Infrastructure.Services
{
    public interface IKafkaProducerService
    {
        Task PublicarEventoMotoCadastrada(string motoId, int ano, string modelo, string placa);
    }

    public class KafkaProducerService : IKafkaProducerService
    {
        private readonly IProducer<string, string> _producer;
        private readonly string _topicName;

        public KafkaProducerService(IConfiguration configuration)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"]
            };

            _producer = new ProducerBuilder<string, string>(config).Build();
            _topicName = configuration["Kafka:TopicName"] ?? "moto-cadastrada";
        }

        public async Task PublicarEventoMotoCadastrada(string motoId, int ano, string modelo, string placa)
        {
            var evento = new
            {
                MotoId = motoId,
                Ano = ano,
                Modelo = modelo,
                Placa = placa,
                DataEvento = DateTime.UtcNow
            };

            var mensagem = JsonSerializer.Serialize(evento);

            try
            {
                var result = await _producer.ProduceAsync(_topicName, new Message<string, string>
                {
                    Key = motoId,
                    Value = mensagem
                });

                Console.WriteLine($"Evento publicado: {result.TopicPartitionOffset}");
            }
            catch (ProduceException<string, string> ex)
            {
                Console.WriteLine($"Erro ao publicar evento: {ex.Error.Reason}");
                throw;
            }
        }

        public void Dispose()
        {
            _producer?.Dispose();
        }
    }
}

