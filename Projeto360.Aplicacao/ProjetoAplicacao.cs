using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao
{
    public class ProjetoAplicacao : IProjetoAplicacao
    {
        readonly IProjetoRepositorio _ProjetoRepositorio;
        public ProjetoAplicacao(IProjetoRepositorio ProjetoRepositorio)
        {
            _ProjetoRepositorio = ProjetoRepositorio;
        }

        public async Task<int> CriarProjetoAsync(Projeto projeto)
        {
            if (projeto == null)
            {
                throw new Exception("Projeto não pode ser nulo!");
            }

            ValidarInformaçõesProjeto(projeto);

            return await _ProjetoRepositorio.SalvarAsync(projeto);
        }

        public async Task AtualizarProjetoAsync(Projeto projeto)
        {
            var projetoDominio = await _ProjetoRepositorio.ObterAsync(projeto.Id, true);

            if (projetoDominio == null)
            {
                throw new Exception("Projeto não encontrado!");
            }

            ValidarInformaçõesProjeto(projeto);

            projetoDominio.Nome = projeto.Nome;
            projetoDominio.Descricao = projeto.Descricao;
            projetoDominio.UsuarioId = projeto.UsuarioId;

            await _ProjetoRepositorio.AtualizarAsync(projetoDominio);
        }

        public async Task<Projeto> ObterAsync(int projetoId)
        {
            var projetoDominio = await _ProjetoRepositorio.ObterAsync(projetoId, true);

            if (projetoDominio == null)
            {
                throw new Exception("Projeto não encontrado!");
            }

            return projetoDominio;
        }

        public async Task DeletarProjetoAsync(int projetoId)
        {
            var projetoDominio = await _ProjetoRepositorio.ObterAsync(projetoId, true);

            if (projetoDominio == null)
            {
                throw new Exception("Projeto não encontrado!");
            }

            projetoDominio.Deletar();

            await _ProjetoRepositorio.AtualizarAsync(projetoDominio);
        }

        public async Task RestaurarProjetoAsync(int projetoId)
        {
            var projetoDominio = await _ProjetoRepositorio.ObterAsync(projetoId, false);

            if (projetoDominio == null)
            {
                throw new Exception("Projeto não encontrado!");
            }

            projetoDominio.Restaurar();

            await _ProjetoRepositorio.AtualizarAsync(projetoDominio);
        }

        public async Task<IEnumerable<Projeto>> ListarProjetoAsync(bool ativos)
        {
            return await _ProjetoRepositorio.ListarAsync(ativos);
        }
        public async Task<int> CalcularProgresso(int projetoId)
        {
            return await _ProjetoRepositorio.CalcularProgresso(projetoId);
        }
        public async Task<IEnumerable<Usuario>> ListarUsuariosPorProjetoAsync(int projetoId)
        {
            return await _ProjetoRepositorio.ListarUsuariosPorProjetoAsync(projetoId);
        }
        public async Task AdicionarParticipantesAsync(int projetoId, IReadOnlyCollection<int> usuariosIds)
        {
            if (projetoId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(projetoId), "O ID do projeto deve ser maior que zero.");
            }

            if (usuariosIds == null || usuariosIds.Count == 0)
            {
                throw new ArgumentException("Informe ao menos um usuário para adicionar.", nameof(usuariosIds));
            }

            if (usuariosIds.Any(usuarioId => usuarioId <= 0))
            {
                throw new ArgumentException("Os IDs dos usuários devem ser maiores que zero.", nameof(usuariosIds));
            }

            await _ProjetoRepositorio.AdicionarParticipantesAsync(projetoId, usuariosIds);
        }



        #region Util
        private static void ValidarInformaçõesProjeto(Projeto Projeto)
        {
            if (string.IsNullOrEmpty(Projeto.Nome))
            {
                throw new Exception("Nome do projeto não pode ser vazio.");
            }
            if (Projeto.UsuarioId <= 0)
            {
                throw new Exception("O usuário responsável pelo projeto deve ser informado.");
            }
        }

        #endregion

    }

}
