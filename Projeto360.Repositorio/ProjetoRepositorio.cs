using Microsoft.EntityFrameworkCore;
using Projeto360.Dominio.Entidades;

namespace DataAccess.Repositorio
{
    public class ProjetoRepositorio : BaseRepositorio, IProjetoRepositorio
    {
        public ProjetoRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }
        public async Task<int> SalvarAsync(Projeto projeto)
        {
            Console.WriteLine(projeto.UsuarioId);
            await _contexto.Projetos.AddAsync(projeto);
            await _contexto.SaveChangesAsync();

            return projeto.Id;
        }
        public async Task AtualizarAsync(Projeto projeto)
        {
            _contexto.Projetos.Update(projeto);
            await _contexto.SaveChangesAsync();
        }
        public async Task<Projeto> ObterAsync(int projetoId, bool ativo)
        {
            return await _contexto.Projetos.Where(u => u.Id == projetoId).Where(u => u.Ativo == ativo).FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<Projeto>> ListarAsync(bool ativo)
        {
            return await _contexto.Projetos.Where(u => u.Ativo == ativo).ToListAsync();
        }
        public async Task<int> CalcularProgresso(int projetoId)
        {
            var todasTarefas = await _contexto.Tarefas.Where(t => t.ProjetoId == projetoId).CountAsync();
            var tarefasConcluidas = await _contexto.Tarefas.Where(t => t.Completa == true && t.ProjetoId == projetoId).CountAsync();
            return tarefasConcluidas*100/todasTarefas;
        }
    }
}