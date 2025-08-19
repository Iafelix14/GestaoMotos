using System.ComponentModel.DataAnnotations;

namespace GestaoMotos.Domain.Entities
{
    public class Moto
    {
        [Key]
        public string Identificador { get; set; } = string.Empty;
        
        [Required]
        public int Ano { get; set; }
        
        [Required]
        public string Modelo { get; set; } = string.Empty;
        
        [Required]
        public string Placa { get; set; } = string.Empty;
        
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        
        // Relacionamentos
        public virtual ICollection<Locacao> Locacoes { get; set; } = new List<Locacao>();
    }
}

