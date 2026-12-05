using Projeto360.Dominio.Enumeradores;

namespace Projeto360.API.Models.Request
{
    public class HistoriaCriar
    {
        public string Nome { get; set; }
        public int ProjetoId { get; set; }
        public string Descricao { get; set; }
        // public int SprintId { get; set; }
        // public int UsuarioId { get; set; }
    }
}