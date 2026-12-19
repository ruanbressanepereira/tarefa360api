using Projeto360.Dominio.Entidades;


namespace Projeto360.Aplicacao
{
    public interface ILoginAplicacao
    {
        Task<Usuario> ValidarLogin(string email, string senha, IUsuarioAplicacao usuarioAplicacao);
        Task<string> RecuperarSenha(string email, IUsuarioAplicacao usuarioAplicacao);
    }
}