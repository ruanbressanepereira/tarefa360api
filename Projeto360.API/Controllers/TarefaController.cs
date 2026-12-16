using Microsoft.AspNetCore.Mvc;
using Projeto360.Aplicacao;
using Projeto360.API.Models.Tarefas.Response;
using Projeto360.API.Models.Request;
using Projeto360.Dominio.Entidades;
using Projeto360.API.Models.Response;
using Projeto360.Dominio.Enumeradores;

namespace Projeto360.API
{
    [ApiController]
    [Route("[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly ITarefaAplicacao _tarefaAplicacao;
        private readonly Projeto360Contexto _contexto;

        public TarefaController(ITarefaAplicacao tarefaAplicacao, Projeto360Contexto contexto)
        {
            _tarefaAplicacao = tarefaAplicacao;
            _contexto = contexto;
        }

        [HttpPost]
        [Route("Criar")]
        public async Task<ActionResult> CriarTarefaAsync([FromBody] TarefaCriar tarefaCriar)
        {
            try
            {
                var tarefaDominio = new Tarefa()
                {
                    Nome = tarefaCriar.Nome,
                    Descricao = tarefaCriar.Descricao,
                    UsuarioId = tarefaCriar.UsuarioId,
                    SprintId = tarefaCriar.SprintId,
                    HistoriaId = tarefaCriar.HistoriaId,
                    ProjetoId = tarefaCriar.ProjetoId,
                    Tipo = tarefaCriar.Tipo
                };

                var tarefaId = await _tarefaAplicacao.CriarTarefaAsync(tarefaDominio);

                return Ok(tarefaId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("Obter/{tarefaId}")]
        public async Task<ActionResult> ObterTarefaAsync([FromRoute] int tarefaId)
        {
            try
            {
                var tarefaDominio = await _tarefaAplicacao.ObterTarefaAsync(tarefaId);

                var tarefaResposta = new TarefaResponse()
                {
                    Id = tarefaDominio.Id,
                    Nome = tarefaDominio.Nome,
                    Descricao = tarefaDominio.Descricao,
                    Completa = tarefaDominio.Completa,
                    Ativo = tarefaDominio.Ativo,
                    Tipo = tarefaDominio.Tipo,
                    SprintId = tarefaDominio.SprintId,
                    HistoriaId = tarefaDominio.HistoriaId,
                    ProjetoId = tarefaDominio.ProjetoId,
                    UsuarioId = tarefaDominio.UsuarioId
                };

                return Ok(tarefaResposta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("Atualizar")]
        public async Task<ActionResult> AtualizarTarefaAsync([FromBody] TarefaAtualizar tarefaAtualizar)
        {
            try
            {
                var tarefaDominio = new Tarefa()
                {
                    Id = tarefaAtualizar.Id,
                    Nome = tarefaAtualizar.Nome,
                    Descricao = tarefaAtualizar.Descricao,
                    UsuarioId = tarefaAtualizar.UsuarioId,
                    SprintId = tarefaAtualizar.SprintId,
                    HistoriaId = tarefaAtualizar.HistoriaId,
                    ProjetoId = tarefaAtualizar.ProjetoId,
                    Tipo = tarefaAtualizar.Tipo
                };

                await _tarefaAplicacao.AtualizarTarefaAsync(tarefaDominio);

                return Ok(tarefaDominio.Id);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("Completar/{tarefaId}")]
        public async Task<ActionResult> CompletarTarefaAsync([FromRoute] int tarefaId)
        {
            try
            {
                var tarefaDominio = new Tarefa()
                {
                    Id = tarefaId
                };

                await _tarefaAplicacao.CompletarTarefaAsync(tarefaDominio);

                return Ok("Tarefa completada com sucesso!" + tarefaId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("Deletar/{tarefaId}")]
        public async Task<ActionResult> DeletarTarefaAsync([FromRoute] int tarefaId)
        {
            try
            {
                await _tarefaAplicacao.DeletarTarefaAsync(tarefaId);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("Reabrir/{tarefaId}")]
        public async Task<ActionResult> ReabrirTarefaAsync([FromRoute] int tarefaId)
        {
            try
            {
                await _tarefaAplicacao.ReabrirTarefaAsync(tarefaId);

                return Ok("Tarefa reaberta com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("Listar")]
        public async Task<ActionResult> ListarTarefasAsync([FromQuery] bool ativos)
        {
            try
            {
                var tarefasDominio = await _tarefaAplicacao.ListarTarefasAsync(ativos);

                var tarefas = tarefasDominio.Select(tarefa => new TarefaResponse()
                {
                    Id = tarefa.Id,
                    Nome = tarefa.Nome,
                    Descricao = tarefa.Descricao,
                    Completa = tarefa.Completa,
                    Ativo = tarefa.Ativo,
                    Tipo = tarefa.Tipo,
                    SprintId = tarefa.SprintId,
                    HistoriaId = tarefa.HistoriaId,
                    ProjetoId = tarefa.ProjetoId,
                    UsuarioId = tarefa.UsuarioId,
                    UsuarioEmail = tarefa.Usuario.Email
                }).ToList();

                return Ok(tarefas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("ListarPorHistoria/{historiaId}")]
        public async Task<ActionResult> ListarTarefasPorHistoriaAsync([FromRoute] int historiaId)
        {
            try
            {
                var tarefasDominio = await _tarefaAplicacao.ListarTarefasPorHistoriaAsync(historiaId);

                var tarefas = tarefasDominio.Select(tarefa => new TarefaResponse()
                {
                    Id = tarefa.Id,
                    Nome = tarefa.Nome,
                    Descricao = tarefa.Descricao,
                    Completa = tarefa.Completa,
                    Ativo = tarefa.Ativo,
                    Tipo = tarefa.Tipo,
                    SprintId = tarefa.SprintId,
                    HistoriaId = tarefa.HistoriaId,
                    ProjetoId = tarefa.ProjetoId,
                    UsuarioId = tarefa.UsuarioId,
                    UsuarioEmail = tarefa.Usuario.Email
                }).ToList();

                return Ok(tarefas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("ListarPorSprint/{sprintId}")]
        public async Task<ActionResult> ListarTarefasPorSprintAsync([FromRoute] int sprintId)
        {
            try
            {
                var tarefasDominio = await _tarefaAplicacao.ListarTarefasPorSprintAsync(sprintId);

                var tarefas = tarefasDominio.Select(tarefa => new TarefaResponse()
                {
                    Id = tarefa.Id,
                    Nome = tarefa.Nome,
                    Descricao = tarefa.Descricao,
                    Completa = tarefa.Completa,
                    Ativo = tarefa.Ativo,
                    Tipo = tarefa.Tipo,
                    SprintId = tarefa.SprintId,
                    HistoriaId = tarefa.HistoriaId,
                    ProjetoId = tarefa.ProjetoId,
                    UsuarioId = tarefa.UsuarioId
                }).ToList();

                return Ok(tarefas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        [Route("ListarTiposTarefa")]
        public ActionResult ListarTiposTarefaAsync()
        {
            try
            {
                List<TiposTarefaResponse> ListaTipos = new List<TiposTarefaResponse>();

                var valores = Enum.GetValues(typeof(TipoTarefa)).Cast<int>().ToArray();

                foreach (TipoTarefa lista in valores)
                {
                    ListaTipos.Add(new TiposTarefaResponse { Id = (int)lista, Nome = lista.ToString() });
                }

                return Ok(ListaTipos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
