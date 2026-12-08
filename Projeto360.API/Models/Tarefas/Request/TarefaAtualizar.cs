using Projeto360.Dominio.Enumeradores;

namespace Projeto360.API.Models.Request
{
    public class TarefaAtualizar
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao {get; set;}
        public int UsuarioID { get; set; }
        public int ProjetoId {get; set;}
        public int SprintId {get; set;}
        public int HistoriaId {get; set;}
        public TipoTarefa Tipo {get; set;}
        
    }
}