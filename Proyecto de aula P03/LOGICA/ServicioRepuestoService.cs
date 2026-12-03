using DATOS;
using ENTIDADES;
using System;
using System.Collections.Generic;

namespace LOGICA
{
    public class ServicioRepuestoService
    {
        private readonly ServicioRepuestoRepository repositorio;

        public ServicioRepuestoService(ServicioRepuestoRepository repositorio)
        {
            this.repositorio = repositorio ?? throw new ArgumentNullException("repositorio");
        }

        public void Asociar(int servicioId, int repuestoId, decimal cantidadSugerida)
        {
            if (servicioId <= 0) throw new ArgumentOutOfRangeException("servicioId", "Selecciona un servicio válido.");
            if (repuestoId <= 0) throw new ArgumentOutOfRangeException("repuestoId", "Selecciona un repuesto válido.");
            if (cantidadSugerida <= 0 || cantidadSugerida > 99999999.99m || Math.Round(cantidadSugerida, 2) != cantidadSugerida)
                throw new ArgumentOutOfRangeException("cantidadSugerida", "La cantidad sugerida debe ser mayor que cero y tener máximo dos decimales.");
            repositorio.Asociar(servicioId, repuestoId, cantidadSugerida);
        }

        public void Desasociar(int servicioId, int repuestoId)
        {
            if (servicioId <= 0 || repuestoId <= 0) throw new ArgumentException("Selecciona el servicio y el repuesto.");
            repositorio.Desasociar(servicioId, repuestoId);
        }

        public List<ServicioRepuesto> ConsultarPorServicio(int servicioId)
        {
            if (servicioId <= 0) return new List<ServicioRepuesto>();
            return repositorio.ConsultarPorServicio(servicioId);
        }
    }
}
