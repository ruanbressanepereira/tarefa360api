using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao
{
    public interface IProjetoAplicacao
    {
        Task<int> CriarProjetoAsync(Projeto projeto);
        Task AtualizarProjetoAsync(Projeto projeto);
        Task DeletarProjetoAsync(int projetoId);
        Task RestaurarProjetoAsync(int projetoId);
        Task<IEnumerable<Projeto>> ListarProjetoAsync(bool ativos);
        Task<Projeto> ObterAsync(int projetoId);
        Task<int> CalcularProgresso(int projetoId);
        Task<IEnumerable<Usuario>> ListarUsuariosPorProjetoAsync(int projetoId);
        Task AdicionarParticipantesAsync(int projetoId, IReadOnlyCollection<int> usuariosIds);
    }
}