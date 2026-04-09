using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages.Delegates;

public class CalculoModel : PageModel
{
    private static readonly Func<int, int, decimal> CalcularTotalReserva =
        (numeroParticipantes, precoPorPessoa) => (decimal)(numeroParticipantes * precoPorPessoa);

    [BindProperty]
    [Required(ErrorMessage = "Informe o número de participantes.")]
    [Range(1, 500, ErrorMessage = "Deve ser entre 1 e 500.")]
    [Display(Name = "Número de Participantes")]
    public int NumeroParticipantes { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Informe o preço por pessoa.")]
    [Range(1, int.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    [Display(Name = "Preço por Pessoa")]
    public int PrecoPorPessoa { get; set; }

    public decimal Total { get; set; }
    public bool ResultadoCalculado { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        Total = CalcularTotalReserva(NumeroParticipantes, PrecoPorPessoa);
        ResultadoCalculado = true;

        return Page();
    }
}
