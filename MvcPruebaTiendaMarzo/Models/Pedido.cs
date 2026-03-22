using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcPruebaTiendaMarzo.Models
{
    [Table("Pedidos")]
    public class Pedido
    {
        [Key]
        [Column("PedidoId")]
        public int IdPedido { get; set; }
        [Column("UsuarioId")]
        public int IdUsuario { get; set; }
        [Column("FechaPedido")]
        public DateTime FechaPedido { get; set; }
        [Column("Total")]
        public decimal Total { get; set; }
        [Column("Estado")]
        public string Estado { get; set; }

    }
}
