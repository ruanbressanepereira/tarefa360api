using Projeto360.Dominio.Entidades;

namespace Projeto360.Aplicacao
{
    public interface ISprintsAplicacao
    {
        Task<int> CriarAsync(Sprints sprint);
        Task<Sprints> ObterAsync(int sprintId);
        Task<Sprints> ObterPorNomeAsync(string SprintNome);
        Task AtualizarAsync(Sprints sprint);
        Task DeletarAsync(int sprintId);
        Task<IEnumerable<Sprints>> ListarAsync(bool ativos);

    }
}