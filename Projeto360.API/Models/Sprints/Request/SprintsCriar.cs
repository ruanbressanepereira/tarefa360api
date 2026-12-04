using Projeto360.Dominio.Entidades;

namespace Projeto360.API.Models.Request
{
    public class SprintsCriar
    {
        public string Nome { get; set; }
        public int ProjetoId { get; set; }
        public DateTime DataInicio { get; set; }
    }
}