namespace HYDRA.Entidades
{
    public class Caja
    {
        public string IdCaja { get; set; }
        public int IdProducto { get; set; }
        public int IdProveedor { get; set; }
        public int CantidadPiezas { get; set; }
        public string UbicacionPasillo { get; set; }
        public string NumeroPedimento { get; set; }
        public string Estatus { get; set; }
    }

    public class OpcionCombo
    {
        public int Id { get; set; }
        public string Texto { get; set; }
    }
    public class ResultadoSalida
    {
        public string IdCaja { get; set; }
        public string NombreProducto { get; set; }
        public string NuevoEstatus { get; set; }
        public string FolioMovimiento { get; set; }
        public int CajasRestantesBodega { get; set; }
        public int StockMinimo { get; set; }
        public bool StockBajo { get; set; }
    }
}