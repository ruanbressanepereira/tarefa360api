using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao
{
    public interface IUsuarioAplicacao
    {
        Task<int> CriarAsync(Usuario usuario);
        Task AlterarSenhaAsync(Usuario usuarioId, string novaSenha);
        Task AtualizarAsync(Usuario usuario);
        Task DeletarAsync(int usuarioId);
        Task RestaurarAsync(int usuarioId);
        Task<IEnumerable<Usuario>> ListarAsync(bool ativos);
        Task<Usuario> ObterAsync(int usuarioId);
        Task<Usuario> ObterPorEmailAsync(string email);

    }
}