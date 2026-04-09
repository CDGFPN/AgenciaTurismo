using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PaisesDestino;

public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context) => _context = context;

    public List<PaisDestino> Paises { get; set; } = new();

    public async Task OnGetAsync()
    {
        Paises = await _context.PaisesDestino
            .Include(p => p.Cidades)
            .OrderBy(p => p.Nome)
            .ToListAsync();
    }
}
