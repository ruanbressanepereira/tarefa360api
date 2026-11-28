using System.Diagnostics;
using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao
{
    public interface ITarefaAplicacao
    {
        Task<int> CriarTarefaAsync(Tarefa tarefa);
        Task<Tarefa> ObterTarefaAsync(int tarefaId);
        Task AtualizarTarefaAsync(Tarefa tarefa);
        Task CompletarTarefaAsync(Tarefa tarefa);
        Task DeletarTarefaAsync(int tarefaId);
        Task DeletarTarefasPorUsuarioAsync(int usuarioId);
        Task<IEnumerable<Tarefa>> ListarTarefasAsync(bool ativos);
        Task<IEnumerable<Tarefa>> ListarTarefasPorUsuarioAsync(int usuarioId);
    }
}