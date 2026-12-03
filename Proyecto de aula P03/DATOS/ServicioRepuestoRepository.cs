using ENTIDADES;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;

namespace DATOS
{
    public class ServicioRepuestoRepository : ManejadorConexion
    {
        public void Asociar(int servicioId, int repuestoId, decimal cantidadSugerida)
        {
            using (OracleConnection conexion = ObtenerConexion())
            using (OracleCommand comando = new OracleCommand("TALLER.PKG_SERVICIO_REPUESTO.ASOCIAR", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.BindByName = true;
                comando.Parameters.Add("p_servicio_id", OracleDbType.Int32).Value = servicioId;
                comando.Parameters.Add("p_repuesto_id", OracleDbType.Int32).Value = repuestoId;
                comando.Parameters.Add("p_cantidad_sugerida", OracleDbType.Decimal).Value = cantidadSugerida;
                conexion.Open(); comando.ExecuteNonQuery();
            }
        }

        public void Desasociar(int servicioId, int repuestoId)
        {
            using (OracleConnection conexion = ObtenerConexion())
            using (OracleCommand comando = new OracleCommand("TALLER.PKG_SERVICIO_REPUESTO.DESASOCIAR", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.BindByName = true;
                comando.Parameters.Add("p_servicio_id", OracleDbType.Int32).Value = servicioId;
                comando.Parameters.Add("p_repuesto_id", OracleDbType.Int32).Value = repuestoId;
                conexion.Open(); comando.ExecuteNonQuery();
            }
        }

        public List<ServicioRepuesto> ConsultarPorServicio(int servicioId)
        {
            List<ServicioRepuesto> resultado = new List<ServicioRepuesto>();
            using (OracleConnection conexion = ObtenerConexion())
            using (OracleCommand comando = new OracleCommand("TALLER.PKG_SERVICIO_REPUESTO.CONSULTAR_POR_SERVICIO", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.BindByName = true;
                comando.Parameters.Add("p_servicio_id", OracleDbType.Int32).Value = servicioId;
                comando.Parameters.Add("p_resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                conexion.Open();
                using (OracleDataReader reader = comando.ExecuteReader())
                    while (reader.Read())
                        resultado.Add(new ServicioRepuesto
                        {
                            ServicioArticuloId = Convert.ToInt32(reader["SERVICIO_ARTICULOID"]),
                            RepuestoArticuloId = Convert.ToInt32(reader["REPUESTO_ARTICULOID"]),
                            NombreRepuesto = Convert.ToString(reader["NOMBRE_REPUESTO"]),
                            Precio = Convert.ToDecimal(reader["PRECIO"]),
                            PorcentajeIva = Convert.ToDecimal(reader["PORCENTAJEIVA"]),
                            StockActual = reader["STOCK_ACTUAL"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["STOCK_ACTUAL"]),
                            CantidadSugerida = Convert.ToDecimal(reader["CANTIDAD_SUGERIDA"]),
                            CantidadUsada = Convert.ToDecimal(reader["CANTIDAD_SUGERIDA"])
                        });
            }
            return resultado;
        }
    }
}
