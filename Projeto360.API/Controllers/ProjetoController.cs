using Microsoft.AspNetCore.Mvc;
using Projeto360.Dominio.Entidades;
using Projeto360.API.Models.Request;
using Projeto360.API.Models.Response;
using Projeto360.Aplicacao;
using Projeto360.Dominio.Enumeradores;
using Projeto360.API.Models.Respose;
using Microsoft.EntityFrameworkCore;

namespace Projeto360.API
{
    [ApiController]
    [Route("[controller]")]
    public class ProjetoController : ControllerBase
    {
        private readonly IProjetoAplicacao _projetoAplicacao;
        private readonly Projeto360Contexto _contexto;

        public ProjetoController(IProjetoAplicacao projetoAplicacao, Projeto360Contexto contexto)
        {
            _projetoAplicacao = projetoAplicacao;
            _contexto = contexto;
        }

        [HttpPost]
        [Route("Criar")]
        public async Task<ActionResult> CriarAsync([FromBody] ProjetoCriar projetoCriar)
        {
            try
            {
                var projetoDominio = new Projeto()
                {
                    Nome = projetoCriar.Nome,
                    Descricao = projetoCriar.Descricao,
                };
                var projetoId = await _projetoAplicacao.CriarProjetoAsync(projetoDominio);

                return Ok(projetoId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }


        [HttpGet]
        [Route("Obter/{projetoId}")]
        public async Task<ActionResult> ObterAsync([FromRoute] int projetoId)
        {
            try
            {
                var projetoDominio = await _projetoAplicacao.ObterAsync(projetoId);

                var projetoResposta = new ProjetoResponse()
                {
                    Id = projetoDominio.Id,
                    Nome = projetoDominio.Nome,
                    Descricao = projetoDominio.Descricao
                };

                return Ok(projetoResposta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPut]
        [Route("Atualizar")]
        public async Task<ActionResult> AtualizarAsync([FromBody] ProjetoAtualizar projeto)
        {
            try
            {
                var projetoDominio = new Projeto()
                {
                    Id = projeto.Id,
                    Nome = projeto.Nome,
                    Descricao = projeto.Descricao
                };

                await _projetoAplicacao.AtualizarProjetoAsync(projetoDominio);

                return Ok("Projeto atualizado com sucesso!");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("Deletar/{projetoId}")]
        public async Task<ActionResult> DeletarAsync([FromRoute] int projetoId)
        {
            try
            {
                await _projetoAplicacao.DeletarProjetoAsync(projetoId);

                return Ok("Projeto deletado com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("Restaurar/{projetoId}")]
        public async Task<ActionResult> RestaurarAsync([FromRoute] int projetoId)
        {
            try
            {
                await _projetoAplicacao.RestaurarProjetoAsync(projetoId);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("Listar")]
        public async Task<ActionResult> ListarAsync([FromQuery] bool ativos)
        {
            try
            {
                var projetosDominio = await _projetoAplicacao.ListarProjetoAsync(ativos);

                var projetos = projetosDominio.Select(projeto => new ProjetoResponse()
                {
                    Id = projeto.Id,
                    Nome = projeto.Nome,
                    Descricao = projeto.Descricao
                }).ToList();

                return Ok(projetos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("BuscarPorNome/{nome?}")]
        public async Task<IActionResult> BuscarPorNome([FromRoute] string? nome, CancellationToken ct)
        {
            var query = _contexto.Projetos.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                var nomeLimpo = $"%{nome.Trim()}%";
                query = query.Where(u => EF.Functions.Like(u.Nome, nomeLimpo));
            }

            var usuarios = await query
                .OrderBy(u => u.Nome)
                .Take(50)
                .ToListAsync(ct);

            return Ok(usuarios);
        }
    }
}