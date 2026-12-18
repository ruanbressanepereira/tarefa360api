using System.Security.Authentication;
using Projeto360.Dominio.Entidades;
namespace Projeto360.Aplicacao
{
    public class LoginAplicacao : ILoginAplicacao
    {
        public async Task<Usuario> ValidarLogin(string email, string senha, IUsuarioAplicacao usuarioAplicacao)
        {
            Usuario usuarioEncontrado = await usuarioAplicacao.ObterPorEmailAsync(email);
            if (usuarioEncontrado == null || usuarioEncontrado.Senha != senha)
            throw new AuthenticationException("Usuario não encontrado ou senha incorreta.");

            return usuarioEncontrado;
        }

        public async Task<string> RecuperarSenha(string email, IUsuarioAplicacao usuarioAplicacao)
        {
            Usuario usuarioEncontrado = await usuarioAplicacao.ObterPorEmailAsync(email);
            return usuarioEncontrado.Senha;
        }
    }
}