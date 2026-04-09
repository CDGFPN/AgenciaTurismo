using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos;

public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DeleteModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public PacoteTuristico Pacote { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pacote is null)
            return NotFound();

        Pacote = pacote;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var pacote = await _context.PacotesTuristicos.FindAsync(Pacote.Id);

        if (pacote is null)
            return NotFound();

        pacote.IsDeleted = true;
        pacote.DeletedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Pacote '{pacote.Titulo}' excluído logicamente em {pacote.DeletedAt:dd/MM/yyyy HH:mm}.";
        return RedirectToPage("Index");
    }
}
