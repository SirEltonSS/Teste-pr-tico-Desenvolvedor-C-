using System.ComponentModel.DataAnnotations;

namespace GerenciadorEnderecos.Models;

public class Endereco
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O CEP é obrigatório.")]
    [StringLength(9)]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "Informe um CEP válido com 8 dígitos.")]
    [Display(Name = "CEP")]
    public string Cep { get; set; } = string.Empty;

    [Required(ErrorMessage = "O logradouro é obrigatório.")]
    [StringLength(150)]
    public string Logradouro { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Complemento { get; set; }

    [Required(ErrorMessage = "O bairro é obrigatório.")]
    [StringLength(100)]
    public string Bairro { get; set; } = string.Empty;

    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "A UF é obrigatória.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "A UF deve conter 2 caracteres.")]
    [RegularExpression(@"^[A-Za-z]{2}$", ErrorMessage = "A UF deve conter apenas letras.")]
    [Display(Name = "UF")]
    public string Uf { get; set; } = string.Empty;

    [Required(ErrorMessage = "O número é obrigatório.")]
    [StringLength(20)]
    [Display(Name = "Número")]
    public string Numero { get; set; } = string.Empty;

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
