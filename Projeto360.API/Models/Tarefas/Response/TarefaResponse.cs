namespace Projeto360.API.Models.Tarefas.Response
{
    public class TarefaResponse
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public bool Completa { get; set; }
        public DateTime? DataConclusao { get; set; }

    }
}