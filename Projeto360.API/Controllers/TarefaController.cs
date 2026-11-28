using Microsoft.AspNetCore.Mvc;
using Projeto360.Aplicacao;
using Projeto360.API.Models.Tarefas.Response;
using Projeto360.API.Models.Request;
using Projeto360.Dominio.Entidades;

namespace Projeto360.API
{
    [ApiController]
    [Route("[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly ITarefaAplicacao _tarefaAplicacao;

        public TarefaController(ITarefaAplicacao tarefaAplicacao)
        {
            _tarefaAplicacao = tarefaAplicacao;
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
                    UsuarioID = tarefaCriar.UsuarioID
                };

                var tarefaId = await _tarefaAplicacao.CriarTarefaAsync(tarefaDominio);

                return Ok("Tarefa criada com sucesso! ID da tarefa: " + tarefaId);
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
                    ID = tarefaDominio.ID,
                    Nome = tarefaDominio.Nome,
                    Completa = tarefaDominio.Completa,
                    DataConclusao = tarefaDominio.DataConclusao,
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
        public async Task<ActionResult> AtualizarTarefaAsync([FromBody] TarefaAtualizar tarefa)
        {
            try
            {
                var tarefaDominio = new Tarefa()
                {
                    ID = tarefa.ID,
                    Nome = tarefa.Nome,
                };

                await _tarefaAplicacao.AtualizarTarefaAsync(tarefaDominio);

                return Ok("Tarefa atualizada com sucesso!");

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
                    ID = tarefaId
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

                return Ok("Tarefa deletada com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("DeletarPorUsuario/{usuarioId}")]
        public async Task<ActionResult> DeletarTarefasPorUsuarioAsync([FromRoute] int usuarioId)
        {
            try
            {
                await _tarefaAplicacao.DeletarTarefasPorUsuarioAsync(usuarioId);
                return Ok();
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
                    ID = tarefa.ID,
                    Nome = tarefa.Nome,
                    Completa = tarefa.Completa,
                    DataConclusao = tarefa.DataConclusao,
                }).ToList();

                return Ok(tarefas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("ListarPorUsuario/{usuarioId}")]
        public async Task<ActionResult> ListarTarefasPorUsuarioAsync([FromRoute] int usuarioId)
        {
            try
            {
                var tarefasDominio = await _tarefaAplicacao.ListarTarefasPorUsuarioAsync(usuarioId);

                var tarefas = tarefasDominio.Select(tarefa => new TarefaResponse()
                {
                    ID = tarefa.ID,
                    Nome = tarefa.Nome,
                    Completa = tarefa.Completa,
                    DataConclusao = tarefa.DataConclusao
                }).ToList();

                return Ok(tarefas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




    }



}
