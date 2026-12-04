using Projeto360.Dominio.Entidades;

public interface ITarefaRepositorio
{
    Task<int> SalvarTarefaAsync(Tarefa tarefa);
    Task<Tarefa> ObterTarefaAsync(int tarefaId);
    Task AtualizarTarefaAsync(Tarefa tarefa);
    Task CompletarTarefaAsync(Tarefa tarefa);
    Task DeletarTarefasPorUsuarioAsync(int usuarioId);
    Task<IEnumerable<Tarefa>> ListarTarefaAsync(bool ativos);
    Task<IEnumerable<Tarefa>> ListarTarefasPorUsuarioAsync(int usuarioId);
    

}