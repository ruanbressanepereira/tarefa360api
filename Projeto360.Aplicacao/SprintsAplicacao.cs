using Projeto360.Dominio.Entidades;
using SQLitePCL;

namespace Projeto360.Aplicacao
{
    public class SprintsAplicacao : ISprintsAplicacao
    {
        private readonly ISprintsRepositorio _sprintsRepositorio;

        public SprintsAplicacao(ISprintsRepositorio sprintsRepositorio)
        {
            _sprintsRepositorio = sprintsRepositorio;
        }



        public async Task<int> CriarAsync(Sprints sprint)
        {
            if (sprint == null)
            {
                throw new Exception("Sprints não pode ser nulo!");
            }

            if (string.IsNullOrEmpty(sprint.Nome))
            {
                throw new Exception("Nome da Sprint não pode ser vazio!");
            }

            sprint.DataInicio = sprint.DataInicio.Date;
            sprint.DataFim = sprint.DataInicio.AddDays(14);

            return await _sprintsRepositorio.SalvarAsync(sprint);
        }
        public async Task AtualizarAsync(Sprints sprint)
        {
            var sprintDominio = await _sprintsRepositorio.ObterAsync(sprint.Id);

            if (sprintDominio == null)
            {
                throw new Exception("Sprint não encontrada!");
            }

            sprintDominio.Nome = sprint.Nome;

            await _sprintsRepositorio.AtualizarAsync(sprintDominio);
        }
        public async Task<Sprints> ObterAsync(int sprintId)
        {
            var sprintDominio = await _sprintsRepositorio.ObterAsync(sprintId);

            if (sprintDominio == null)
            {
                throw new Exception("Sprint não encontrada!");
            }

            return sprintDominio;
        }
        public async Task<List<Sprints>> ObterPorNomeAsync(string SprintNome)
        {
            var sprintDominio = await _sprintsRepositorio.ObterPorNomeAsync(SprintNome);

            if (sprintDominio == null)
            {
                throw new Exception("Sprint não encontrada!");
            }

            return sprintDominio;
        }
        public async Task DeletarAsync(int sprintId)
        {
            var sprintDominio = await _sprintsRepositorio.ObterAsync(sprintId);

            if (sprintDominio == null)
            {
                throw new Exception("Sprint não encontrada!");
            }

            sprintDominio.Ativo = false;

            await _sprintsRepositorio.AtualizarAsync(sprintDominio);
        }
        public async Task<IEnumerable<Sprints>> ListarAsync(bool ativos)
        {
            return await _sprintsRepositorio.ListarAsync(ativos);
        }

    }
}