using System.ComponentModel.DataAnnotations;
using GestaoMotos.Domain.Enums;

namespace GestaoMotos.Domain.Entities
{
    public class Entregador
    {
        [Key]
        public string Identificador { get; set; } = string.Empty;
        
        [Required]
        public string Nome { get; set; } = string.Empty;
        
        [Required]
        public string Cnpj { get; set; } = string.Empty;
        
        [Required]
        public DateTime DataNascimento { get; set; }
        
        [Required]
        public string NumeroCnh { get; set; } = string.Empty;
        
        [Required]
        public TipoCnh TipoCnh { get; set; }
        
        public string? ImagemCnhPath { get; set; }
        
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        
        // Relacionamentos
        public virtual ICollection<Locacao> Locacoes { get; set; } = new List<Locacao>();
    }
}

