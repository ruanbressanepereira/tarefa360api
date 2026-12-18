using Projeto360.Dominio.Enumeradores;

namespace Projeto360.Dominio.Entidades
{

    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public bool Ativo { get; set; }
        public TiposUsuario TipoUsuario { get; set; }
        public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
        public List<Projeto> Projetos { get; set; }
        public List<Projeto> ProjetosParticipados { get; set; } = new();

        public Usuario()
        {
            Ativo = true;
            Tarefas = new List<Tarefa>();
        }

        public void Deletar()
        {
            Ativo = false;
        }
        public void Restaurar()
        {
            Ativo = true;
        }


    }
}