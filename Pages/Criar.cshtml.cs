using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StandEd.Models;

namespace StandEd.Pages
{
    public class CriarModel : PageModel
    {
        [BindProperty]
        public Veiculo VeiculoForm { get; set; } = new Veiculo();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            int novoId = 1;

            if (StandDados.Veiculos.Count > 0)
            {
                novoId = StandDados.Veiculos.Max(x => x.Id) + 1;
            }

            Veiculo novoVeiculo = new Veiculo();
            novoVeiculo.Id = novoId;
            novoVeiculo.Marca = VeiculoForm.Marca;
            novoVeiculo.Modelo = VeiculoForm.Modelo;
            novoVeiculo.Ano = VeiculoForm.Ano;
            novoVeiculo.UltimaInspecao = VeiculoForm.UltimaInspecao;
            novoVeiculo.Vendido = VeiculoForm.Vendido;

            StandDados.Veiculos.Add(novoVeiculo);

            return RedirectToPage("/Index");
        }
    }
}