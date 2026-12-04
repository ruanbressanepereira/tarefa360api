using Projeto360.Dominio.Entidades;

namespace Projeto360.Servicos.Interface
{
    public interface IJsonPlaceHolder
    {
        Task<List<Tarefa>> ListarTarefas();
    }
}