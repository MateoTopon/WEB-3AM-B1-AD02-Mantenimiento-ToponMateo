namespace AutoTechMantenimientos3Capas.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public int Anio { get; set; }
        public int Kilometraje { get; set; }
    }
}