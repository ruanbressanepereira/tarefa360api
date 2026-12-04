namespace Projeto360.Dominio.Entidades
{
    public class Projeto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Ativo { get; set; }

        public List<Historia> Historias { get; set; }

        public void Deletar()
        {
            Ativo = false;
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