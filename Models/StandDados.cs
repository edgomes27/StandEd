namespace StandEd.Models
{
    public static class StandDados
    {
        public static List<Veiculo> Veiculos = new List<Veiculo>
        {
            new Veiculo { Id = 1, Marca = "Toyota", Modelo = "Corolla", Ano = 2020, UltimaInspecao = new DateTime(2025, 3, 10), Vendido = false },
            new Veiculo { Id = 2, Marca = "Honda", Modelo = "Civic", Ano = 2019, UltimaInspecao = new DateTime(2023, 11, 5), Vendido = true },
            new Veiculo { Id = 3, Marca = "Ford", Modelo = "Focus", Ano = 2021, UltimaInspecao = new DateTime(2024, 6, 12), Vendido = false },
            new Veiculo { Id = 4, Marca = "BMW", Modelo = "Serie 1", Ano = 2018, UltimaInspecao = new DateTime(2023, 8, 22), Vendido = true },
            new Veiculo { Id = 5, Marca = "Mercedes", Modelo = "A180", Ano = 2020, UltimaInspecao = new DateTime(2024, 1, 15), Vendido = false },
            new Veiculo { Id = 6, Marca = "Volkswagen", Modelo = "Golf", Ano = 2017, UltimaInspecao = new DateTime(2022, 12, 30), Vendido = true },
            new Veiculo { Id = 7, Marca = "Renault", Modelo = "Clio", Ano = 2022, UltimaInspecao = new DateTime(2025, 4, 8), Vendido = false },
            new Veiculo { Id = 8, Marca = "Peugeot", Modelo = "208", Ano = 2021, UltimaInspecao = new DateTime(2024, 2, 19), Vendido = false },
            new Veiculo { Id = 9, Marca = "Hyundai", Modelo = "i20", Ano = 2019, UltimaInspecao = new DateTime(2023, 10, 3), Vendido = true },
            new Veiculo { Id = 10, Marca = "Kia", Modelo = "Rio", Ano = 2020, UltimaInspecao = new DateTime(2024, 5, 25), Vendido = false }
        };

        public static void Reinicializar()
        {
            Veiculos = new List<Veiculo>
            {
                new Veiculo { Id = 1, Marca = "Toyota", Modelo = "Corolla", Ano = 2020, UltimaInspecao = new DateTime(2025, 3, 10), Vendido = false },
                new Veiculo { Id = 2, Marca = "Honda", Modelo = "Civic", Ano = 2019, UltimaInspecao = new DateTime(2023, 11, 5), Vendido = true },
                new Veiculo { Id = 3, Marca = "Ford", Modelo = "Focus", Ano = 2021, UltimaInspecao = new DateTime(2024, 6, 12), Vendido = false },
                new Veiculo { Id = 4, Marca = "BMW", Modelo = "Serie 1", Ano = 2018, UltimaInspecao = new DateTime(2023, 8, 22), Vendido = true },
                new Veiculo { Id = 5, Marca = "Mercedes", Modelo = "A180", Ano = 2020, UltimaInspecao = new DateTime(2024, 1, 15), Vendido = false },
                new Veiculo { Id = 6, Marca = "Volkswagen", Modelo = "Golf", Ano = 2017, UltimaInspecao = new DateTime(2022, 12, 30), Vendido = true },
                new Veiculo { Id = 7, Marca = "Renault", Modelo = "Clio", Ano = 2022, UltimaInspecao = new DateTime(2025, 4, 8), Vendido = false },
                new Veiculo { Id = 8, Marca = "Peugeot", Modelo = "208", Ano = 2021, UltimaInspecao = new DateTime(2024, 2, 19), Vendido = false },
                new Veiculo { Id = 9, Marca = "Hyundai", Modelo = "i20", Ano = 2019, UltimaInspecao = new DateTime(2023, 10, 3), Vendido = true },
                new Veiculo { Id = 10, Marca = "Kia", Modelo = "Rio", Ano = 2020, UltimaInspecao = new DateTime(2024, 5, 25), Vendido = false }
            };
        }
    }
}