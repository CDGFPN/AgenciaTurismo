using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

public class DetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DetailsModel(AgenciaTurismoContext context) => _context = context;

    public Reserva Reserva { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var reserva = await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reserva is null)
            return NotFound();

        Reserva = reserva;
        return Page();
    }
}
