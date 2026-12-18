using Projeto360.Dominio.Entidades;

public interface IProjetoRepositorio
{
    Task<int> SalvarAsync(Projeto projeto);
    Task AtualizarAsync(Projeto projeto);
    Task<Projeto> ObterAsync(int projetoId, bool Ativo);
    Task<IEnumerable<Projeto>> ListarAsync(bool ativo);
    Task<int> CalcularProgresso(int projetoId);
    Task<IEnumerable<Usuario>> ListarUsuariosPorProjetoAsync(int projetoId);
    Task AdicionarParticipantesAsync(int projetoId, IReadOnlyCollection<int> usuariosIds);
}