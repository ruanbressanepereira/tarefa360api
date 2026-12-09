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

        public LoginController(ILoginAplicacao loginAplicacao, Projeto360Contexto contexto)
        {
            _loginAplicacao = loginAplicacao;
            _contexto = contexto;
        }

        [HttpPost]
        public async Task<ActionResult> Validacao([FromBody] LoginRequest login)
        {
            try
            {
                Usuario usuario = await _loginAplicacao.ValidarLogin(login.Email, login.Senha);

                LoginResponse loginResponse = new LoginResponse();
                loginResponse.Id = usuario.Id;
                loginResponse.Email = usuario.Email;
                loginResponse.Nome = usuario.Nome;
                loginResponse.TipoUsuario = usuario.TipoUsuario;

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
    }
}