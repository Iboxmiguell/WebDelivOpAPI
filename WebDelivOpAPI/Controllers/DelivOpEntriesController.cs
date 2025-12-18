using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDelivOpAPI.Data;
using WebDelivOpAPI.Models;

namespace WebDelivOpAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DelivOpEntriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DelivOpEntriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DelivOpEntry>>> GetDelivOpEntries()
        {
            return await _context.DelivOpEntries.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DelivOpEntry>> GetDelivOpEntry(int id)
        {
            // Database
            var delivOpEntry = await _context.DelivOpEntries.FindAsync(id);

            if (delivOpEntry == null)
            {
                return NotFound();
            }
            return delivOpEntry;
        }

        // POST: api/DelivOpEntries Simple
        /*
        [HttpPost]
        public async Task<ActionResult<DelivOpEntry>> PostDelivOpEntry(DelivOpEntry delivOpEntry)
        {
            delivOpEntry.IdPedido = 0;

            _context.DelivOpEntries.Add(delivOpEntry);

            await _context.SaveChangesAsync();

            return Created("", delivOpEntry);
        }
        */

        // POST: api/DelivOpEntries Tomando en cuenta el IdCliente asociado con el RutCliente
        [HttpPost]
        public async Task<ActionResult<DelivOpEntry>> PostDelivOpEntry(DelivOpEntry delivOpEntry)
        {
            // 1) Verificar si el RUT viene vacío
            if (string.IsNullOrWhiteSpace(delivOpEntry.RutCliente))
                return BadRequest("El RutCliente es obligatorio.");

            // 2) Buscar si el cliente ya existe por RUT
            var clienteExistente = await _context.Clients
                .FirstOrDefaultAsync(c => c.RutCliente == delivOpEntry.RutCliente);

            // 3) Si NO existe → Crear nuevo cliente
            if (clienteExistente == null)
            {
                var nuevoCliente = new Client
                {
                    NombreCliente = delivOpEntry.NombreCliente,
                    RutCliente = delivOpEntry.RutCliente
                };

                _context.Clients.Add(nuevoCliente);
                await _context.SaveChangesAsync(); // Aquí se genera IdCliente

                delivOpEntry.IdCliente = nuevoCliente.IdCliente;
            }
            else
            {
                // 4) Si existe → Usar su IdCliente
                delivOpEntry.IdCliente = clienteExistente.IdCliente;
            }

            // 5) Ignorar cualquier IdPedido enviado por Swagger
            delivOpEntry.IdPedido = 0;

            // 6) Guardar el pedido
            _context.DelivOpEntries.Add(delivOpEntry);

            await _context.SaveChangesAsync();

            var resourceUrl = Url.Action(nameof(GetDelivOpEntry), new { id = delivOpEntry.IdPedido });

            return Created(resourceUrl, delivOpEntry);
        }

        // Indicates that this action handles HTTP PUT requests at the URL pattern "api/DelivOpEntries/{id}"
        // PUT: api/DelivOpEntries/5 for example (Updates) Simple
        /*
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDelivOpEntry(int id, [FromBody] DelivOpEntry delivOpEntry)
        { 
            if(id != delivOpEntry.IdPedido)
            {
                // Returns a 400 Bad Request response if the id in the URL does not match the IdPedido in the request body
                return BadRequest();
            }

            _context.Entry(delivOpEntry).State = EntityState.Modified;

            try
            { 
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if(!DelivOpEntryExists(id))
                { 
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        private bool DelivOpEntryExists(int id)
        {
            return _context.DelivOpEntries.Any(e => e.IdPedido == id);
        }
        */

        // PUT: api/DelivOpEntries/5 Evitando que haya conflictos al existir un RutCliente asignado a un IdCliente,
        // Ademas crea un cliente nuevo en Clients cuando no existe un RUT asociado a IdCliente
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDelivOpEntry( int id,[FromBody] DelivOpEntry entry)
        {
            if (entry == null)
                return BadRequest("El body está vacío o es inválido.");

            // 1) Cargar el pedido original
            var pedidoOriginal = await _context.DelivOpEntries
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedidoOriginal == null)
                return NotFound("El pedido no existe.");

            // 2) Obtener el cliente actual asociado al pedido
            var clienteActual = await _context.Clients
                .FirstOrDefaultAsync(c => c.IdCliente == pedidoOriginal.IdCliente);

            if (clienteActual == null)
                return Conflict("El pedido tiene un IdCliente inválido en la BD.");

            // 3) Verificar si el nuevo RUT ya existe en la tabla Clients
            var clienteConNuevoRut = await _context.Clients
                .FirstOrDefaultAsync(c => c.RutCliente == entry.RutCliente);

            if (clienteConNuevoRut != null)
            {
                // 3A - Si pertenece al mismo cliente entonces solo actualiza
                if (clienteConNuevoRut.IdCliente == clienteActual.IdCliente)
                {
                    pedidoOriginal.NombreCliente = entry.NombreCliente;
                    pedidoOriginal.RutCliente = entry.RutCliente;
                }
                else
                {
                    // 3B - El RUT pertenece a otro cliente entonces Reasigna IdCliente
                    pedidoOriginal.IdCliente = clienteConNuevoRut.IdCliente;
                    pedidoOriginal.NombreCliente = entry.NombreCliente;
                    pedidoOriginal.RutCliente = entry.RutCliente;
                }
            }
            else
            {
                // 4) El RUT NO existe entonces crea un nuevo cliente
                var nuevoCliente = new Client
                {
                    NombreCliente = entry.NombreCliente,
                    RutCliente = entry.RutCliente
                };

                _context.Clients.Add(nuevoCliente);
                await _context.SaveChangesAsync(); // Necesario para obtener el IdCliente

                // Asignar ese nuevo cliente al pedido
                pedidoOriginal.IdCliente = nuevoCliente.IdCliente;
                pedidoOriginal.NombreCliente = entry.NombreCliente;
                pedidoOriginal.RutCliente = entry.RutCliente;
            }

            // 5) Guardar el pedido
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Delete: api/DelivOpEntries/10 for example
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDelivOpEntry(int id)
        {
            var delivOpEntry = await _context.DelivOpEntries.FindAsync(id);
            if (delivOpEntry == null)
            {
                return NotFound();
            }
            _context.DelivOpEntries.Remove(delivOpEntry);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}

