using BlazorMaster.Server.Models;
using BlazorMaster.Shared;
using Microsoft.AspNetCore.Mvc;

namespace BlazorMaster.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentaController : ControllerBase
    {
        private readonly MaestroDetalleVentaContext db;

        public VentaController(MaestroDetalleVentaContext _db)
        {
            db = _db;
        }

        [HttpPost]
        public async Task<IActionResult> Post(VentaDTO ventaDTO)
        {

            try
            {
                var mdVenta = new Venta();
                var mdDetalleVenta = new List<DetalleVenta>();

                mdVenta.Cliente = ventaDTO.Cliente;
                mdVenta.Total = ventaDTO.Total;

                foreach (var item in ventaDTO.DetalleVenta)
                {
                    mdDetalleVenta.Add(new DetalleVenta
                    {
                        IdProducto = item.Producto.IdProducto,
                        Cantidad = item.Cantidad,
                        SubTotal = item.SubTotal,
                    });

                }

                mdVenta.DetalleVenta = mdDetalleVenta;


                db.Venta.Add(mdVenta);
                await db.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }

        }
    }
}









