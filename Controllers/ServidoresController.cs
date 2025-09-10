// Controllers/ServidoresController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MonitoramentoTiAPI.Data;
using MonitoramentoTiAPI.Models;

namespace MonitoramentoTiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServidoresController : ControllerBase
    {
        private readonly ApiDbContext _context;

        // Injeção de dependência do nosso DbContext
        public ServidoresController(ApiDbContext context)
        {
            _context = context;
        }

        // POST: api/servidores
        // Para cadastrar um novo servidor
        [HttpPost]
        public async Task<ActionResult<Servidor>> PostServidor(Servidor servidor)
        {
            // Define o status inicial como "Online" ao cadastrar
            servidor.Status = "Online";
            _context.Servidores.Add(servidor);
            await _context.SaveChangesAsync();

            // Retorna um status 201 Created com os dados do servidor criado
            return CreatedAtAction(nameof(GetServidor), new { id = servidor.Id }, servidor);
        }

        // GET: api/servidores
        // Para listar todos os servidores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Servidor>>> GetServidores()
        {
            var servidores = await _context.Servidores.ToListAsync();
            return Ok(servidores); // Retorna 200 OK com a lista de servidores
        }

        // GET: api/servidores/5
        // Para buscar um servidor específico pelo seu ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Servidor>> GetServidor(int id)
        {
            var servidor = await _context.Servidores.FindAsync(id);

            if (servidor == null)
            {
                return NotFound(); // Retorna 404 Not Found se o servidor não existir
            }

            return Ok(servidor); // Retorna 200 OK com os dados do servidor
        }
        
        // DTO (Data Transfer Object) para a atualização de status
        public class StatusUpdateDto
        {
            public string? Status { get; set; }
        }

        // PUT: api/servidores/5/status
        // Para atualizar o status de um servidor
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateServidorStatus(int id, [FromBody] StatusUpdateDto statusUpdate)
        {
            var servidor = await _context.Servidores.FindAsync(id);

            if (servidor == null)
            {
                return NotFound(); // Retorna 404 se o servidor não for encontrado
            }

            // Atualiza apenas o campo Status
            servidor.Status = statusUpdate.Status;
            _context.Entry(servidor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Servidores.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent(); // Retorna 204 No Content, indicando sucesso na atualização
        }
    }
}