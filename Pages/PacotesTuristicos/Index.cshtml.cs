using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos;

public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context) => _context = context;

    public List<PacoteTuristico> Pacotes { get; set; } = new();

    public async Task OnGetAsync()
    {
        Pacotes = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .Include(p => p.PacoteDestinos)
                .ThenInclude(pd => pd.CidadeDestino)
                    .ThenInclude(c => c.PaisDestino)
            .OrderByDescending(p => p.DataInicio)
            .ToListAsync();
    }
}
