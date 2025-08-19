using System.ComponentModel.DataAnnotations;
using GestaoMotos.Domain.Enums;

namespace GestaoMotos.Api.DTOs
{
    public class CriarEntregadorDto
    {
        [Required(ErrorMessage = "Identificador é obrigatório")]
        public string Identificador { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nome é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "CNPJ é obrigatório")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "CNPJ deve conter 14 dígitos")]
        public string Cnpj { get; set; } = string.Empty;

        [Required(ErrorMessage = "Data de nascimento é obrigatória")]
        public DateTime DataNascimento { get; set; }

        [Required(ErrorMessage = "Número da CNH é obrigatório")]
        public string NumeroCnh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tipo da CNH é obrigatório")]
        public string TipoCnh { get; set; } = string.Empty;

        public string? ImagemCnh { get; set; }
    }

    public class EntregadorDto
    {
        public string Identificador { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Cnpj { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string NumeroCnh { get; set; } = string.Empty;
        public string TipoCnh { get; set; } = string.Empty;
    }

    public class UploadCnhDto
    {
        [Required(ErrorMessage = "Imagem da CNH é obrigatória")]
        public string ImagemCnh { get; set; } = string.Empty;
    }
}

