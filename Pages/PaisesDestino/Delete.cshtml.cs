using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PaisesDestino;

public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DeleteModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public PaisDestino Pais { get; set; } = null!;

    public bool PossuiCidades { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var pais = await _context.PaisesDestino
            .Include(p => p.Cidades)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pais is null)
            return NotFound();

        Pais = pais;
        PossuiCidades = pais.Cidades.Count > 0;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var pais = await _context.PaisesDestino
            .Include(p => p.Cidades)
            .FirstOrDefaultAsync(p => p.Id == Pais.Id);

        if (pais is null)
            return NotFound();

        if (pais.Cidades.Count > 0)
        {
            Pais = pais;
            PossuiCidades = true;
            return Page();
        }

        _context.PaisesDestino.Remove(pais);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"País '{pais.Nome}' excluído com sucesso.";
        return RedirectToPage("Index");
    }
}
