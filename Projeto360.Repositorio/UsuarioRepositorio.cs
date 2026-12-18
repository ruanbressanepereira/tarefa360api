using Microsoft.EntityFrameworkCore;
using Projeto360.Dominio.Entidades;

namespace DataAccess.Repositorio
{
    public class UsuarioRepositorio : BaseRepositorio, IUsuarioRepositorio
    {
        public UsuarioRepositorio(Projeto360Contexto contexto) : base(contexto)
        {
        }
        public async Task<int> SalvarAsync(Usuario usuario)
        {
            await _contexto.Usuarios.AddAsync(usuario);
            await _contexto.SaveChangesAsync();

            return usuario.Id;
        }
        public async Task AtualizarAsync(Usuario usuario)
        {
            _contexto.Usuarios.Update(usuario);
            await _contexto.SaveChangesAsync();
        }
        public async Task<Usuario> ObterAsync(int usuarioId)
        {
            return await _contexto.Usuarios.Where(u => u.Id == usuarioId).Where(u => u.Ativo).FirstOrDefaultAsync();
        }
        public async Task<Usuario> ObterAsync(int usuarioId, bool ativo)
        {
            return await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId && u.Ativo == ativo);
        }
        public async Task<Usuario> ObterPorEmailAsync(string email)
        {
            return await _contexto.Usuarios.Where(u => u.Email == email).Where(u => u.Ativo).FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<Usuario>> ListarAsync(bool ativo)
        {
            return await _contexto.Usuarios.Where(u => u.Ativo == ativo).ToListAsync();
        }
    }
}