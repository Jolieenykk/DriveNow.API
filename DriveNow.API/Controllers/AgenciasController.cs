using DriveNow.API.Data;
using DriveNow.API.Models;
using DriveNow.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;    

namespace DriveNow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgenciasController : Controller
    {

        private readonly AppDbContext _context;
        private readonly ViaCepServices _viaCepService;

        public AgenciasController(AppDbContext context, ViaCepServices viaCepService)
        {
            _context = context;
            _viaCepService = viaCepService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAgencias()
        {
            var agencias = await _context.Agencias.ToListAsync();
            return Ok(agencias);
        }
        [HttpPost]
        public async Task<ActionResult<Agencia>> PostAgencia(Agencia agencia)
        {
            var endereco = await _viaCepService.BuscarCep(agencia.Cep);
            if (endereco != null)
            {
                agencia.Logradouro = endereco.logradouro;
                agencia.Bairro = endereco.bairro;
                agencia.Localidade = endereco.localidade;
                agencia.Uf = endereco.uf;
            }
            else
            {
                return NotFound("CEP inválido ou não foi encontrado.");
            }

            _context.Agencias.Add(agencia);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAgencias), new { id = agencia.Id }, agencia);

        }


        [HttpGet("{id}")]

        public async Task<ActionResult<Agencia>> GetAgenciaID(int id)
        {
            var agencia = await _context.Agencias.FindAsync(id);
            if (agencia == null) return NotFound();
            return agencia;
        }

        [HttpPut("{id}")]

        public async Task<ActionResult> PutAgencia(int id, Agencia agencia)
        {
            if (id != agencia.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var enderecoExistente = await _context.Agencias.FindAsync(id);

            if (enderecoExistente == null)
            {
                return NotFound();
            }
            if (string.IsNullOrEmpty(agencia.Cep) || agencia.Cep.Length != 8)
            {
                return BadRequest("O campo CEP é obrigatório.");
            }
            else
            {
                var enderecoViaCep = await _viaCepService.BuscarCep(agencia.Cep);
                enderecoExistente.Logradouro = enderecoViaCep.logradouro;
                enderecoExistente.Bairro = enderecoViaCep.bairro;
                enderecoExistente.Localidade = enderecoViaCep.localidade;
                enderecoExistente.Uf = enderecoViaCep.uf;
            }
            enderecoExistente.NomeFantasia = agencia.NomeFantasia;
       

            _context.Update(enderecoExistente);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        public async Task<ActionResult> DeleteAgencia(int id)
        {
            var agencia = await _context.Agencias.FindAsync(id);
            if (agencia == null)
            {
                return NotFound();
            }
            _context.Agencias.Remove(agencia);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
