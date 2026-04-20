using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StandEd.Models;

namespace StandEd.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string FMarca { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string FAno { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string FVendido { get; set; } = "";

        public List<Veiculo> ListaFiltrada { get; set; } = new List<Veiculo>();

        public List<string> Marcas { get; set; } = new List<string>();

        public List<int> Anos { get; set; } = new List<int>();

        public void OnGet()
        {
            PrepararDadosPagina();
        }

        public IActionResult OnPostRemover(int id)
        {
            Veiculo? v = StandDados.Veiculos.FirstOrDefault(x => x.Id == id);

            if (v != null)
            {
                StandDados.Veiculos.Remove(v);
            }

            return RedirectToPage();
        }

        public IActionResult OnPostLimpar()
        {
            StandDados.Veiculos.Clear();
            return RedirectToPage();
        }

        public IActionResult OnPostReinicializar()
        {
            StandDados.Reinicializar();
            return RedirectToPage();
        }

        public void PrepararDadosPagina()
        {
            Marcas = StandDados.Veiculos
                .Select(v => v.Marca)
                .Distinct()
                .OrderBy(m => m)
                .ToList();

            Anos = StandDados.Veiculos
                .Select(v => v.Ano)
                .Distinct()
                .OrderBy(a => a)
                .ToList();

            ListaFiltrada = StandDados.Veiculos
                .Where(v =>
                    (string.IsNullOrEmpty(FMarca) || v.Marca == FMarca) &&
                    (string.IsNullOrEmpty(FAno) || v.Ano.ToString() == FAno) &&
                    (string.IsNullOrEmpty(FVendido) || v.Vendido.ToString().ToLower() == FVendido)
                )
                .ToList();
        }

        public string FormatDatePT(DateTime d)
        {
            return d.ToString("dd/MM/yyyy");
        }

        public string InspecaoEstado(DateTime data)
        {
            double diffMeses = (DateTime.Now - data).TotalDays / 30;

            if (diffMeses > 12)
            {
                return "Expirada";
            }

            if (diffMeses > 10)
            {
                return "A expirar";
            }

            return "Válida";
        }

        public string ClasseInspecao(DateTime data)
        {
            double diffMeses = (DateTime.Now - data).TotalDays / 30;

            if (diffMeses > 12)
            {
                return "vendido";
            }

            if (diffMeses > 10)
            {
                return "aviso";
            }

            return "ok";
        }
    }
}