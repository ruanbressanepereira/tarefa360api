using Microsoft.AspNetCore.Mvc;
using Projeto360.Dominio.Entidades;
using Projeto360.API.Models.Request;
using Projeto360.API.Models.Response;
using Projeto360.Aplicacao;
using Projeto360.Dominio.Enumeradores;
using Microsoft.EntityFrameworkCore;

namespace Projeto360.API
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController : ControllerBase
    {

        private readonly IUsuarioAplicacao _usuarioAplicacao;
        private readonly Projeto360Contexto _contexto;

        public UsuarioController(IUsuarioAplicacao usuarioAplicacao, Projeto360Contexto contexto)
        {
            _usuarioAplicacao = usuarioAplicacao;
            _contexto = contexto;
        }

        [HttpPost]
        [Route("Criar")]
        public async Task<ActionResult> CriarAsync([FromBody] UsuarioCriar usuarioCriar)
        {
            try
            {
                var usuarioDominio = new Usuario()
                {
                    Nome = usuarioCriar.Nome,
                    Email = usuarioCriar.Email,
                    Senha = usuarioCriar.Senha,
                    TipoUsuario = usuarioCriar.TipoUsuario
                };
                var usuarioID = await _usuarioAplicacao.CriarAsync(usuarioDominio);

                return Ok(usuarioID);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }


        [HttpGet]
        [Route("Obter/{usuarioId}")]
        public async Task<ActionResult> ObterAsync([FromRoute] int usuarioId)
        {
            try
            {
                var usuarioDominio = await _usuarioAplicacao.ObterAsync(usuarioId);

                var usuarioResposta = new UsuarioResponse()
                {
                    Id = usuarioDominio.Id,
                    Nome = usuarioDominio.Nome,
                    Email = usuarioDominio.Email,
                    TipoUsuario = usuarioDominio.TipoUsuario
                };

                return Ok(usuarioResposta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        [HttpPut]
        [Route("Atualizar")]
        public async Task<ActionResult> AtualizarAsync([FromBody] UsuarioAtualizar usuario)
        {
            try
            {
                var usuarioDominio = new Usuario()
                {
                    Id = usuario.ID,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    TipoUsuario = usuario.TipoUsuario,
                    Senha = usuario.Senha
                };

                await _usuarioAplicacao.AtualizarAsync(usuarioDominio);

                return Ok("Usuário atualizado com sucesso!");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("AlterarSenha")]
        public async Task<ActionResult> AlterarSenhaAsync([FromBody] UsuarioAlterarSenha usuario)
        {
            try
            {
                var usuarioDominio = new Usuario()
                {
                    Id = usuario.ID,
                    Senha = usuario.Senha
                };

                await _usuarioAplicacao.AlterarSenhaAsync(usuarioDominio, usuario.SenhaAntiga);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("Deletar/{usuarioId}")]
        public async Task<ActionResult> DeletarAsync([FromRoute] int usuarioId)
        {
            try
            {
                await _usuarioAplicacao.DeletarAsync(usuarioId);

                return Ok("Usuário deletado com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("Restaurar/{usuarioId}")]
        public async Task<ActionResult> RestaurarAsync([FromRoute] int usuarioId)
        {
            try
            {
                await _usuarioAplicacao.RestaurarAsync(usuarioId);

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
                var usuariosDominio = await _usuarioAplicacao.ListarAsync(ativos);

                var usuarios = usuariosDominio.Select(usuario => new UsuarioResponse()
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    TipoUsuario = usuario.TipoUsuario
                }).ToList();

                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("ListarTiposUsuario")]
        public ActionResult ListarTiposUsuarioAsync()
        {
            try
            {
                List<TiposUsuarioResponse> ListaTipos = new List<TiposUsuarioResponse>();

                var valores = Enum.GetValues(typeof(TiposUsuario)).Cast<int>().ToArray();

                foreach (TiposUsuario lista in valores)
                {
                    ListaTipos.Add(new TiposUsuarioResponse { id = (int)lista, nome = lista.ToString() });
                }

                return Ok(ListaTipos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("obterPorEmail")]
        [HttpPut]
        public async Task<ActionResult> ObterUsuarioPorEmailAsync([FromBody] string email)
        {
            try
            {
                return Ok(await _usuarioAplicacao.ObterPorEmailAsync(email));
            }
            catch(Exception exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}