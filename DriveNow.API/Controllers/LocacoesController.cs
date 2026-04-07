using DriveNow.API.Data;
using DriveNow.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveNow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocacoesController : Controller
    {
        private readonly AppDbContext _context;
        public LocacoesController(AppDbContext context)
        {
            _context = context;

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Locacao>>> GetLocacoes()
        {
            var locacao = await _context.Locacoes.ToListAsync();
            return locacao;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Locacao>> GetLocacao(int id)
        {
            var locacao = await _context.Locacoes.FindAsync(id);
            if (locacao == null) return NotFound();
            return locacao;
        }

        [HttpPost]
        public async Task<ActionResult<Locacao>> PostLocacao(Locacao locacao)
        { 
            var cliente = await _context.Clientes.FindAsync(locacao.ClienteId);
            if (cliente == null)
                return BadRequest("Cliente não foi encontrado");


            var veiculo = await _context.Veiculos.FindAsync(locacao.VeiculoId);
            if (veiculo == null)
                return BadRequest("Veículo foi não encontrado");

           
            if (locacao.DataDevolucao <= locacao.DataRetirada)
                return BadRequest("A data de devolução deve ser maior que a de retirada kk");

            var hoje = DateTime.Now;

            var ocupadoAgora = await _context.Locacoes.AnyAsync(l =>
                l.VeiculoId == locacao.VeiculoId &&
                locacao.DataRetirada <= l.DataDevolucao &&
                locacao.DataDevolucao >= l.DataRetirada
            );

            if (ocupadoAgora)
                return BadRequest("Veículo já está ocupado no momento...");
            var dias = (locacao.DataDevolucao - locacao.DataRetirada).Days;
            locacao.ValorTotal = dias * veiculo.ValorDiaria;

            _context.Locacoes.Add(locacao);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLocacao), new { id = locacao.Id }, locacao);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLocacao(int id)
        {
            var locacao = await _context.Locacoes.FindAsync(id);
            if (locacao == null)
            {
                return NotFound();
            }
            _context.Locacoes.Remove(locacao);
            await _context.SaveChangesAsync();
            return NoContent();
        }


    }
}
