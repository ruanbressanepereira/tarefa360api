using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using Projeto360.API.Models.Request;
using Projeto360.API.Models.Response;
using Projeto360.Aplicacao;
using Projeto360.Dominio.Entidades;

namespace Projeto360.API
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginAplicacao _loginAplicacao;
        private readonly Projeto360Contexto _contexto;
        private readonly IUsuarioAplicacao _usuarioAplicacao;

        public LoginController(ILoginAplicacao loginAplicacao, Projeto360Contexto contexto, IUsuarioAplicacao usuarioAplicacao)
        {
            _loginAplicacao = loginAplicacao;
            _contexto = contexto;
            _usuarioAplicacao = usuarioAplicacao;
        }

        [HttpPost]
        public async Task<ActionResult> Validacao([FromBody] LoginRequest login)
        {
            try
            {
                Usuario usuario = await _loginAplicacao.ValidarLogin(login.Email, login.Senha, _usuarioAplicacao);

                LoginResponse loginResponse = new LoginResponse
                {
                    Id = usuario.Id,
                    Email = usuario.Email,
                    Nome = usuario.Nome,
                    TipoUsuario = usuario.TipoUsuario
                };

                return Ok(loginResponse);
            }
            catch (AuthenticationException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("esqueciasenha")]
        [HttpPost]
        public async Task<ActionResult> RecuperarSenha([FromBody] string email)
        {
            try
            {
                return Ok(await _loginAplicacao.RecuperarSenha(email, _usuarioAplicacao));
            }
            catch (Exception exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}