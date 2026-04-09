using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Clientes;

public class DetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DetailsModel(AgenciaTurismoContext context) => _context = context;

    public Cliente Cliente { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cliente = await _context.Clientes
            .Include(c => c.Reservas)
                .ThenInclude(r => r.PacoteTuristico)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cliente is null)
            return NotFound();

        Cliente = cliente;
        return Page();
    }
}
