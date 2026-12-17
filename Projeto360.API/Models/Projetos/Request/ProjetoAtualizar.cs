namespace Projeto360.API.Models.Request
{
    public class ProjetoAtualizar
    {
        public int Id {get; set;}
        public string Nome {get; set;}
        public string Descricao {get; set;}
        public int UsuarioId {get; set;}
    }
}