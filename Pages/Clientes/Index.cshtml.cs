using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Clientes;

public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context) => _context = context;

    public List<Cliente> Clientes { get; set; } = new();

    public async Task OnGetAsync()
    {
        Clientes = await _context.Clientes
            .Include(c => c.Reservas)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }
}
