using Projeto360.Dominio.Enumeradores;

namespace Projeto360.API.Models.Request
{
    public class SprintsAtualizar
    {
        public int Id {get; set; }
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public bool Ativo { get; set; }
    }
}