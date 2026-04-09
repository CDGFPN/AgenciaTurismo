using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages.Delegates;

public class DescontoModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Informe o preço.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    [Display(Name = "Preço")]
    public decimal Preco { get; set; }

    [BindProperty]
    public int TipoDesconto { get; set; } = 10;

    public decimal PrecoComDesconto { get; set; }
    public bool ResultadoCalculado { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        CalculateDelegate calcular = TipoDesconto switch
        {
            5  => DescontoService.AplicarDesconto5Porcento,
            20 => DescontoService.AplicarDesconto20Porcento,
            _  => DescontoService.AplicarDesconto10Porcento
        };

        PrecoComDesconto = calcular(Preco);
        ResultadoCalculado = true;

        return Page();
    }
}
