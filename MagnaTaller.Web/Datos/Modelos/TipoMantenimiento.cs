namespace MagnaTaller.Web.Datos.Modelos
{
    // MODELO DE TIPO DE MANTENIMIENTO PARA EL COMBOBOX DINÁMICO
    public class TipoMantenimiento
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }
}
