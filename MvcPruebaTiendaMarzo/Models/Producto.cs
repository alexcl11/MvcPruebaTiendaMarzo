using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcPruebaTiendaMarzo.Models
{
    [Table("Productos")]
    public class Producto
    {
        [Key]
        [Column("ProductoId")]
        public int IdProducto { get; set; }
        [Column("Nombre")]
        public string Nombre { get; set; }
        [Column("Precio")]
        public decimal Precio { get; set; }
        [Column("Stock")]
        public int Stock { get; set; }
    }
}
