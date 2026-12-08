namespace Projeto360.Dominio.Entidades
{
    public class Sprints
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public bool Ativo { get; set; }


        public int ProjetoId { get; set; }
        public Projeto Projetos { get; set; }
        public List<Tarefa> Tarefas {get; set;}

        public Sprints()
        {
            Ativo = true;
        }

    }
}