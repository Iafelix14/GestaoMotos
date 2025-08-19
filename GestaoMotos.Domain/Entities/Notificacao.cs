using System.ComponentModel.DataAnnotations;

namespace GestaoMotos.Domain.Entities
{
    public class Notificacao
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string MotoId { get; set; } = string.Empty;
        
        [Required]
        public string Mensagem { get; set; } = string.Empty;
        
        [Required]
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        
        public bool Processada { get; set; } = false;
    }
}

