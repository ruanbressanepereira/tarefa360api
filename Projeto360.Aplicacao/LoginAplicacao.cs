using System.Security.Authentication;
using Projeto360.Dominio.Entidades;
namespace Projeto360.Aplicacao
{
    public class LoginAplicacao : ILoginAplicacao
    {
        private IUsuarioAplicacao usuarioAplicacao;
        public async Task<Usuario> ValidarLogin(string email, string senha)
        {
            Usuario usuarioEncontrado = await usuarioAplicacao.ObterPorEmailAsync(email);
            if (usuarioEncontrado == null || usuarioEncontrado.Senha != senha)
            throw new AuthenticationException("Usuario não encontrado ou senha incorreta.");

            return usuarioEncontrado;
        }
    }
}