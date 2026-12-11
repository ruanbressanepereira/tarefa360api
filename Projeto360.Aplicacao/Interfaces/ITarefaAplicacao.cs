using System.Diagnostics;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao
{
    public interface ITarefaAplicacao
    {
        Task<int> CriarTarefaAsync(Tarefa tarefa);
        Task<Tarefa> ObterTarefaAsync(int tarefaId);
        Task<int> AtualizarTarefaAsync(Tarefa tarefa);
        Task CompletarTarefaAsync(Tarefa tarefa);
        Task ReabrirTarefaAsync(int tarefaId);
        Task<IEnumerable<Tarefa>> ListarTarefasAsync(bool ativos);
        Task<IEnumerable<Tarefa>> ListarTarefasPorHistoriaAsync(int historiaId);
        Task<IEnumerable<Tarefa>> ListarTarefasPorSprintAsync(int sprintId);
        Task<int> DeletarTarefaAsync(int tarefaId);
    }
}