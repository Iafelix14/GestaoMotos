using System.ComponentModel.DataAnnotations;

namespace GestaoMotos.Domain.Entities
{
    public class Locacao
    {
        [Key]
        public string Identificador { get; set; } = Guid.NewGuid().ToString();
        
        [Required]
        public string EntregadorId { get; set; } = string.Empty;
        
        [Required]
        public string MotoId { get; set; } = string.Empty;
        
        [Required]
        public DateTime DataInicio { get; set; }
        
        [Required]
        public DateTime DataTermino { get; set; }
        
        [Required]
        public DateTime DataPrevisaoTermino { get; set; }
        
        public DateTime? DataDevolucao { get; set; }
        
        [Required]
        public int Plano { get; set; }
        
        [Required]
        public decimal ValorDiaria { get; set; }
        
        public decimal? ValorTotal { get; set; }
        
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        
        // Relacionamentos
        public virtual Entregador Entregador { get; set; } = null!;
        public virtual Moto Moto { get; set; } = null!;
    }
}

