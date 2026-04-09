using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class CidadeDestino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da cidade é obrigatório.")]
    [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    [Display(Name = "Cidade")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O país é obrigatório.")]
    [Display(Name = "País")]
    public int PaisDestinoId { get; set; }

    public PaisDestino? PaisDestino { get; set; }

    public List<PacoteDestino> PacoteDestinos { get; set; } = new();
}
