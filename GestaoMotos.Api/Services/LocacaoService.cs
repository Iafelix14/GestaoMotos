namespace GestaoMotos.Api.Services
{
    public interface ILocacaoService
    {
        decimal ObterValorDiaria(int plano);
        bool ValidarPlano(int plano);
        decimal CalcularValorTotal(int plano, DateTime dataInicio, DateTime dataTermino, DateTime? dataDevolucao = null);
    }

    public class LocacaoService : ILocacaoService
    {
        private readonly Dictionary<int, decimal> _planosValores = new()
        {
            { 7, 30.00m },
            { 15, 28.00m },
            { 30, 22.00m },
            { 45, 20.00m },
            { 50, 18.00m }
        };

        public decimal ObterValorDiaria(int plano)
        {
            return _planosValores.GetValueOrDefault(plano, 0);
        }

        public bool ValidarPlano(int plano)
        {
            return _planosValores.ContainsKey(plano);
        }

        public decimal CalcularValorTotal(int plano, DateTime dataInicio, DateTime dataTermino, DateTime? dataDevolucao = null)
        {
            if (!ValidarPlano(plano))
                return 0;

            var valorDiaria = ObterValorDiaria(plano);
            var diasPlano = plano;
            var valorBase = valorDiaria * diasPlano;

            // Se não há devolução, retorna apenas o valor base
            if (!dataDevolucao.HasValue)
                return valorBase;

            var diasUtilizados = (dataDevolucao.Value.Date - dataInicio.Date).Days + 1;
            var diasPrevistos = (dataTermino.Date - dataInicio.Date).Days + 1;

            // Devolução no prazo
            if (diasUtilizados == diasPrevistos)
                return valorBase;

            // Devolução antecipada - aplicar multa
            if (diasUtilizados < diasPrevistos)
            {
                var diasNaoUtilizados = diasPrevistos - diasUtilizados;
                var valorDiasUtilizados = valorDiaria * diasUtilizados;
                var valorDiasNaoUtilizados = valorDiaria * diasNaoUtilizados;

                // Calcular multa baseada no plano
                var percentualMulta = plano switch
                {
                    7 => 0.20m,   // 20%
                    15 => 0.40m,  // 40%
                    _ => 0.20m    // 20% para outros planos
                };

                var multa = valorDiasNaoUtilizados * percentualMulta;
                return valorDiasUtilizados + multa;
            }

            // Devolução tardia - cobrar diárias adicionais
            var diasAdicionais = diasUtilizados - diasPrevistos;
            var valorDiariasAdicionais = diasAdicionais * 50.00m; // R$ 50,00 por dia adicional
            
            return valorBase + valorDiariasAdicionais;
        }
    }
}

