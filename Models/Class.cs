namespace StandEd.Models
{
    public class Veiculo
    {
        public int Id { get; set; }

        public string Marca { get; set; } = "";

        public string Modelo { get; set; } = "";

        public int Ano { get; set; }

        public DateTime UltimaInspecao { get; set; }

        public bool Vendido { get; set; }
    }
}