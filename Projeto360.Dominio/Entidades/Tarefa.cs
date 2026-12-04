namespace Projeto360.Dominio.Entidades
{
    public class Tarefa
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public bool Completa { get; set; }
        public DateTime? DataConclusao { get; set; }
        public bool Ativo { get; set; }
        public int UsuarioID { get; set; }
        public Usuario Usuario { get; set; }
        public Historia Historia {get; set;}
    }
}