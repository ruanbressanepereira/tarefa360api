using Projeto360.Dominio.Entidades;
using Projeto360.Servicos.Interface;

namespace Projeto360.Aplicacao
{
    public class TarefaAplicacao : ITarefaAplicacao
    {
        // private readonly IJsonPlaceHolder _jsonPlaceHolderServico;
        private readonly ITarefaRepositorio _tarefaRepositorio;

        // public TarefaAplicacao(IJsonPlaceHolder jsonPlaceHolderServico)
        // {
        //     _jsonPlaceHolderServico = jsonPlaceHolderServico;
        // }

        public TarefaAplicacao(ITarefaRepositorio tarefaRepositorio)
        {
            _tarefaRepositorio = tarefaRepositorio;
        }


        public async Task<int> CriarTarefaAsync(Tarefa tarefa)
        {
            if (tarefa == null)
            {
                throw new Exception("Tarefa não pode ser nula");
            }

            ValidarInformaçõesTarefa(tarefa);

            tarefa.Ativo = true;

            return await _tarefaRepositorio.SalvarTarefaAsync(tarefa);

        }

        public async Task<Tarefa> ObterTarefaAsync(int tarefaId)
        {
            var tarefaDominio = await _tarefaRepositorio.ObterTarefaAsync(tarefaId);

            if (tarefaDominio == null)
            {
                throw new Exception("Tarefa não encontrada!");
            }

            return tarefaDominio;
        }

        public async Task AtualizarTarefaAsync(Tarefa tarefa)
        {
            var tarefaDominio = await _tarefaRepositorio.ObterTarefaAsync(tarefa.ID);

            if (tarefaDominio == null)
            {
                throw new Exception("Tarefa não encontrada!");
            }

            ValidarInformaçõesTarefa(tarefa);

            tarefaDominio.Nome = tarefa.Nome;
            tarefaDominio.Completa = tarefa.Completa;
            tarefaDominio.DataConclusao = tarefa.DataConclusao;

            await _tarefaRepositorio.AtualizarTarefaAsync(tarefaDominio);

        }

        public async Task CompletarTarefaAsync(Tarefa tarefa)
        {
            var tarefaDominio = await _tarefaRepositorio.ObterTarefaAsync(tarefa.ID);

            if (tarefaDominio == null)
            {
                throw new Exception("Tarefa não encontrada!");
            }

            tarefaDominio.Completa = true;
            tarefaDominio.DataConclusao = DateTime.Now;

            await _tarefaRepositorio.AtualizarTarefaAsync(tarefaDominio);
        }

        public async Task DeletarTarefaAsync(int tarefaId)
        {
            var tarefaDominio = await _tarefaRepositorio.ObterTarefaAsync(tarefaId);

            if (tarefaDominio == null)
            {
                throw new Exception("Tarefa não encontrada!");
            }

            tarefaDominio.Ativo = false;
            tarefaDominio.Completa = false;
            tarefaDominio.DataConclusao = null;

            await _tarefaRepositorio.AtualizarTarefaAsync(tarefaDominio);
        }

        public async Task<IEnumerable<Tarefa>> ListarTarefasAsync(bool ativos)
        {
            return await _tarefaRepositorio.ListarTarefaAsync(ativos);
        }

        public async Task<IEnumerable<Tarefa>> ListarTarefasPorUsuarioAsync(int usuarioId)
        {
            return await _tarefaRepositorio.ListarTarefasPorUsuarioAsync(usuarioId);
        }

        public async Task DeletarTarefasPorUsuarioAsync(int usuarioId)
        {
            await _tarefaRepositorio.DeletarTarefasPorUsuarioAsync(usuarioId);
        }

        #region Util
        private static void ValidarInformaçõesTarefa(Tarefa tarefa)
        {
            if (string.IsNullOrWhiteSpace(tarefa.Nome))
            {
                throw new Exception("Nome da tarefa não pode ser vazia.");
            }
        }


        #endregion



    }
}