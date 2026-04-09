using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Clientes;

public class CreateModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        _context.Clientes.Add(Cliente);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Cliente '{Cliente.Nome}' cadastrado com sucesso.";
        return RedirectToPage("Index");
    }
}
