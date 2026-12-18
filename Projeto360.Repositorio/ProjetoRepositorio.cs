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
            var todasTarefas = await _contexto.Tarefas
                .Where(t => t.ProjetoId == projetoId && t.Ativo)
                .CountAsync();
            if (todasTarefas == 0)
            {
                return 0;
            }

            var tarefasConcluidas = await _contexto.Tarefas
                .Where(t => t.Completa && t.ProjetoId == projetoId && t.Ativo)
                .CountAsync();
            return tarefasConcluidas * 100 / todasTarefas;
        }
        public async Task<IEnumerable<Usuario>> ListarUsuariosPorProjetoAsync(int projetoId)
        {
            return await _contexto.Usuarios
                .Where(u => u.Ativo &&
                    (u.Projetos.Any(p => p.Id == projetoId && p.Ativo) ||
                     u.ProjetosParticipados.Any(p => p.Id == projetoId && p.Ativo)))
                .ToListAsync();
        }
        public async Task AdicionarParticipantesAsync(int projetoId, IReadOnlyCollection<int> usuariosIds)
        {
            var projeto = await _contexto.Projetos
                .Include(p => p.Usuarios)
                .FirstOrDefaultAsync(p => p.Id == projetoId && p.Ativo);

            if (projeto == null)
            {
                throw new KeyNotFoundException("Projeto não encontrado ou inativo.");
            }

            var idsUnicos = usuariosIds.Distinct().ToArray();
            var usuarios = await _contexto.Usuarios
                .Where(u => idsUnicos.Contains(u.Id) && u.Ativo)
                .ToListAsync();

            if (usuarios.Count != idsUnicos.Length)
            {
                throw new KeyNotFoundException("Um ou mais usuários não foram encontrados ou estão inativos.");
            }

            foreach (var usuario in usuarios)
            {
                if (!projeto.Usuarios.Any(u => u.Id == usuario.Id))
                {
                    projeto.Usuarios.Add(usuario);
                }
            }

            await _contexto.SaveChangesAsync();
        }
    }
}