using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AgenciaTurismo.Pages;

public class ViewNotesModel : PageModel
{
    private readonly IWebHostEnvironment _env;

    public ViewNotesModel(IWebHostEnvironment env) => _env = env;

    private string FilesPath => Path.Combine(_env.WebRootPath, "files");

    [BindProperty]
    [Required(ErrorMessage = "Informe o nome da nota.")]
    [RegularExpression(@"^[a-zA-Z0-9\-_]+$", ErrorMessage = "Use apenas letras, números, hífens e underscores.")]
    [Display(Name = "Nome da Nota")]
    public string NomeNota { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "O conteúdo não pode ser vazio.")]
    [Display(Name = "Conteúdo")]
    public string ConteudoNota { get; set; } = string.Empty;

    public List<string> Arquivos { get; set; } = new();
    public string ArquivoSelecionado { get; set; } = string.Empty;
    public string ConteudoArquivoSelecionado { get; set; } = string.Empty;
    public string? MensagemSucesso { get; set; }
    public string? MensagemErro { get; set; }

    public void OnGet(string? arquivo = null)
    {
        CarregarArquivos();

        if (!string.IsNullOrEmpty(arquivo) && arquivo.EndsWith(".txt"))
        {
            ArquivoSelecionado = arquivo;
            var caminhoCompleto = Path.Combine(FilesPath, arquivo);

            if (System.IO.File.Exists(caminhoCompleto))
                ConteudoArquivoSelecionado = System.IO.File.ReadAllText(caminhoCompleto);
        }
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            CarregarArquivos();
            return Page();
        }

        try
        {
            Directory.CreateDirectory(FilesPath);

            var nomeArquivo = $"{NomeNota}.txt";
            var caminho = Path.Combine(FilesPath, nomeArquivo);

            System.IO.File.WriteAllText(caminho, ConteudoNota);

            MensagemSucesso = $"Nota '{nomeArquivo}' salva com sucesso.";
            NomeNota = string.Empty;
            ConteudoNota = string.Empty;
            ModelState.Clear();
        }
        catch (Exception ex)
        {
            MensagemErro = $"Erro ao salvar: {ex.Message}";
        }

        CarregarArquivos();
        return Page();
    }

    private void CarregarArquivos()
    {
        if (!Directory.Exists(FilesPath))
            return;

        Arquivos = Directory.GetFiles(FilesPath, "*.txt")
            .Where(f => Path.GetFileName(f) != "system.log")
            .Select(Path.GetFileName)
            .Where(f => f is not null)
            .Cast<string>()
            .OrderByDescending(f => System.IO.File.GetLastWriteTime(Path.Combine(FilesPath, f)))
            .ToList();
    }
}
