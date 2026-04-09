using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context) => _context = context;

    public int TotalClientes { get; set; }
    public int TotalPacotes { get; set; }
    public int TotalReservas { get; set; }
    public int TotalDestinos { get; set; }
    public List<PacoteTuristico> ProximosPacotes { get; set; } = new();

    public async Task OnGetAsync()
    {
        if (User.Identity?.IsAuthenticated != true)
            return;

        TotalClientes = await _context.Clientes.CountAsync();
        TotalPacotes = await _context.PacotesTuristicos.CountAsync();
        TotalReservas = await _context.Reservas
            .CountAsync(r => _context.Clientes.Any(c => c.Id == r.ClienteId));
        TotalDestinos = await _context.CidadesDestino.CountAsync();

        ProximosPacotes = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .Where(p => p.DataInicio > DateTime.Now)
            .OrderBy(p => p.DataInicio)
            .Take(5)
            .ToListAsync();
    }
}
