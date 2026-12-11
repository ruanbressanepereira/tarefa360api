using Projeto360.Dominio.Entidades;
using Projeto360.Dominio.Enumeradores;

namespace Projeto360.API.Models.Tarefas.Response
{
    public class TarefaResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao {get; set;}
        public bool Completa { get; set; }
        public bool Ativo { get; set; }
        public TipoTarefa Tipo {get; set;}
        public int SprintId {get; set;}
        public int HistoriaId {get; set;}
        public int ProjetoId {get; set;}
        public int UsuarioId {get; set;}
        public string UsuarioEmail {get; set;}
    }
}