using Projeto360.Dominio.Entidades;

public interface ISprintsRepositorio
{
    Task<int> SalvarAsync(Sprints sprints);
    Task<Sprints> ObterAsync(int sprintId);
    Task AtualizarAsync(Sprints sprints);
    Task<List<Sprints>> ObterPorNomeAsync(string nomeSprint);
    Task<IEnumerable<Sprints>> ListarAsync(bool ativos);

}