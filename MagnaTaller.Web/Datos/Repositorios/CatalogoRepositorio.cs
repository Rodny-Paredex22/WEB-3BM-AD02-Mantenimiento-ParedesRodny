using Microsoft.Data.SqlClient;
using MagnaTaller.Web.Datos.Modelos;

namespace MagnaTaller.Web.Datos.Repositorios
{
    // REPOSITORIO ADO.NET PARA CONSULTAR CATÁLOGOS Y VERIFICAR LLAVES FORÁNEAS
    public class CatalogoRepositorio
    {
        private readonly string _cadenaConexion;

        public CatalogoRepositorio(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        // OBTENER TODOS LOS VEHÍCULOS DESDE SQL SERVER
        public List<Vehiculo> ObtenerVehiculos()
        {
            var lista = new List<Vehiculo>();

            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                string sql = "SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM Vehiculos ORDER BY Placa";
                using (var comando = new SqlCommand(sql, conexion))
                {
                    conexion.Open();
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            lista.Add(new Vehiculo
                            {
                                Id = lector.GetInt32(0),
                                Placa = lector.GetString(1),
                                Marca = lector.GetString(2),
                                Modelo = lector.GetString(3),
                                Anio = lector.GetInt32(4),
                                Kilometraje = lector.GetInt32(5)
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // OBTENER TODOS LOS TIPOS DE MANTENIMIENTO DESDE SQL SERVER
        public List<TipoMantenimiento> ObtenerTiposMantenimiento()
        {
            var lista = new List<TipoMantenimiento>();

            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                string sql = "SELECT Id, Nombre, Descripcion FROM TiposMantenimiento ORDER BY Nombre";
                using (var comando = new SqlCommand(sql, conexion))
                {
                    conexion.Open();
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            lista.Add(new TipoMantenimiento
                            {
                                Id = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // MÉTODO BOOLEANO PARA VERIFICAR EXISTENCIA DE FK VEHÍCULO
        public bool ExisteVehiculo(int idVehiculo)
        {
            return ExisteRegistroPorId("Vehiculos", idVehiculo);
        }

        // MÉTODO BOOLEANO PARA VERIFICAR EXISTENCIA DE FK TIPO DE MANTENIMIENTO
        public bool ExisteTipoMantenimiento(int idTipoMantenimiento)
        {
            return ExisteRegistroPorId("TiposMantenimiento", idTipoMantenimiento);
        }

        // HELPER PRIVADO CON CONSULTA PARAMETRIZADA PARA VERIFICAR EXISTENCIA POR ID
        private bool ExisteRegistroPorId(string tabla, int id)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                string sql = $"SELECT COUNT(1) FROM {tabla} WHERE Id = @Id";
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    conexion.Open();
                    int cantidad = Convert.ToInt32(comando.ExecuteScalar());
                    return cantidad > 0;
                }
            }
        }
    }
}
