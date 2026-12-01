using Projeto360.Dominio.Entidades;

public interface IProjetoRepositorio
{
    Task<int> SalvarAsync(Projeto projeto);
    Task AtualizarAsync(Projeto projeto);
    Task<Usuario> ObterAsync(int projetoId);
    Task<IEnumerable<Projeto>> ListarAsync(bool ativo);
    
}