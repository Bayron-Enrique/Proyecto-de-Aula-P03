using ENTIDADES;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;

namespace DATOS
{
    public sealed class LiquidacionEmpleadoRepository : ManejadorConexion
    {
        public int Guardar(string actor, LiquidacionEmpleado liquidacion)
        {
            string calculo = JsonConvert.SerializeObject(liquidacion);
            try
            {
                using (OracleConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    using (OracleTransaction transaccion = conexion.BeginTransaction())
                    using (OracleCommand comando = CrearComando(conexion, "GUARDAR", actor, liquidacion.Cedula))
                    {
                        comando.Transaction = transaccion;
                        comando.Parameters.Add("p_contrato", OracleDbType.Varchar2, 60).Value = liquidacion.Contrato;
                        comando.Parameters.Add("p_ingreso", OracleDbType.Date).Value = liquidacion.Ingreso.Date;
                        comando.Parameters.Add("p_retiro", OracleDbType.Date).Value = liquidacion.Retiro.Date;
                        comando.Parameters.Add("p_bruto", OracleDbType.Decimal).Value = liquidacion.TotalBruto;
                        comando.Parameters.Add("p_neto", OracleDbType.Decimal).Value = liquidacion.TotalNeto;
                        comando.Parameters.Add("p_version", OracleDbType.Varchar2, 30).Value = liquidacion.VersionReglas;
                        comando.Parameters.Add("p_calculo", OracleDbType.Clob).Value = calculo;
                        OracleParameter id = comando.Parameters.Add("p_id", OracleDbType.Decimal);
                        id.Direction = ParameterDirection.Output;
                        comando.ExecuteNonQuery();
                        int resultado = ((OracleDecimal)id.Value).ToInt32();
                        transaccion.Commit();
                        return resultado;
                    }
                }
            }
            catch (OracleException ex) when (ex.Number == 20162)
            {
                throw new InvalidOperationException("Este empleado ya tiene una liquidación definitiva para ese contrato.", ex);
            }
        }

        public List<LiquidacionEmpleado> Consultar(string actor, string cedula)
        {
            var historial = new List<LiquidacionEmpleado>();
            using (OracleConnection conexion = ObtenerConexion())
            using (OracleCommand comando = CrearComando(conexion, "CONSULTAR", actor, cedula))
            {
                comando.Parameters.Add("p_resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                conexion.Open();
                using (OracleDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        historial.Add(new LiquidacionEmpleado
                        {
                            Id = lector.GetInt32(0),
                            Cedula = cedula.Trim(),
                            Contrato = lector.GetString(1),
                            Ingreso = lector.GetDateTime(2),
                            Retiro = lector.GetDateTime(3),
                            TotalBruto = lector.GetDecimal(4),
                            TotalNeto = lector.GetDecimal(5),
                            Responsable = lector.GetString(6).Trim(),
                            FechaRegistro = lector.GetDateTime(7),
                            VersionReglas = lector.GetString(8)
                        });
                    }
                }
            }
            return historial;
        }

        public LiquidacionEmpleado BuscarId(string actor, string cedula, int id)
        {
            using (OracleConnection conexion = ObtenerConexion())
            using (OracleCommand comando = CrearComando(conexion, "BUSCAR_ID", actor, cedula))
            {
                comando.Parameters.Add("p_id", OracleDbType.Int32).Value = id;
                comando.Parameters.Add("p_resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                conexion.Open();
                using (OracleDataReader lector = comando.ExecuteReader())
                {
                    if (!lector.Read()) return null;
                    LiquidacionEmpleado resultado;
                    using (OracleClob calculo = lector.GetOracleClob(0))
                        resultado = JsonConvert.DeserializeObject<LiquidacionEmpleado>(calculo.Value);
                    if (resultado == null) throw new InvalidOperationException("El detalle de la liquidación no está disponible.");
                    resultado.Id = id;
                    resultado.FechaRegistro = lector.GetDateTime(1);
                    resultado.Responsable = lector.GetString(2).Trim();
                    resultado.VersionReglas = lector.GetString(3);
                    return resultado;
                }
            }
        }

        private static OracleCommand CrearComando(OracleConnection conexion, string procedimiento, string actor, string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula) || cedula.Trim().Length > 10)
                throw new ArgumentException("Selecciona un empleado válido.", nameof(cedula));
            if (string.IsNullOrWhiteSpace(actor) || actor.Trim().Length > 10)
                throw new ArgumentException("La sesión no corresponde a un empleado válido.", nameof(actor));
            var comando = new OracleCommand("TALLER.PKG_LIQUIDACION_EMPLEADO." + procedimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure,
                BindByName = true
            };
            comando.Parameters.Add("p_actor", OracleDbType.Varchar2, 10).Value = actor.Trim();
            comando.Parameters.Add("p_empleado", OracleDbType.Varchar2, 10).Value = cedula.Trim();
            return comando;
        }
    }
}
