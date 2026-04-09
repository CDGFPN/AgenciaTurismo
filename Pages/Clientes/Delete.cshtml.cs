using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Clientes;

public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DeleteModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public Cliente Cliente { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cliente = await _context.Clientes
            .Include(c => c.Reservas)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cliente is null)
            return NotFound();

        Cliente = cliente;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var cliente = await _context.Clientes.FindAsync(Cliente.Id);

        if (cliente is null)
            return NotFound();

        cliente.IsDeleted = true;
        cliente.DeletedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Cliente '{cliente.Nome}' excluído logicamente em {cliente.DeletedAt:dd/MM/yyyy HH:mm}.";
        return RedirectToPage("Index");
    }
}
