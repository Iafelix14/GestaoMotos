using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestaoMotos.Infrastructure.Data;
using GestaoMotos.Domain.Entities;
using GestaoMotos.Domain.Enums;
using GestaoMotos.Api.DTOs;
using GestaoMotos.Api.Services;

namespace GestaoMotos.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EntregadoresController : ControllerBase
    {
        private readonly GestaoMotosDbContext _context;
        private readonly IFileService _fileService;

        public EntregadoresController(GestaoMotosDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        /// <summary>
        /// Cadastrar entregador
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CadastrarEntregador([FromBody] CriarEntregadorDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Validar tipo de CNH
            if (!ValidarTipoCnh(dto.TipoCnh, out var tipoCnh))
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se CNPJ já existe
            var cnpjExiste = await _context.Entregadores.AnyAsync(e => e.Cnpj == dto.Cnpj);
            if (cnpjExiste)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se número da CNH já existe
            var cnhExiste = await _context.Entregadores.AnyAsync(e => e.NumeroCnh == dto.NumeroCnh);
            if (cnhExiste)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se identificador já existe
            var identificadorExiste = await _context.Entregadores.AnyAsync(e => e.Identificador == dto.Identificador);
            if (identificadorExiste)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            var entregador = new Entregador
            {
                Identificador = dto.Identificador,
                Nome = dto.Nome,
                Cnpj = dto.Cnpj,
                DataNascimento = dto.DataNascimento,
                NumeroCnh = dto.NumeroCnh,
                TipoCnh = tipoCnh,
                DataCriacao = DateTime.UtcNow
            };

            // Processar imagem da CNH se fornecida
            if (!string.IsNullOrEmpty(dto.ImagemCnh))
            {
                if (!_fileService.ValidarFormatoImagem(dto.ImagemCnh))
                {
                    return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
                }

                try
                {
                    var caminhoImagem = await _fileService.SalvarImagemCnh(dto.ImagemCnh, dto.Identificador);
                    entregador.ImagemCnhPath = caminhoImagem;
                }
                catch
                {
                    return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
                }
            }

            _context.Entregadores.Add(entregador);
            await _context.SaveChangesAsync();

            return StatusCode(201);
        }

        /// <summary>
        /// Enviar foto da CNH
        /// </summary>
        [HttpPost("{id}/cnh")]
        public async Task<IActionResult> EnviarFotoCnh(string id, [FromBody] UploadCnhDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(id))
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            var entregador = await _context.Entregadores.FirstOrDefaultAsync(e => e.Identificador == id);
            if (entregador == null)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            if (!_fileService.ValidarFormatoImagem(dto.ImagemCnh))
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            try
            {
                var caminhoImagem = await _fileService.SalvarImagemCnh(dto.ImagemCnh, id);
                entregador.ImagemCnhPath = caminhoImagem;
                await _context.SaveChangesAsync();

                return StatusCode(201);
            }
            catch
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }
        }

        private bool ValidarTipoCnh(string tipoCnhString, out TipoCnh tipoCnh)
        {
            tipoCnh = TipoCnh.A;

            switch (tipoCnhString.ToUpper())
            {
                case "A":
                    tipoCnh = TipoCnh.A;
                    return true;
                case "B":
                    tipoCnh = TipoCnh.B;
                    return true;
                case "A+B":
                case "AB":
                    tipoCnh = TipoCnh.AB;
                    return true;
                default:
                    return false;
            }
        }
    }
}

