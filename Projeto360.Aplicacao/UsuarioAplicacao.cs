using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao
{
    public class UsuarioAplicacao : IUsuarioAplicacao
    {
        readonly IUsuarioRepositorio _usuarioRepositorio;
        public UsuarioAplicacao(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task<int> CriarAsync(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new Exception("Usuário não pode ser nulo!");
            }

            if (string.IsNullOrEmpty(usuario.Senha))
            {
                throw new Exception("Senha do usuário não pode ser vazio.");
            }

            ValidarInformaçõesUsuario(usuario);

            return await _usuarioRepositorio.SalvarAsync(usuario);
        }

        public async Task AtualizarAsync(Usuario usuario)
        {
            var usuarioDominio = await _usuarioRepositorio.ObterAsync(usuario.Id);

            if (usuarioDominio == null)
            {
                throw new Exception("Usuário não encontrado!");
            }

            if (usuarioDominio.Senha != usuario.Senha)
            {
                throw new Exception("Senha inválida!");
            }

            ValidarInformaçõesUsuario(usuario);

            usuarioDominio.Nome = usuario.Nome;
            usuarioDominio.Email = usuario.Email;
            usuarioDominio.TipoUsuario = usuario.TipoUsuario;

            await _usuarioRepositorio.AtualizarAsync(usuarioDominio);
        }

        public async Task AlterarSenhaAsync(Usuario usuario, string novaSenha)
        {
            var usuarioDominio = await _usuarioRepositorio.ObterAsync(usuario.Id);

            if (usuarioDominio == null)
            {
                throw new Exception("Usuário não encontrado!");
            }
            if (usuarioDominio.Senha != novaSenha)
            {
                throw new Exception("Senha antiga inválida!");
            }

            usuarioDominio.Senha = usuario.Senha;

            await _usuarioRepositorio.AtualizarAsync(usuarioDominio);
        }

        public async Task<Usuario> ObterAsync(int usuarioId)
        {
            var usuarioDominio = await _usuarioRepositorio.ObterAsync(usuarioId);

            if (usuarioDominio == null)
            {
                throw new Exception("Usuário não encontrado!");
            }

            return usuarioDominio;
        }

        public async Task<Usuario> ObterPorEmailAsync(string email)
        {
            var usuarioDominio = await _usuarioRepositorio.ObterPorEmailAsync(email);

            if (usuarioDominio == null)
            {
                throw new Exception("Usuário não encontrado!");
            }

            return usuarioDominio;
        }

        public async Task DeletarAsync(int usuarioId)
        {
            var usuarioDominio = await _usuarioRepositorio.ObterAsync(usuarioId);

            if (usuarioDominio == null)
            {
                throw new Exception("Usuário não encontrado!");
            }

            usuarioDominio.Deletar();

            await _usuarioRepositorio.AtualizarAsync(usuarioDominio);
        }

        public async Task RestaurarAsync(int usuarioId)
        {
            var usuarioDominio = await _usuarioRepositorio.ObterAsync(usuarioId, false);

            if (usuarioDominio == null)
            {
                throw new Exception("Usuário não encontrado!");
            }

            usuarioDominio.Restaurar();

            await _usuarioRepositorio.AtualizarAsync(usuarioDominio);
        }
        
        public async Task<IEnumerable<Usuario>> ListarAsync(bool ativos)
        {
            return await _usuarioRepositorio.ListarAsync(ativos);
        }



        #region Util
        private static void ValidarInformaçõesUsuario(Usuario usuario)
        {
            if (string.IsNullOrEmpty(usuario.Nome))
            {
                throw new Exception("Nome do usuário não pode ser vazio.");
            }
            if (string.IsNullOrEmpty(usuario.Email))
            {
                throw new Exception("Email do usuário não pode ser vazio.");
            }
        }


        #endregion

    }

}

