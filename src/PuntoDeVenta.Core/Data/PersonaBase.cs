using System.Data;

namespace PuntoDeVenta.Data
{
    public abstract class PersonaBase
    {
        public abstract int Codigo { get; set; }
        public abstract string Rfc { get; set; }
        public abstract string Nombre { get; set; }
        public abstract string Direccion { get; set; }
        public abstract string Telefono { get; set; }
        public abstract string Email { get; set; }
        public abstract bool Guardar();
        public abstract bool Eliminar(int codigo);
        public abstract bool Modificar();
        public abstract DataTable Reporte();
        public abstract DataTable Consulta(int codigo);
    }
}
