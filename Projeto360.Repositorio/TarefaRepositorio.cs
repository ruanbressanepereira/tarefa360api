using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Projeto360.Dominio.Entidades;
using Projeto360.Repositorio.Migrations;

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

            return tarefa.ID;
        }

        public async Task<Tarefa> ObterTarefaAsync(int tarefaId)
        {
            return await _contexto.Tarefas.FirstOrDefaultAsync(u => u.ID == tarefaId);
        }

        public async Task AtualizarTarefaAsync(Tarefa tarefa)
        {
            _contexto.Tarefas.Update(tarefa);
            await _contexto.SaveChangesAsync();
        }

        public async Task CompletarTarefaAsync(Tarefa tarefa)
        {
            tarefa.Completa = true;
            tarefa.DataConclusao = DateTime.Now;

            _contexto.Tarefas.Update(tarefa);
            await _contexto.SaveChangesAsync();
        }

        public async Task<IEnumerable<Tarefa>> ListarTarefaAsync(bool ativos)
        {
            return await _contexto.Tarefas.Where(u => u.Ativo == ativos).ToListAsync();
        }

        public async Task<IEnumerable<Tarefa>> ListarTarefasPorUsuarioAsync(int usuarioId)
        {
            return await _contexto.Tarefas.Where(t => t.UsuarioID == usuarioId).ToListAsync();
        }

        public async Task DeletarTarefasPorUsuarioAsync(int usuarioId)
        {
            var tarefas = await _contexto.Tarefas
                .Where(t => t.UsuarioID == usuarioId)
                .ToListAsync();

            foreach (var tarefa in tarefas)
            {
                tarefa.Ativo = false;
                tarefa.Completa = false;
                tarefa.DataConclusao = null;
            }

            await _contexto.SaveChangesAsync();
        }


    }
}