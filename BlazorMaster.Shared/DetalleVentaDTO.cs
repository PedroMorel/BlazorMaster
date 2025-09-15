namespace BlazorMaster.Shared
{
    public class DetalleVentaDTO
    {

        public int? Cantidad { get; set; }

        public decimal? SubTotal { get; set; }

        public virtual ProductoDTO Producto { get; set; }


    }
}
