using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projeto_Livraria.Models
{
    public class Livro
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("isbn"), Required(ErrorMessage = "Informe o ISBN."), StringLength(20)]
        public string Isbn { get; set; } = string.Empty;

        [Column("nome"), Required(ErrorMessage = "Informe o título."), StringLength(200)]
        [Display(Name = "Título")]
        public string Nome { get; set; } = string.Empty;

        [Column("descricao")]
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }

        [Column("valor", TypeName = "decimal(10,2)")]
        [Required(ErrorMessage = "Informe o valor.")]
        [Range(0.01, 99999999.99, ErrorMessage = "O valor deve ser maior que zero.")]
        [Display(Name = "Valor (R$)")]
        public decimal Valor { get; set; }
    }
}
