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
            await _contexto.Projetos.AddAsync(projeto);
            await _contexto.SaveChangesAsync();

            return projeto.Id;
        }
        public async Task AtualizarAsync(Projeto projeto)
        {
            _contexto.Projetos.Update(projeto);
            await _contexto.SaveChangesAsync();
        }
        public async Task<Projeto> ObterAsync(int projetoId, bool Ativo)
        {
            return await _contexto.Projetos.Where(u => u.Id == projetoId).Where(u => u.Ativo == Ativo).FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<Projeto>> ListarAsync(bool ativo)
        {
            return await _contexto.Projetos.Where(u => u.Ativo == ativo).ToListAsync();
        }
    }
}