using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcPruebaTiendaMarzo.Models
{
    [Table("DetallePedido")]
    public class DetallePedido
    {
        [Key]
        [Column("DetalleId")]
        public int IdDetallePedido { get; set; }
        [Column("PedidoId")]
        public int IdPedido { get; set; }
        [Column("ProductoId")]
        public int IdProducto { get; set; }
        [Column("Cantidad")]
        public int Cantidad { get; set; }
        [Column("PrecioUnitario")]
        public decimal PrecioUnitario { get; set; }
    }
}
