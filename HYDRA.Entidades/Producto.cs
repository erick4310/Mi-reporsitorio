namespace HYDRA.Entidades
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public string Categoria { get; set; }
        public decimal PrecioCosto { get; set; }
        public int StockMinimo { get; set; }
        public string Descripcion { get; set; }
        public string EstatusProducto { get; set; }
    }
}