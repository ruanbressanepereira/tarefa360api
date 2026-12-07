namespace Projeto360.Dominio.Entidades
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public bool Completa { get; set; }
        public Usuario Usuario {get; set;}
        public int UsuarioId { get; set; }
        public Projeto Projeto {get; set;}
        public Historia Historia {get; set;}
        public Sprints Sprint {get; set;}
    }
}