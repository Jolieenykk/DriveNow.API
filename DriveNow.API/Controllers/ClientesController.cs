using DriveNow.API.Data;
using DriveNow.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using DriveNow.API.Services;

namespace DriveNow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
    

        private readonly AppDbContext _context;
        public ClientesController(AppDbContext context)
        {
            _context = context;

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            var cliente = await _context.Clientes.ToListAsync();
            return cliente;
        }
        [HttpPost]

        public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
        {
            if (!ValidadorCpfService.Validar(cliente.Cpf))
                return BadRequest(" esse é CPF inválido");

            if (!cliente.Email.Contains("@"))
                return BadRequest(" esse Email é inválido");

            var existe = await _context.Clientes.AnyAsync(c =>
                c.Email == cliente.Email || c.Cpf == cliente.Cpf);

            if (existe)
                return BadRequest("Email ou CPF já esta cadastrado kk");

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, cliente);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();
            return cliente;
        }

        public async Task<ActionResult> PutCliente(int id, Cliente cliente)
        {
            if (id != cliente.Id) return BadRequest("ID do cliente não foi possivel ser encontrado eita");
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var clienteExistente = await _context.Clientes.FindAsync(id);

            if (clienteExistente == null) { return NotFound(); }

            if (await _context.Clientes.AnyAsync(p => (p.Cpf == cliente.Cpf || p.Email == cliente.Email) && p.Id != id))
            {
                return BadRequest("CPF ou Email já existente em outro cliente.");
            }

            clienteExistente.Nome = cliente.Nome;
            clienteExistente.Email = cliente.Email;
            clienteExistente.Cpf = cliente.Cpf;

            _context.Update(clienteExistente);
            await _context.SaveChangesAsync();
            return Ok(clienteExistente);

            
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
