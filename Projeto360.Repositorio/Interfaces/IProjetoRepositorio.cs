using Projeto360.Dominio.Entidades;

public interface IProjetoRepositorio
{
    Task<int> SalvarAsync(Projeto projeto);
    Task AtualizarAsync(Projeto projeto);
    Task<Projeto> ObterAsync(int projetoId, bool Ativo);
    Task<IEnumerable<Projeto>> ListarAsync(bool ativo);
}