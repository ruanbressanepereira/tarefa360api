using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Projeto360.Dominio.Entidades;

namespace DataAccess.Repositorio
{
    public class SprintRepositorio : BaseRepositorio, ISprintsRepositorio
    {
        public SprintRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }

        public async Task<int> SalvarAsync(Sprints sprint)
        {
            await _contexto.Sprints.AddAsync(sprint);
            await _contexto.SaveChangesAsync();

            return sprint.Id;
        }
        public async Task<Sprints> ObterAsync(int sprintId)
        {
            return await _contexto.Sprints.Where(u => u.Id == sprintId).Where(u => u.Ativo).FirstOrDefaultAsync();
        }
        public async Task<Sprints> ObterPorNomeAsync(string SpritnNome)
        {
            return await _contexto.Sprints.Where(u => u.Nome == SpritnNome).Where(u => u.Ativo).FirstOrDefaultAsync();
        }
        public async Task AtualizarAsync(Sprints sprint)
        {
            _contexto.Sprints.Update(sprint);
            await _contexto.SaveChangesAsync();
        }
        public async Task<IEnumerable<Sprints>> ListarAsync(bool ativos)
        {
            return await _contexto.Sprints.Where(u => u.Ativo == ativos).ToListAsync();
        }

    }
}