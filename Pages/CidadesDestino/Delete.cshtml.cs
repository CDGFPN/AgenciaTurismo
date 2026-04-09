using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.CidadesDestino;

public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DeleteModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public CidadeDestino Cidade { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cidade = await _context.CidadesDestino
            .Include(c => c.PaisDestino)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cidade is null)
            return NotFound();

        Cidade = cidade;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var cidade = await _context.CidadesDestino.FindAsync(Cidade.Id);

        if (cidade is null)
            return NotFound();

        _context.CidadesDestino.Remove(cidade);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Cidade '{cidade.Nome}' excluída com sucesso.";
        return RedirectToPage("Index");
    }
}
