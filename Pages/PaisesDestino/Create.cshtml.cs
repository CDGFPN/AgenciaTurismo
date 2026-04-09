using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.PaisesDestino;

public class CreateModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public PaisDestino Pais { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        Pais.Sigla = Pais.Sigla.ToUpper();
        _context.PaisesDestino.Add(Pais);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"País '{Pais.Nome}' cadastrado com sucesso.";
        return RedirectToPage("Index");
    }
}
