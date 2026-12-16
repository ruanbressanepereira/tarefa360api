using Projeto360.Dominio.Entidades;

public interface ITarefaRepositorio
{
    Task<int> SalvarTarefaAsync(Tarefa tarefa);
    Task<Tarefa> ObterTarefaAsync(int tarefaId);
    Task<int> AtualizarTarefaAsync(Tarefa tarefa);
    Task<IEnumerable<Tarefa>> ListarTarefaAsync(bool ativos);
    Task<IEnumerable<Tarefa>> ListarTarefasPorHistoriaAsync(int historiaId);
    Task<IEnumerable<Tarefa>> ListarTarefasPorSprintAsync(int sprintId);
    Task<int> DeletarAsync(int tarefaId);


}