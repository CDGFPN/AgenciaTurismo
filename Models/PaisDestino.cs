using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class PaisDestino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do país é obrigatório.")]
    [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    [Display(Name = "País")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A sigla é obrigatória.")]
    [StringLength(3, MinimumLength = 2, ErrorMessage = "A sigla deve ter entre 2 e 3 caracteres.")]
    [Display(Name = "Sigla")]
    public string Sigla { get; set; } = string.Empty;

    public List<CidadeDestino> Cidades { get; set; } = new();
}
