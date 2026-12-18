namespace Projeto360.Dominio.Entidades
{
    public class Projeto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Ativo { get; set; }
        public Usuario Usuario { get; set; }
        public int UsuarioId { get; set; }
        public List<Historia> Historias { get; set; }
        public List<Sprints> Sprints { get; set; }
        public List<Tarefa> Tarefas { get; set; }
        public List<Usuario> Usuarios { get; set; } = new();

        public void Deletar()
        {
            Ativo = false;
            Sprints = new List<Sprints>();
        }

        public Projeto()
        {
            Ativo = true;

        }
        public void Restaurar()
        {
            Ativo = true;
        }
    }
}