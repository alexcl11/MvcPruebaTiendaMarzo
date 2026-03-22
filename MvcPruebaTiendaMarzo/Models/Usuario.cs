using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcPruebaTiendaMarzo.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        [Column("UsuarioId")]
        public int IdUsuario { get; set; }
        [Column("Nombre")]
        public string Nombre { get; set; }
        [Column("Apellidos")]
        public string Apellidos { get; set; }
        [Column("Email")]
        public string Email { get; set; }
        [Column("Password")]
        public string Password { get; set; }
        [Column("Rol")]
        public string Rol { get; set; }
    }
}
