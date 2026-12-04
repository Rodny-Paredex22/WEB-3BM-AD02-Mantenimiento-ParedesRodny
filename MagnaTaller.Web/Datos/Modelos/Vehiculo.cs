namespace MagnaTaller.Web.Datos.Modelos
{
    // MODELO DE VEHÍCULO PARA EL CATÁLOGO Y COMBOBOX DINÁMICO
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Anio { get; set; }
        public int Kilometraje { get; set; }

        // TEXTO AMIGABLE PARA MOSTRAR EN EL DESPLEGABLE
        public string DescripcionCombo => $"{Placa} - {Marca} {Modelo}";
    }
}
