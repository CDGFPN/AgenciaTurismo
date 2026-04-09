using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages.Delegates;

public class LogsModel : PageModel
{
    private readonly LogService _logService;

    public LogsModel(LogService logService) => _logService = logService;

    [BindProperty]
    [Required(ErrorMessage = "Informe uma mensagem.")]
    [Display(Name = "Mensagem")]
    public string Mensagem { get; set; } = string.Empty;

    public IReadOnlyList<string> Logs { get; set; } = Array.Empty<string>();

    public void OnGet() =>
        Logs = _logService.ObterLogsMemoria();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Logs = _logService.ObterLogsMemoria();
            return Page();
        }

        _logService.Registrar(Mensagem);
        Logs = _logService.ObterLogsMemoria();
        Mensagem = string.Empty;
        ModelState.Clear();

        return Page();
    }

    public IActionResult OnPostLimpar()
    {
        _logService.LimparLogsMemoria();
        Logs = _logService.ObterLogsMemoria();
        return Page();
    }
}
