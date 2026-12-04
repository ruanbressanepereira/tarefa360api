using Projeto360.Dominio.Enumeradores;

namespace Projeto360.API.Models.Response
{
    public class SprintsResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int ProjetoId { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public bool Ativo { get; set; }
    }

}