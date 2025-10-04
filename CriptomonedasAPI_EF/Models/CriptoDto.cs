namespace CriptomonedasAPI_EF.Models
{
    public class CriptoDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Simbolo { get; set; }

        public double ValorActual { get; set; }

        public DateTime UltimaActualizacion { get; set; }

        public int Categoria { get; set; }

        public string Estado { get; set; }
    }
}
