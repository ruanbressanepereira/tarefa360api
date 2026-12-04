using Projeto360.Dominio.Entidades;
using Projeto360.Dominio.Enumeradores;

public class HistoriaRepositorio : BaseRepositorio, IHistoriaRepositorio
{
    public HistoriaRepositorio(Projeto360Contexto contexto) : base(contexto)
    {
    }

    public async Task AtualizarAsync(Historia historia)
    {
        _contexto.Update(historia);
        _contexto.SaveChanges();
    }

    public async Task<IEnumerable<Historia>> ListarAsync(int projetoId, bool ativo)
    {
        return _contexto.Historias.Where(h => (h.Estado == (EstadoHistoria)5 != ativo) && h.ProjetoId == projetoId);
    }

    public async Task<IEnumerable<Historia>> ListarTudoAsync(bool ativo)
    {
        return _contexto.Historias.Where(h => h.Estado == (EstadoHistoria)5 != ativo);
    }

    public async Task<Historia> ObterAsync(int historiaId, bool Ativo)
    {
        return _contexto.Historias.FirstOrDefault(h => h.Id == historiaId && h.Estado == (EstadoHistoria)5 != Ativo);
    }

    public async Task<int> SalvarAsync(Historia historia)
    {
        _contexto.Historias.Add(historia);
        _contexto.SaveChanges();

        return historia.Id;
    }
}