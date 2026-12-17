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
            
            if (projeto.UsuarioId < 0)
            {
                throw new Exception("Usuario não pode ser nulo");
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
            var projetoDominio = await _ProjetoRepositorio.CalcularProgresso(projetoId);

            if (projetoDominio < 0)
            {
                throw new Exception("Sem tarefas existentes.");
            }
            return projetoDominio;
        }



        #region Util
        private static void ValidarInformaçõesProjeto(Projeto Projeto)
        {
            if (string.IsNullOrEmpty(Projeto.Nome))
            {
                throw new Exception("Nome do projeto não pode ser vazio.");
            }
        }
        
        #endregion

    }

}
