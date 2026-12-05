using Projeto360.Dominio.Entidades;


namespace Projeto360.Aplicacao
{
    public interface IHistoriaAplicacao
    {
        Task<int> SalvarAsync(Historia historia);
        Task RestaurarAsync(int historiaId);
        Task AtualizarAsync(Historia historia);
        Task DeletarAsync(int historiaId);
        Task<Historia> ObterAsync(int historiaId, bool Ativo);
        Task<IEnumerable<Historia>> ListarAsync(int projetoId);
        Task<IEnumerable<Historia>> ListarTudo(bool ativo);
        Task<IEnumerable<Historia>> ListarInativoAsync(int projetoId);
    }
}
