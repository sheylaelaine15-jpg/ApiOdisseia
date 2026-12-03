using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoFinalDSIICrud.Data;
using ProjetoFinalDSIICrud.Models;

namespace ProjetoFinalDSIICrud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartidasController : ControllerBase
    {
        private readonly DataContext _context;

        public PartidasController(DataContext context)
        {
            _context = context;
        }

        // GET api/partidas?idCampeonato=1&rodada=2&status=Agendada
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Partida>>> Listar(
            [FromQuery] int? idCampeonato, [FromQuery] int? rodada, [FromQuery] string? status)
        {
            var query = _context.TB_PARTIDAS.AsNoTracking().AsQueryable();

            if (idCampeonato.HasValue) query = query.Where(p => p.IdCampeonato == idCampeonato);
            if (rodada.HasValue) query = query.Where(p => p.Rodada == rodada);
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(p => p.Status == status);

            return Ok(await query.OrderBy(p => p.DataHora).ToListAsync());
        }

        // GET api/partidas/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Partida>> Buscar(int id)
        {
            var partida = await _context.TB_PARTIDAS.AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdPartida == id);

            return partida is null ? NotFound(new { mensagem = "Partida não encontrada." }) : Ok(partida);
        }

        // POST api/partidas
        [HttpPost]
        public async Task<ActionResult<Partida>> Criar(Partida partida)
        {
            var erro = Validar(partida);
            if (erro is not null) return BadRequest(new { mensagem = erro });

            partida.IdPartida = 0; // o banco gera o Id
            partida.PlacarEquipe1 = null;
            partida.PlacarEquipe2 = null;
            partida.IdVencedor = null;

            _context.TB_PARTIDAS.Add(partida);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = partida.IdPartida }, partida);
        }

        // PUT api/partidas/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, Partida dados)
        {
            var partida = await _context.TB_PARTIDAS.FindAsync(id);
            if (partida is null) return NotFound(new { mensagem = "Partida não encontrada." });

            var erro = Validar(dados);
            if (erro is not null) return BadRequest(new { mensagem = erro });

            partida.IdCampeonato = dados.IdCampeonato;
            partida.IdEquipe1 = dados.IdEquipe1;
            partida.IdEquipe2 = dados.IdEquipe2;
            partida.Rodada = dados.Rodada;
            partida.Status = dados.Status;
            partida.DataHora = dados.DataHora;
            partida.DefinirVencedor(); // recalcula caso as equipes tenham mudado

            await _context.SaveChangesAsync();
            return Ok(partida);
        }

        // DELETE api/partidas/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var partida = await _context.TB_PARTIDAS.FindAsync(id);
            if (partida is null) return NotFound(new { mensagem = "Partida não encontrada." });

            _context.TB_PARTIDAS.Remove(partida);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PUT api/partidas/5/resultado   body: { "placarEquipe1": 2, "placarEquipe2": 1 }
        // registrarResultado()
        [HttpPut("{id:int}/resultado")]
        public async Task<IActionResult> RegistrarResultado(int id, ResultadoDto resultado)
        {
            var partida = await _context.TB_PARTIDAS.FindAsync(id);
            if (partida is null) return NotFound(new { mensagem = "Partida não encontrada." });

            if (partida.Status == StatusPartida.Cancelada)
                return BadRequest(new { mensagem = "Não é possível registrar resultado de partida cancelada." });

            if (resultado.PlacarEquipe1 < 0 || resultado.PlacarEquipe2 < 0)
                return BadRequest(new { mensagem = "O placar não pode ser negativo." });

            partida.RegistrarResultado(resultado.PlacarEquipe1, resultado.PlacarEquipe2);
            await _context.SaveChangesAsync();
            return Ok(partida);
        }

        // GET api/partidas/5/vencedor
        // definirVencedor()
        [HttpGet("{id:int}/vencedor")]
        public async Task<IActionResult> DefinirVencedor(int id)
        {
            var partida = await _context.TB_PARTIDAS.FindAsync(id);
            if (partida is null) return NotFound(new { mensagem = "Partida não encontrada." });

            if (partida.PlacarEquipe1 is null || partida.PlacarEquipe2 is null)
                return BadRequest(new { mensagem = "A partida ainda não possui resultado registrado." });

            partida.DefinirVencedor();
            await _context.SaveChangesAsync();

            return Ok(new
            {
                partida.IdPartida,
                partida.IdVencedor,
                empate = partida.IdVencedor is null
            });
        }

        private static string? Validar(Partida p)
        {
            if (p.IdCampeonato <= 0) return "IdCampeonato é obrigatório.";
            if (p.IdEquipe1 <= 0 || p.IdEquipe2 <= 0) return "IdEquipe1 e IdEquipe2 são obrigatórios.";
            if (p.IdEquipe1 == p.IdEquipe2) return "As duas equipes devem ser diferentes.";
            if (p.Rodada <= 0) return "A rodada deve ser maior que zero.";
            if (!StatusPartida.Validos.Contains(p.Status))
                return $"Status inválido. Use: {string.Join(", ", StatusPartida.Validos)}.";
            return null;
        }
    }
}
