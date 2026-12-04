using Microsoft.Data.SqlClient;
using MagnaTaller.Web.Datos.Modelos;

namespace MagnaTaller.Web.Datos.Repositorios
{
    // REPOSITORIO ADO.NET PURO PARA EL CRUD DE MANTENIMIENTOS
    public class MantenimientoRepositorio
    {
        private readonly string _cadenaConexion;

        public MantenimientoRepositorio(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        // LISTAR MANTENIMIENTOS CON PLACA Y NOMBRE DE SERVICIO (INNER JOIN)
        public List<Mantenimiento> Listar()
        {
            var lista = new List<Mantenimiento>();

            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                string sql = @"
                    SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                           m.Kilometraje, m.Estado, m.Observaciones,
                           v.Placa, (v.Marca + ' ' + v.Modelo), t.Nombre
                    FROM Mantenimientos m
                    INNER JOIN Vehiculos v ON m.IdVehiculo = v.Id
                    INNER JOIN TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                    ORDER BY m.Fecha DESC, m.Hora DESC";

                using (var comando = new SqlCommand(sql, conexion))
                {
                    conexion.Open();
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            lista.Add(Mapear(lector, incluirRelaciones: true));
                        }
                    }
                }
            }

            return lista;
        }

        // OBTENER UN MANTENIMIENTO POR SU ID PARA EDICIÓN
        public Mantenimiento? ObtenerPorId(int id)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                string sql = @"
                    SELECT Id, IdVehiculo, IdTipoMantenimiento, Fecha, Hora,
                           Kilometraje, Estado, Observaciones
                    FROM Mantenimientos
                    WHERE Id = @Id";

                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    conexion.Open();
                    using (var lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                            return Mapear(lector, incluirRelaciones: false);
                    }
                }
            }

            return null;
        }

        // INSERTAR NUEVO MANTENIMIENTO CON PARÁMETROS SQL
        public bool Crear(Mantenimiento m)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                string sql = @"
                    INSERT INTO Mantenimientos
                        (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                    VALUES
                        (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones)";

                using (var comando = new SqlCommand(sql, conexion))
                {
                    AsignarParametros(comando, m);
                    conexion.Open();
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // ACTUALIZAR MANTENIMIENTO EXISTENTE
        public bool Actualizar(Mantenimiento m)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                string sql = @"
                    UPDATE Mantenimientos
                    SET IdVehiculo = @IdVehiculo,
                        IdTipoMantenimiento = @IdTipoMantenimiento,
                        Fecha = @Fecha,
                        Hora = @Hora,
                        Kilometraje = @Kilometraje,
                        Estado = @Estado,
                        Observaciones = @Observaciones
                    WHERE Id = @Id";

                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", m.Id);
                    AsignarParametros(comando, m);
                    conexion.Open();
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // CAMBIAR ESTADO DESDE EL LISTADO
        public bool CambiarEstado(int id, string nuevoEstado)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                string sql = "UPDATE Mantenimientos SET Estado = @Estado WHERE Id = @Id";
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    comando.Parameters.AddWithValue("@Estado", nuevoEstado);
                    conexion.Open();
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // ELIMINAR MANTENIMIENTO POR ID
        public bool Eliminar(int id)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                string sql = "DELETE FROM Mantenimientos WHERE Id = @Id";
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    conexion.Open();
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        // ASIGNAR PARÁMETROS COMUNES PARA CREAR Y ACTUALIZAR
        private static void AsignarParametros(SqlCommand comando, Mantenimiento m)
        {
            comando.Parameters.AddWithValue("@IdVehiculo", m.IdVehiculo);
            comando.Parameters.AddWithValue("@IdTipoMantenimiento", m.IdTipoMantenimiento);
            comando.Parameters.AddWithValue("@Fecha", m.Fecha.Date);
            comando.Parameters.AddWithValue("@Hora", m.Hora);
            comando.Parameters.AddWithValue("@Kilometraje", m.Kilometraje);
            comando.Parameters.AddWithValue("@Estado", m.Estado);
            comando.Parameters.AddWithValue("@Observaciones",
                string.IsNullOrWhiteSpace(m.Observaciones) ? DBNull.Value : m.Observaciones.Trim());
        }

        // MAPEAR FILA DE SQLDATAREADER AL OBJETO MANTENIMIENTO
        private static Mantenimiento Mapear(SqlDataReader lector, bool incluirRelaciones)
        {
            var m = new Mantenimiento
            {
                Id = lector.GetInt32(0),
                IdVehiculo = lector.GetInt32(1),
                IdTipoMantenimiento = lector.GetInt32(2),
                Fecha = lector.GetDateTime(3),
                Hora = lector.GetTimeSpan(4),
                Kilometraje = lector.GetInt32(5),
                Estado = lector.GetString(6),
                Observaciones = lector.IsDBNull(7) ? null : lector.GetString(7)
            };

            if (incluirRelaciones)
            {
                m.PlacaVehiculo = lector.GetString(8);
                m.MarcaModeloVehiculo = lector.GetString(9);
                m.NombreTipoMantenimiento = lector.GetString(10);
            }

            return m;
        }
    }
}
