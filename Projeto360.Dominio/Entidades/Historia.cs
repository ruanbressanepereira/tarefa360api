
using Projeto360.Dominio.Enumeradores;

namespace Projeto360.Dominio.Entidades
{
    public class Historia
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int ProjetoId { get; set; }
        public string Descricao { get; set; }
        // public int SprintId { get; set; }
        // public int UsuarioId { get; set; }
        public Projeto? projeto { get; set; }
        public EstadoHistoria Estado { get; set; }
        public List<Tarefa> Tarefas {get; set;}

    }
}