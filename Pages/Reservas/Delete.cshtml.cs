using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    private readonly LogService _logService;

    public DeleteModel(AgenciaTurismoContext context, LogService logService)
    {
        _context = context;
        _logService = logService;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync()
    {
        var reserva = await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .FirstOrDefaultAsync(r => r.Id == Reserva.Id);

        if (reserva is null)
            return NotFound();

        _logService.Registrar($"Reserva cancelada — Cliente: {reserva.Cliente?.Nome}, Pacote: {reserva.PacoteTuristico?.Titulo}");

        _context.Reservas.Remove(reserva);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Reserva #{reserva.Id} cancelada com sucesso.";
        return RedirectToPage("Index");
    }
}
