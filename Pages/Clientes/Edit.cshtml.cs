using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Clientes;

public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public EditModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente is null)
            return NotFound();

        Cliente = cliente;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        _context.Attach(Cliente).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Clientes.AnyAsync(c => c.Id == Cliente.Id))
                return NotFound();
            throw;
        }

        TempData["Sucesso"] = $"Cliente '{Cliente.Nome}' atualizado com sucesso.";
        return RedirectToPage("Index");
    }
}
