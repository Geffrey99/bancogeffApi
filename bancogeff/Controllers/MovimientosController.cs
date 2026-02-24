using bancogeff.Data;
using bancogeff.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bancogeff.DTOs;

namespace bancogeff.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

        public class MovimientosController : ControllerBase
        {
            private readonly TableDB _context;

            public MovimientosController(TableDB context)
            {
                _context = context;
            }

        // GET: api/movimientos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movimiento>>> GetMovimientos(
                DateTime? fechaInicio,
                DateTime? fechaFin,
                string? categoria,
                int page = 1,
                int pageSize = 10)
           {
            var query = _context.Movimientos.AsQueryable();

            if (fechaInicio.HasValue)
                query = query.Where(m => m.FechaOperacion >= fechaInicio.Value);

            if (fechaFin.HasValue)
                query = query.Where(m => m.FechaOperacion <= fechaFin.Value);

            if (!string.IsNullOrEmpty(categoria))
                query = query.Where(m => m.Categoria == categoria);

            var totalItems = await query.CountAsync();

            var movimientos = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                Total = totalItems,
                Page = page,
                PageSize = pageSize,
                Data = movimientos
            });
        }
        ///okOk 
        ///Construye la query dinámicamente 
        ///aplica filtros solo si vienen
        ///paginacion real 
        ///y devuelve total + datos 
        ///---------------------------------------------


        [HttpGet("resumen")]
        public async Task<ActionResult> GetResumen(
          DateTime? fechaInicio,
          DateTime? fechaFin,
          string? categoria)
        {
            var query = _context.Movimientos.AsQueryable();

            if (fechaInicio.HasValue)
                query = query.Where(m => m.FechaOperacion >= fechaInicio.Value);

            if (fechaFin.HasValue)
                query = query.Where(m => m.FechaOperacion <= fechaFin.Value);

            if (!string.IsNullOrEmpty(categoria))
                query = query.Where(m => m.Categoria == categoria);

            var movimientos = await query.ToListAsync(); // Aquí traigo los datos primeroo 

            var totalMovimientos = movimientos.Count;
            var totalIngresos = movimientos.Where(m => m.Importe > 0).Sum(m => m.Importe);
            var totalGastos = movimientos.Where(m => m.Importe < 0).Sum(m => m.Importe);

            var resumen = new ResumenMovimientosDTo
            {
                TotalMovimientos = totalMovimientos,
                TotalIngresos = totalIngresos,
                TotalGastos = totalGastos
            };

            return Ok(resumen);
        }
   
        // SQLite tiene limitaciones con decimal en operaciones agregadas,
        // así que he preferido por materializar la query y realizar el cálculo en memoria
        //okok
    

        // POST api/<MovimientosController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<MovimientosController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<MovimientosController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
