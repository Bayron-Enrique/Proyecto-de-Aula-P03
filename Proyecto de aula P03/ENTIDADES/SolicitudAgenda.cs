using System;

namespace ENTIDADES
{
    public sealed class SolicitudAgenda
    {
        public string Id { get; set; }
        public string Cedula { get; set; }
        public string Cliente { get; set; }
        public string Placa { get; set; }
        public int ServicioId { get; set; }
        public string Servicio { get; set; }
        public int Duracion { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
        public DateTime? Alternativa { get; set; }
        public string Tecnico { get; set; }
        public int Version { get; set; }
        public string Aviso { get; set; }
        public long? Chat { get; set; }
    }
}
