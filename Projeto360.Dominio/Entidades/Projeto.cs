namespace Projeto360.Dominio.Entidades
{
    public class Projeto
    {
        public int Id {get; set;}
        public string Nome {get; set;}
        public string Descricao {get; set;}
        public bool Ativo {get; set; }
        public ICollection<Sprints> Sprints {get; set; }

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