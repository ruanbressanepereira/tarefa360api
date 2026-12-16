using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao
{
    public class TarefaAplicacao : ITarefaAplicacao
    {
        private readonly ITarefaRepositorio _tarefaRepositorio;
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

        public async Task<int> AtualizarTarefaAsync(Tarefa tarefa)
        {
            var tarefaDominio = await _tarefaRepositorio.ObterTarefaAsync(tarefa.Id);

            if (tarefaDominio == null)
            {
                throw new Exception("Tarefa não encontrada!");
            }

            ValidarInformaçõesTarefa(tarefa);

            tarefaDominio.Nome = tarefa.Nome;
            tarefaDominio.Descricao = tarefa.Descricao;
            tarefaDominio.HistoriaId = tarefa.HistoriaId;
            tarefaDominio.SprintId = tarefa.SprintId;
            tarefaDominio.UsuarioId = tarefa.UsuarioId;
            tarefaDominio.ProjetoId = tarefa.ProjetoId;
            tarefaDominio.Tipo = tarefa.Tipo;

            return await _tarefaRepositorio.AtualizarTarefaAsync(tarefaDominio);
        }

        public async Task CompletarTarefaAsync(Tarefa tarefa)
        {
            var tarefaDominio = await _tarefaRepositorio.ObterTarefaAsync(tarefa.Id);

            if (tarefaDominio == null)
            {
                throw new Exception("Tarefa não encontrada!");
            }

            tarefaDominio.ConcluirTarefa();

            await _tarefaRepositorio.AtualizarTarefaAsync(tarefaDominio);
        }

        public async Task ReabrirTarefaAsync(int tarefaId)
        {
            var tarefaDominio = await _tarefaRepositorio.ObterTarefaAsync(tarefaId);

            if (tarefaDominio == null)
            {
                throw new Exception("Tarefa não encontrada!");
            }

            tarefaDominio.ReabrirTarefa();

            await _tarefaRepositorio.AtualizarTarefaAsync(tarefaDominio);
        }

        public async Task<IEnumerable<Tarefa>> ListarTarefasAsync(bool estado)
        {
            return await _tarefaRepositorio.ListarTarefaAsync(estado);
        }

        public async Task<IEnumerable<Tarefa>> ListarTarefasPorHistoriaAsync(int historiaId)
        {
            return await _tarefaRepositorio.ListarTarefasPorHistoriaAsync(historiaId);
        }
        public async Task<IEnumerable<Tarefa>> ListarTarefasPorSprintAsync(int sprintId)
        {
            return await _tarefaRepositorio.ListarTarefasPorSprintAsync(sprintId);
        }


        #region Util
        private static void ValidarInformaçõesTarefa(Tarefa tarefa)
        {
            if (string.IsNullOrWhiteSpace(tarefa.Nome))
            {
                throw new Exception("Nome da tarefa não pode ser vazia.");
            }
            if (tarefa.UsuarioId <= 0)
            {
                throw new Exception("Usuario não pode ser nulo");
            }
            if (tarefa.SprintId <= 0)
            {
                throw new Exception("Sprint não pode ser nulo");
            }
            if (tarefa.HistoriaId <= 0)
            {
                throw new Exception("Historia não pode ser nulo");
            }
            if (tarefa.ProjetoId <= 0)
            {
                throw new Exception("Projeto não pode ser nulo");
            }
        }

        public async Task<int> DeletarTarefaAsync(int tarefaId)
        {
            var Id = await _tarefaRepositorio.DeletarAsync(tarefaId);
            if (Id > 0)
            {
                return Id;
            }
            else
            {
                throw new Exception("Tarefa não encontrada");
            }


        }


        #endregion



    }
}