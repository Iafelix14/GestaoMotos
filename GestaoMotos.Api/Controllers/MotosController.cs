using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestaoMotos.Infrastructure.Data;
using GestaoMotos.Domain.Entities;
using GestaoMotos.Api.DTOs;
using GestaoMotos.Infrastructure.Services;

namespace GestaoMotos.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MotosController : ControllerBase
    {
        private readonly GestaoMotosDbContext _context;
        private readonly IKafkaProducerService _kafkaProducer;

        public MotosController(GestaoMotosDbContext context, IKafkaProducerService kafkaProducer)
        {
            _context = context;
            _kafkaProducer = kafkaProducer;
        }

        /// <summary>
        /// Cadastrar uma nova moto
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CadastrarMoto([FromBody] CriarMotoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se a placa já existe
            var placaExiste = await _context.Motos.AnyAsync(m => m.Placa == dto.Placa);
            if (placaExiste)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se o identificador já existe
            var identificadorExiste = await _context.Motos.AnyAsync(m => m.Identificador == dto.Identificador);
            if (identificadorExiste)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            var moto = new Moto
            {
                Identificador = dto.Identificador,
                Ano = dto.Ano,
                Modelo = dto.Modelo,
                Placa = dto.Placa,
                DataCriacao = DateTime.UtcNow
            };

            _context.Motos.Add(moto);
            await _context.SaveChangesAsync();

            // Publicar evento no Kafka
            try
            {
                await _kafkaProducer.PublicarEventoMotoCadastrada(moto.Identificador, moto.Ano, moto.Modelo, moto.Placa);
            }
            catch (Exception ex)
            {
                // Log do erro, mas não falha a operação
                Console.WriteLine($"Erro ao publicar evento: {ex.Message}");
            }

            return StatusCode(201);
        }

        /// <summary>
        /// Consultar motos existentes
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ConsultarMotos([FromQuery] string? placa = null)
        {
            var query = _context.Motos.AsQueryable();

            if (!string.IsNullOrEmpty(placa))
            {
                query = query.Where(m => m.Placa == placa);
            }

            var motos = await query.Select(m => new MotoDto
            {
                Identificador = m.Identificador,
                Ano = m.Ano,
                Modelo = m.Modelo,
                Placa = m.Placa
            }).ToListAsync();

            return Ok(motos);
        }

        /// <summary>
        /// Consultar moto por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> ConsultarMotoPorId(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new MensagemDto { Mensagem = "Request mal formada" });
            }

            var moto = await _context.Motos.FirstOrDefaultAsync(m => m.Identificador == id);

            if (moto == null)
            {
                return NotFound(new MensagemDto { Mensagem = "Moto não encontrada" });
            }

            var motoDto = new MotoDto
            {
                Identificador = moto.Identificador,
                Ano = moto.Ano,
                Modelo = moto.Modelo,
                Placa = moto.Placa
            };

            return Ok(motoDto);
        }

        /// <summary>
        /// Modificar a placa de uma moto
        /// </summary>
        [HttpPut("{id}/placa")]
        public async Task<IActionResult> ModificarPlaca(string id, [FromBody] AtualizarPlacaMotoDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(id))
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            var moto = await _context.Motos.FirstOrDefaultAsync(m => m.Identificador == id);
            if (moto == null)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se a nova placa já existe em outra moto
            var placaExiste = await _context.Motos.AnyAsync(m => m.Placa == dto.Placa && m.Identificador != id);
            if (placaExiste)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            moto.Placa = dto.Placa;
            await _context.SaveChangesAsync();

            return Ok(new MensagemDto { Mensagem = "Placa modificada com sucesso" });
        }

        /// <summary>
        /// Remover uma moto
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoverMoto(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            var moto = await _context.Motos.Include(m => m.Locacoes).FirstOrDefaultAsync(m => m.Identificador == id);
            if (moto == null)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se a moto tem locações
            if (moto.Locacoes.Any())
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            _context.Motos.Remove(moto);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}

