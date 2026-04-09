using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PaisesDestino;

public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public EditModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public PaisDestino Pais { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var pais = await _context.PaisesDestino.FindAsync(id);

        if (pais is null)
            return NotFound();

        Pais = pais;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        Pais.Sigla = Pais.Sigla.ToUpper();
        _context.Attach(Pais).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"País '{Pais.Nome}' atualizado com sucesso.";
        return RedirectToPage("Index");
    }
}
