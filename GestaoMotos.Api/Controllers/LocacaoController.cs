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
    public class LocacaoController : ControllerBase
    {
        private readonly GestaoMotosDbContext _context;
        private readonly ILocacaoService _locacaoService;

        public LocacaoController(GestaoMotosDbContext context, ILocacaoService locacaoService)
        {
            _context = context;
            _locacaoService = locacaoService;
        }

        /// <summary>
        /// Alugar uma moto
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AlugarMoto([FromBody] CriarLocacaoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Validar plano
            if (!_locacaoService.ValidarPlano(dto.Plano))
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se entregador existe
            var entregador = await _context.Entregadores.FirstOrDefaultAsync(e => e.Identificador == dto.EntregadorId);
            if (entregador == null)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se entregador tem CNH tipo A
            if (entregador.TipoCnh != TipoCnh.A && entregador.TipoCnh != TipoCnh.AB)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se moto existe
            var moto = await _context.Motos.FirstOrDefaultAsync(m => m.Identificador == dto.MotoId);
            if (moto == null)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se moto já está alugada (locação ativa)
            var motoAlugada = await _context.Locacoes.AnyAsync(l => 
                l.MotoId == dto.MotoId && 
                l.DataDevolucao == null);
            
            if (motoAlugada)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se entregador já tem locação ativa
            var entregadorComLocacao = await _context.Locacoes.AnyAsync(l => 
                l.EntregadorId == dto.EntregadorId && 
                l.DataDevolucao == null);
            
            if (entregadorComLocacao)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Validar datas
            var dataInicioEsperada = DateTime.UtcNow.Date.AddDays(1); // Primeiro dia após a criação
            if (dto.DataInicio.Date != dataInicioEsperada)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Validar se data de término corresponde ao plano
            var dataTerminoEsperada = dto.DataInicio.AddDays(dto.Plano - 1);
            if (dto.DataTermino.Date != dataTerminoEsperada.Date)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            var locacao = new Locacao
            {
                Identificador = Guid.NewGuid().ToString(),
                EntregadorId = dto.EntregadorId,
                MotoId = dto.MotoId,
                DataInicio = dto.DataInicio,
                DataTermino = dto.DataTermino,
                DataPrevisaoTermino = dto.DataPrevisaoTermino,
                Plano = dto.Plano,
                ValorDiaria = _locacaoService.ObterValorDiaria(dto.Plano),
                DataCriacao = DateTime.UtcNow
            };

            _context.Locacoes.Add(locacao);
            await _context.SaveChangesAsync();

            return StatusCode(201);
        }

        /// <summary>
        /// Consultar locação por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> ConsultarLocacao(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            var locacao = await _context.Locacoes.FirstOrDefaultAsync(l => l.Identificador == id);

            if (locacao == null)
            {
                return NotFound(new MensagemDto { Mensagem = "Locação não encontrada" });
            }

            var locacaoDto = new LocacaoDto
            {
                Identificador = locacao.Identificador,
                ValorDiaria = locacao.ValorDiaria,
                EntregadorId = locacao.EntregadorId,
                MotoId = locacao.MotoId,
                DataInicio = locacao.DataInicio,
                DataTermino = locacao.DataTermino,
                DataPrevisaoTermino = locacao.DataPrevisaoTermino,
                DataDevolucao = locacao.DataDevolucao
            };

            return Ok(locacaoDto);
        }

        /// <summary>
        /// Informar data de devolução
        /// </summary>
        [HttpPut("{id}/devolucao")]
        public async Task<IActionResult> InformarDevolucao(string id, [FromBody] DevolucaoDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(id))
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            var locacao = await _context.Locacoes.FirstOrDefaultAsync(l => l.Identificador == id);
            if (locacao == null)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Verificar se já foi devolvida
            if (locacao.DataDevolucao.HasValue)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Validar se data de devolução não é anterior ao início
            if (dto.DataDevolucao.Date < locacao.DataInicio.Date)
            {
                return BadRequest(new MensagemDto { Mensagem = "Dados inválidos" });
            }

            // Calcular valor total
            var valorTotal = _locacaoService.CalcularValorTotal(
                locacao.Plano, 
                locacao.DataInicio, 
                locacao.DataTermino, 
                dto.DataDevolucao);

            locacao.DataDevolucao = dto.DataDevolucao;
            locacao.ValorTotal = valorTotal;

            await _context.SaveChangesAsync();

            return Ok(new MensagemDto { Mensagem = "Data de devolução informada com sucesso" });
        }
    }
}

