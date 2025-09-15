using BlazorMaster.Server.Models;
using BlazorMaster.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace BlazorMaster.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly MaestroDetalleVentaContext db;

        public ProductoController(MaestroDetalleVentaContext _db)
        {
            db = _db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            //var lista = await db.Productos.ToListAsync();

            var lista = new List<ProductoDTO>();

            foreach (var item in await db.Productos.ToListAsync())
            {
                lista.Add(new ProductoDTO
                {
                    IdProducto = item.IdProducto,
                    Nombre = item.Nombre,
                    Precio = item.Precio,
                });

            }

            return Ok(lista);

        }

    }
}





























