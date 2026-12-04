namespace Projeto360.API.Models.Request
{
    using Projeto360.Dominio.Enumeradores;
    public class UsuarioAtualizar
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public TiposUsuario TipoUsuario { get; set; }
        public string Senha { get; set; }
    }
}