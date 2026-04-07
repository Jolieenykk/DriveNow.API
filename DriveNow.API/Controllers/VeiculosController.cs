using DriveNow.API.Data;
using DriveNow.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DriveNow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VeiculosController : Controller
    {       
        private readonly AppDbContext _context;
        public VeiculosController(AppDbContext context)
        {
            _context = context;

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Veiculo>>> GetVeiculos()
        {
            var veiculo = await _context.Veiculos.ToListAsync();
            return veiculo;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Veiculo>> GetVeiculo(int id)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo == null) return NotFound();
            return veiculo;
        }

        [HttpPost]
        public async Task<ActionResult<Veiculo>> PostVeiculo(Veiculo veiculo)
        {
          
            var agencia = await _context.Agencias.FindAsync(veiculo.AgenciaId);
            if (agencia == null)
                return BadRequest("Agência não foi possivel ser encontrada");

           
            var placaExiste = await _context.Veiculos
                .AnyAsync(v => v.Placa == veiculo.Placa);

            if (placaExiste)
                return BadRequest("Placa ja esta cadastrada");

            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVeiculo), new { id = veiculo.Id }, veiculo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutVeiculo(int id, Veiculo veiculo)
        {
            if (id != veiculo.Id)
                return BadRequest("ID é inválido");

            var veiculoExistente = await _context.Veiculos.FindAsync(id);
            if (veiculoExistente == null)
                return NotFound();

            // 🚫 Verificar placa duplicada
            var placaExiste = await _context.Veiculos.AnyAsync(v =>
                v.Placa == veiculo.Placa && v.Id != id);

            if (placaExiste)
                return BadRequest("Placa já foi cadastrada!");

            // 🔍 Verificar se agência existe
            var agencia = await _context.Agencias.FindAsync(veiculo.AgenciaId);
            if (agencia == null)
                return BadRequest("Agência não foi possivel ser encontrada");

            // ✏️ Atualizar dados
            veiculoExistente.Modelo = veiculo.Modelo;
            veiculoExistente.Placa = veiculo.Placa;
            veiculoExistente.ValorDiaria = veiculo.ValorDiaria;
            veiculoExistente.AgenciaId = veiculo.AgenciaId;

            await _context.SaveChangesAsync();

            return Ok(veiculoExistente);
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVeiculo(int id)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo == null)
            {
                return NotFound();
            }
            _context.Veiculos.Remove(veiculo);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
