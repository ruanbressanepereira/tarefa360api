using Projeto360.Dominio.Entidades;

public interface IHistoriaRepositorio
{
    Task<int> SalvarAsync(Historia historia);
    Task AtualizarAsync(Historia historia);
    Task<Historia> ObterAsync(int historiaId, bool Ativo);
    Task<IEnumerable<Historia>> ListarTudoAsync (bool ativo);
    Task<IEnumerable<Historia>> ListarAsync(int projetoId, bool ativo);
}