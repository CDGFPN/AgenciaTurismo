using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.CidadesDestino;

public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context) => _context = context;

    public List<CidadeDestino> Cidades { get; set; } = new();

    public async Task OnGetAsync()
    {
        Cidades = await _context.CidadesDestino
            .Include(c => c.PaisDestino)
            .Include(c => c.PacoteDestinos)
            .OrderBy(c => c.PaisDestino!.Nome)
            .ThenBy(c => c.Nome)
            .ToListAsync();
    }
}
