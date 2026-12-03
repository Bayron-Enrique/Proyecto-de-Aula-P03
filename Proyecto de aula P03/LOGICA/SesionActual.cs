using ENTIDADES;
using DATOS;
using System;

namespace LOGICA
{
    // Solo EmpleadoService inicia sesiones después de autenticar contra Oracle.
    public static class SesionActual
    {
        public static Empleado Empleado { get; private set; }
        internal static bool EsRespaldo { get; private set; }
        private static readonly object candado = new object();
        private static string cedulaAutenticada;
        private static int versionSesion;

        public static bool EsAdministrador => !EsRespaldo && EsAdministradorActivo(Empleado);

        internal static bool CargoAdministrador(Cargo cargo) =>
            string.Equals(cargo?.NombreCargo?.Trim(), "Administrador", StringComparison.OrdinalIgnoreCase);

        internal static bool EmpleadoValido(Empleado empleado) =>
            empleado?.Activo == true && empleado.Cargo?.CargoId > 0 &&
            !string.IsNullOrWhiteSpace(empleado.Cargo.NombreCargo);

        private static bool EsAdministradorActivo(Empleado empleado) =>
            EmpleadoValido(empleado) && CargoAdministrador(empleado.Cargo);

        public static Empleado VerificarEmpleado()
        {
            string cedula;
            int version;
            lock (candado)
            {
                cedula = cedulaAutenticada;
                version = versionSesion;
                if (string.IsNullOrEmpty(cedula) || EsRespaldo)
                    throw new UnauthorizedAccessException("Inicia sesión con un empleado activo con cargo asignado.");
            }

            Empleado actual = new EmpleadoRepository().BuscarCedula(cedula);
            lock (candado)
            {
                if (version != versionSesion)
                    throw new UnauthorizedAccessException("La sesión cambió durante la operación.");
                Empleado = EmpleadoValido(actual) ? actual : null;
                if (Empleado == null)
                    throw new UnauthorizedAccessException("La sesión ya no corresponde a un empleado activo con cargo válido.");
                return actual;
            }
        }

        public static Empleado ExigirAdministrador()
        {
            Empleado actor = VerificarEmpleado();
            if (!EsAdministradorActivo(actor))
                throw new UnauthorizedAccessException("Esta operación requiere el perfil Administrador.");
            return actor;
        }

        internal static void Iniciar(Empleado empleado, bool respaldo = false)
        {
            lock (candado)
            {
                versionSesion++;
                cedulaAutenticada = empleado?.Cedula?.Trim();
                Empleado = empleado;
                EsRespaldo = respaldo;
            }
        }

        public static void Cerrar()
        {
            Iniciar(null);
        }
    }
}
