using Projeto360.Dominio.Enumeradores;

namespace Projeto360.Dominio.Entidades
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao {get; set;}
        public bool Completa { get; set; }
        public Usuario Usuario {get; set;}
        public int UsuarioId { get; set; }
        public Projeto Projeto {get; set;}
        public int ProjetoId{get; set;}
        public Historia Historia {get; set;}
        public int HistoriaId {get; set;}
        public Sprints Sprint {get; set;}
        public int SprintId {get; set;}
        public TipoTarefa Tipo {get; set;}
        public bool Ativo {get; set;}

        public Tarefa()
        {
            Completa = false;
            Ativo = true;
        }
        public void ConcluirTarefa()
        {
            Completa = true;
        }
        public void ReabrirTarefa()
        {
            Completa = false;
        }
        public void Deletar()
        {
            Ativo = false;
        }
    }
}