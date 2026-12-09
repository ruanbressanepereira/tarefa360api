using Projeto360.Aplicacao;
using Projeto360.Dominio.Entidades;
using Projeto360.Dominio.Enumeradores;

public class HistoriaAplicacao : IHistoriaAplicacao
{
    readonly IHistoriaRepositorio _historiaRepositorio;
    public HistoriaAplicacao (IHistoriaRepositorio historiaRepositorio)
    {
        _historiaRepositorio = historiaRepositorio;
    }
    public async Task AtualizarAsync(Historia historia)
    {
        ValidarInformacoes(historia);
        Historia historiaEncontrada = await _historiaRepositorio.ObterAsync(historia.Id, true);
        if (historiaEncontrada == null)
        throw new Exception("Historia não encontrada");

        historiaEncontrada.Nome = historia.Nome;
        historiaEncontrada.Descricao = historia.Descricao;
        historiaEncontrada.ProjetoId = historia.ProjetoId;
        historiaEncontrada.Estado = historia.Estado;
        
        await _historiaRepositorio.AtualizarAsync(historiaEncontrada);
    }

    public async Task<IEnumerable<Historia>> ListarAsync(int projetoId)
    {
        return await _historiaRepositorio.ListarAsync(projetoId, true);
    }

    public async Task<IEnumerable<Historia>> ListarTudo(bool ativo)
    {
        return await _historiaRepositorio.ListarTudoAsync(ativo);
    }

    public async Task<IEnumerable<Historia>> ListarInativoAsync(int projetoId)
    {
        return await _historiaRepositorio.ListarAsync(projetoId, false);
    }

    public async Task<Historia> ObterAsync(int historiaId, bool Ativo)
    {
        Historia historiaEncontrada = await _historiaRepositorio.ObterAsync(historiaId, Ativo);

        if (historiaEncontrada == null)
        throw new Exception("Historia não encontrada");

        return historiaEncontrada;
    }

    public async Task DeletarAsync(int historiaId)
    {
        Historia historia = await ObterAsync(historiaId, true);
        historia.Estado = EstadoHistoria.Removido;

        await AtualizarAsync(historia);
    }

    public async Task RestaurarAsync(int historiaId)
    {
        Historia historia = await ObterAsync(historiaId, false);
        if (historia == null)
        throw new Exception("Historia não encontrada");
        historia.Estado = EstadoHistoria.Novo;

        ValidarInformacoes(historia);
        
        await _historiaRepositorio.AtualizarAsync(historia);
    }

    public async Task<int> SalvarAsync(Historia historia)
    {
        ValidarInformacoes(historia);
        return await _historiaRepositorio.SalvarAsync(historia);
    }

    private void ValidarInformacoes (Historia historia)
    {
        // Fazer checagem de depedencia depois: usar if junto com outras classes de aplicação para ver se o id de usuário é válido e também se o id de projeto é valido.
        if (string.IsNullOrWhiteSpace(Enum.GetName<EstadoHistoria>(historia.Estado)))
        {
            throw new Exception("O Estado deve ser válido!");
        }
        if (string.IsNullOrWhiteSpace(historia.Nome))
        {
            throw new Exception("O nome da história não pode ser vazio.");
        }
    }
}