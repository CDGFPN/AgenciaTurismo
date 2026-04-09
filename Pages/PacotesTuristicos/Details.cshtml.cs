using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos;

public class DetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DetailsModel(AgenciaTurismoContext context) => _context = context;

    public PacoteTuristico Pacote { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.PacoteDestinos)
                .ThenInclude(pd => pd.CidadeDestino)
                    .ThenInclude(c => c.PaisDestino)
            .Include(p => p.Reservas)
                .ThenInclude(r => r.Cliente)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pacote is null)
            return NotFound();

        Pacote = pacote;
        return Page();
    }
}
