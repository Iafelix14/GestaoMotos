namespace GestaoMotos.Api.Services
{
    public interface IFileService
    {
        Task<string> SalvarImagemCnh(string base64Image, string entregadorId);
        bool ValidarFormatoImagem(string base64Image);
    }

    public class FileService : IFileService
    {
        private readonly string _uploadPath;

        public FileService(IConfiguration configuration)
        {
            _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "cnh");
            
            // Criar diretório se não existir
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        public async Task<string> SalvarImagemCnh(string base64Image, string entregadorId)
        {
            try
            {
                // Remover prefixo data:image/...;base64, se existir
                var base64Data = base64Image;
                if (base64Image.Contains(","))
                {
                    base64Data = base64Image.Split(',')[1];
                }

                var imageBytes = Convert.FromBase64String(base64Data);
                
                // Determinar extensão baseada no cabeçalho da imagem
                var extension = GetImageExtension(imageBytes);
                if (string.IsNullOrEmpty(extension))
                {
                    throw new ArgumentException("Formato de imagem não suportado");
                }

                var fileName = $"{entregadorId}_cnh{extension}";
                var filePath = Path.Combine(_uploadPath, fileName);

                await File.WriteAllBytesAsync(filePath, imageBytes);

                return filePath;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao salvar imagem: {ex.Message}");
            }
        }

        public bool ValidarFormatoImagem(string base64Image)
        {
            try
            {
                var base64Data = base64Image;
                if (base64Image.Contains(","))
                {
                    base64Data = base64Image.Split(',')[1];
                }

                var imageBytes = Convert.FromBase64String(base64Data);
                var extension = GetImageExtension(imageBytes);
                
                return extension == ".png" || extension == ".bmp";
            }
            catch
            {
                return false;
            }
        }

        private string GetImageExtension(byte[] imageBytes)
        {
            if (imageBytes.Length < 4) return string.Empty;

            // PNG: 89 50 4E 47
            if (imageBytes[0] == 0x89 && imageBytes[1] == 0x50 && imageBytes[2] == 0x4E && imageBytes[3] == 0x47)
                return ".png";

            // BMP: 42 4D
            if (imageBytes[0] == 0x42 && imageBytes[1] == 0x4D)
                return ".bmp";

            return string.Empty;
        }
    }
}

