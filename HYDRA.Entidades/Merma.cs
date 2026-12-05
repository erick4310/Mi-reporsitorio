using System;

namespace HYDRA.Entidades
{
    public class Merma
    {
        public int IdMerma { get; set; }
        public string IdCaja { get; set; }
        public string MotivoDefecto { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int IdUsuario { get; set; }
    }
}