namespace MagnaTaller.Web.Datos.Modelos
{
    // MODELO PRINCIPAL DE MANTENIMIENTO DE VEHÍCULO
    public class Mantenimiento
    {
        public int Id { get; set; }
        public int IdVehiculo { get; set; }
        public int IdTipoMantenimiento { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Today;
        public TimeSpan Hora { get; set; } = new TimeSpan(9, 0, 0);
        public int Kilometraje { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public string? Observaciones { get; set; }

        // PROPIEDADES DE APOYO PARA MOSTRAR PLACA Y SERVICIO EN EL LISTADO
        public string? PlacaVehiculo { get; set; }
        public string? MarcaModeloVehiculo { get; set; }
        public string? NombreTipoMantenimiento { get; set; }
    }
}
