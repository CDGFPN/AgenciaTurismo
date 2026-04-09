using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context) => _context = context;

    public List<Reserva> Reservas { get; set; } = new();

    public async Task OnGetAsync()
    {
        Reservas = await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .OrderByDescending(r => r.DataReserva)
            .ToListAsync();
    }
}
