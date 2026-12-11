using Microsoft.AspNetCore.Mvc;
using Projeto360.Dominio.Entidades;
using Projeto360.API.Models.Request;
using Projeto360.API.Models.Response;
using Projeto360.Aplicacao;
using Microsoft.EntityFrameworkCore;

namespace Projeto360.API
{
    [ApiController]
    [Route("[controller]")]
    public class SprintsController : ControllerBase
    {
        private readonly ISprintsAplicacao _sprintAplicacao;
        private readonly Projeto360Contexto _contexto;
        public SprintsController(ISprintsAplicacao sprintAplicacao, Projeto360Contexto contexto)
        {
            _sprintAplicacao = sprintAplicacao;
            _contexto = contexto;
        }

        [HttpPost]
        [Route("Criar")]
        public async Task<ActionResult> CriarAsync([FromBody] SprintsCriar sprintCriar)
        {
            try
            {
                var sprintDominio = new Sprints()
                {
                    Nome = sprintCriar.Nome,
                    ProjetoId = sprintCriar.ProjetoId,
                    DataInicio = sprintCriar.DataInicio,
                };
                var sprintId = await _sprintAplicacao.CriarAsync(sprintDominio);

                return Ok("Sprint criada com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpGet]
        [Route("Obter/{sprintId}")]
        public async Task<ActionResult> ObterAsync([FromRoute] int sprintId)
        {
            try
            {
                var sprintDominio = await _sprintAplicacao.ObterAsync(sprintId);

                var sprintResposta = new SprintsResponse()
                {
                    Id = sprintDominio.Id,
                    Nome = sprintDominio.Nome,
                    ProjetoId = sprintDominio.ProjetoId,
                    DataInicio = sprintDominio.DataInicio,
                    DataFim = sprintDominio.DataFim,
                    Ativo = sprintDominio.Ativo
                };

                return Ok(sprintResposta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("BuscarPorNome/{nome?}")]
        public async Task<IActionResult> BuscarPorNome([FromRoute] string nome, CancellationToken ct)
        {
            var query = _contexto.Sprints.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                var nomeLimpo = $"%{nome.Trim()}%";
                query = query.Where(u => EF.Functions.Like(u.Nome, nomeLimpo));
            }

            var sprints = await query
                .OrderBy(u => u.Nome)
                .Take(50)
                .ToListAsync(ct);

            return Ok(sprints);
        }

        [HttpPut]
        [Route("Atualizar")]
        public async Task<ActionResult> AtualizarAsync([FromBody] SprintsAtualizar sprint)
        {
            try
            {
                var sprintDominio = new Sprints()
                {
                    Id = sprint.Id,
                    Nome = sprint.Nome,
                    DataInicio = sprint.DataInicio,
                    DataFim = sprint.DataFim,
                    Ativo = sprint.Ativo
                };

                await _sprintAplicacao.AtualizarAsync(sprintDominio);

                return Ok("Sprint atualizada com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("Deletar/{sprintId}")]
        public async Task<ActionResult> DeletarAsync([FromRoute] int sprintId)
        {
            try
            {
                await _sprintAplicacao.DeletarAsync(sprintId);

                return Ok("Sprint deletada com sucesso!");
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
                var sprintDominio = await _sprintAplicacao.ListarAsync(ativos);

                var sprints = sprintDominio.Select(sprint => new SprintsResponse()
                {
                    Id = sprint.Id,
                    Nome = sprint.Nome,
                    DataInicio = sprint.DataInicio,
                    DataFim = sprint.DataFim,
                    Ativo = sprint.Ativo,
                    ProjetoId = sprint.ProjetoId
                }).ToList();

                return Ok(sprints);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}