using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.CidadesDestino;

public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public EditModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public CidadeDestino Cidade { get; set; } = new();

    public SelectList PaisesSelectList { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cidade = await _context.CidadesDestino.FindAsync(id);

        if (cidade is null)
            return NotFound();

        Cidade = cidade;
        await CarregarSelectListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarSelectListsAsync();
            return Page();
        }

        _context.Attach(Cidade).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Cidade '{Cidade.Nome}' atualizada com sucesso.";
        return RedirectToPage("Index");
    }

    private async Task CarregarSelectListsAsync()
    {
        var paises = await _context.PaisesDestino.OrderBy(p => p.Nome).ToListAsync();
        PaisesSelectList = new SelectList(paises, nameof(PaisDestino.Id), nameof(PaisDestino.Nome), Cidade.PaisDestinoId);
    }
}
