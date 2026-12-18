using Microsoft.AspNetCore.Mvc;
using Projeto360.Dominio.Entidades;
using Projeto360.API.Models.Request;
using Projeto360.Aplicacao;
using Projeto360.API.Models.Respose;
using Projeto360.API.Models.Response;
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
                    UsuarioId = projetoCriar.UsuarioId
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
                    Descricao = projetoDominio.Descricao,
                    UsuarioId = projetoDominio.UsuarioId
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
                    Descricao = projeto.Descricao,
                    UsuarioId = projeto.UsuarioId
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
                    Descricao = projeto.Descricao,
                    UsuarioId = projeto.UsuarioId
                }).ToList();

                return Ok(projetos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("Progresso")]
        public async Task<ActionResult> CalcularProgressoDeTarefasAsync([FromQuery] int projetoId)
        {
            try
            {
                var projetoDominio = await _projetoAplicacao.CalcularProgresso(projetoId);
                return Ok(projetoDominio);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("ListarUsuariosPorProjeto")]
        public async Task<ActionResult> ListarUsuariosPorProjetoAsync([FromQuery] int projetoId)
        {
            try
            {
                var usuarios = await _projetoAplicacao.ListarUsuariosPorProjetoAsync(projetoId);
                var resposta = usuarios.Select(usuario => new UsuarioResponse
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    TipoUsuario = usuario.TipoUsuario
                }).ToList();

                return Ok(resposta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("AdicionarParticipantes/{projetoId}")]
        public async Task<ActionResult> AdicionarParticipantesAsync(
            [FromRoute] int projetoId,
            [FromBody] List<int> usuariosIds)
        {
            try
            {
                await _projetoAplicacao.AdicionarParticipantesAsync(projetoId, usuariosIds);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}