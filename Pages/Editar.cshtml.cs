using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StandEd.Models;

namespace StandEd.Pages
{
    public class EditarModel : PageModel
    {
        [BindProperty]
        public Veiculo VeiculoForm { get; set; } = new Veiculo();

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public IActionResult OnGet()
        {
            Veiculo? v = StandDados.Veiculos.FirstOrDefault(x => x.Id == Id);

            if (v == null)
            {
                return RedirectToPage("/Index");
            }

            VeiculoForm = new Veiculo();
            VeiculoForm.Id = v.Id;
            VeiculoForm.Marca = v.Marca;
            VeiculoForm.Modelo = v.Modelo;
            VeiculoForm.Ano = v.Ano;
            VeiculoForm.UltimaInspecao = v.UltimaInspecao;
            VeiculoForm.Vendido = v.Vendido;

            return Page();
        }

        public IActionResult OnPost()
        {
            Veiculo? v = StandDados.Veiculos.FirstOrDefault(x => x.Id == VeiculoForm.Id);

            if (v != null)
            {
                v.Marca = VeiculoForm.Marca;
                v.Modelo = VeiculoForm.Modelo;
                v.Ano = VeiculoForm.Ano;
                v.UltimaInspecao = VeiculoForm.UltimaInspecao;
                v.Vendido = VeiculoForm.Vendido;
            }

            return RedirectToPage("/Index");
        }
    }
}