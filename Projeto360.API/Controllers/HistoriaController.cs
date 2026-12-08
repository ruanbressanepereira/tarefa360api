using Microsoft.AspNetCore.Mvc;
using Projeto360.API.Models.Request;
using Projeto360.Aplicacao;
using Projeto360.Dominio.Entidades;
using Projeto360.Dominio.Enumeradores;

namespace Projeto360.API
{
    [ApiController]
    [Route("[controller]")]
    public class HistoriaController : ControllerBase
    {
        IHistoriaAplicacao _historiaAplicacao;
        Projeto360Contexto _contexto;

        public HistoriaController(IHistoriaAplicacao historiaAplicacao, Projeto360Contexto contexto)
        {
            _historiaAplicacao = historiaAplicacao;
            _contexto = contexto;
        }


        [HttpGet]
        [Route("ListarEstados")]
        public IActionResult ListarEstados()
        {
            var EstadosValidos = new[] { new {estado = EstadoHistoria.Novo, nome = Enum.GetName(EstadoHistoria.Novo)} }.ToList();
            foreach (EstadoHistoria Estado in Enum.GetValues<EstadoHistoria>())
            {
                if (Estado != EstadoHistoria.Novo)
                {
                    EstadosValidos.Add(new {estado = Estado, nome = Enum.GetName(Estado)});
                }
            }
            return Ok(EstadosValidos);
        }

        [HttpPost]
        [Route("Criar")]
        public async Task<ActionResult> Post([FromBody]HistoriaCriar historia)
        {
            try
            {
                Historia historiaParaCriar = new Historia { Nome = historia.Nome, ProjetoId = historia.ProjetoId, Estado = EstadoHistoria.Novo, Descricao = historia.Descricao /* , UsuarioId = historia.UsuarioId, SprintId = historia.SprintId */ };

                historiaParaCriar.Id = await _historiaAplicacao.SalvarAsync(historiaParaCriar);

                return Ok(historiaParaCriar.Id);
            }
            catch (Exception ex)
            {
                return BadRequest($"Um erro ocorreu ao tentar criar a história: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("Obter/{Id}")]
        public async Task<ActionResult> Get([FromRoute]int Id)
        {
            try
            {
                Historia historia = await _historiaAplicacao.ObterAsync(Id, true);
                return Ok(historia);
            }
            catch (Exception ex)
            {
                return BadRequest($"Um erro ocorreu ao tentar encontrar a história: {ex.Message}");
            }
        }

        [HttpDelete]
        [Route("Deletar/{Id}")]
        public async Task<IActionResult> Delete ([FromRoute]int Id)
        {
            try
            {
                Historia historia = await _historiaAplicacao.ObterAsync(Id, true);

                await _historiaAplicacao.DeletarAsync(Id);
                
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("Listar/{projetoId}")]
        public async Task<ActionResult> Listar ([FromRoute]int projetoId)
        {
            try
            {
                return Ok(await _historiaAplicacao.ListarAsync(projetoId));
            }
            catch
            {
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("ListarTodas/{Ativo}")]
        public async Task<ActionResult> ListarTodas ([FromRoute] bool Ativo)
        {
            try
            {
                return Ok(await _historiaAplicacao.ListarTudo(true));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("ListarInativo/{projetoId}")]
        public async Task<ActionResult> ListarInativo ([FromRoute]int projetoId)
        {
            try
            {
                return Ok(await _historiaAplicacao.ListarInativoAsync(projetoId));
            }
            catch
            {
                return BadRequest();
            }
        }

        [HttpPut]
        [Route("atualizar")]
        public async Task<ActionResult> Put([FromBody]Historia historia)
        {
            try
            {
                await _historiaAplicacao.AtualizarAsync(historia);

                return NoContent();
            }
            catch(Exception ex)
            {
                return BadRequest($"Um erro ocorreu ao tentar atualizar a história: {ex}");
            }
        }

        [HttpPut]
        [Route("restaurar/{Id}")]
        public async Task<ActionResult> Restaurar ([FromRoute] int Id)
        {
            try
            {
               await _historiaAplicacao.RestaurarAsync(Id);

               return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Um erro ocorreu ao restaurar a história: {ex.Message}");
            }
        }
    }
}