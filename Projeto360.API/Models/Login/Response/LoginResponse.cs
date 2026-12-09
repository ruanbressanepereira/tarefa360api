using Projeto360.Dominio.Enumeradores;

namespace Projeto360.API.Models.Response
{
    public class LoginResponse
    {
        public int Id { get; set; }
        public string Nome {get; set;}
        public string Email {get; set;}
        public TiposUsuario TipoUsuario {get; set;}
    }
}