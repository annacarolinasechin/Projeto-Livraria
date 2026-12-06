using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projeto_Livraria.Models
{
    public class Usuario
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("nome"), Required, StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Column("email"), Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // Campo opcional do banco. A aplicação nunca preenche (sem texto plano).
        [Column("senha")]
        public string? Senha { get; set; }

        [Column("senhahash"), Required]
        public string SenhaHash { get; set; } = string.Empty;
    }
}
