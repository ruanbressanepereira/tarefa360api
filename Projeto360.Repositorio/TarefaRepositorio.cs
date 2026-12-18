using Microsoft.EntityFrameworkCore;
using Projeto360.Dominio.Entidades;

namespace DataAccess.Repositorio
{
    public class TarefaRepositorio : BaseRepositorio, ITarefaRepositorio
    {
        public TarefaRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }

        public async Task<int> SalvarTarefaAsync(Tarefa tarefa)
        {
            await _contexto.Tarefas.AddAsync(tarefa);
            await _contexto.SaveChangesAsync();

            return tarefa.Id;
        }

        public async Task<Tarefa> ObterTarefaAsync(int tarefaId)
        {
            return await _contexto.Tarefas.FirstOrDefaultAsync(u => u.Id == tarefaId);
        }

        public async Task<int> AtualizarTarefaAsync(Tarefa tarefa)
        {
            _contexto.Tarefas.Update(tarefa);
            await _contexto.SaveChangesAsync();
            return tarefa.Id;
        }


        public async Task<IEnumerable<Tarefa>> ListarTarefaAsync(bool estado)
        {
            return await _contexto.Tarefas.Where(u => u.Ativo == estado).Include(t => t.Usuario).ToListAsync();
        }

        public async Task<IEnumerable<Tarefa>> ListarTarefasPorHistoriaAsync(int historiaId)
        {
            return await _contexto.Tarefas.Where(t => t.HistoriaId == historiaId && t.Ativo == true).Include(t => t.Usuario).ToListAsync();
        }
        public async Task<IEnumerable<Tarefa>> ListarTarefasPorSprintAsync(int sprintId)
        {
            return await _contexto.Tarefas.Where(t => t.SprintId == sprintId && t.Ativo == true).Include(t => t.Usuario).ToListAsync();
        }
        public async Task<int> DeletarAsync(int tarefaId)
        {
            Tarefa tarefa = await _contexto.Tarefas.FirstOrDefaultAsync(t => t.Id == tarefaId && t.Ativo);
            if (tarefa == null)
            {
                return 0;
            }

            tarefa.Deletar();
            await _contexto.SaveChangesAsync();
            return tarefaId;
        }
    }
}