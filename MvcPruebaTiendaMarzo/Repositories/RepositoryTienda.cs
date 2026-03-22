using Microsoft.EntityFrameworkCore;
using MvcPruebaTiendaMarzo.Data;
using MvcPruebaTiendaMarzo.Models;

namespace MvcPruebaTiendaMarzo.Repositories
{
    public class RepositoryTienda
    {
        private TiendaContext context;
        public RepositoryTienda (TiendaContext context)
        {
            this.context = context;
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            return await this.context.Productos.ToListAsync();
        }
        public async Task<Producto> FindProductoAsync(int idProducto)
        {
            return await this.context.Productos.Where(p => p.IdProducto == idProducto).FirstOrDefaultAsync();
        }
        public async Task<Usuario> LoginUsuarioAsync(string email, string password)
        {
            Usuario user =
                await this.context.Usuarios.Where(u => u.Email == email && u.Password == password).FirstOrDefaultAsync();

            
            return user;
        }
        public async Task ComprarCarritoAsync(List<Producto> productos, int idUsuario)
        {
            int? maxPedido = await this.context.Pedidos.MaxAsync(p => (int?)p.IdPedido);

            // 2. Ahora sí podemos comprobar si es nulo de forma segura
            int nuevoIdPedido = 1; // Por defecto, si está vacío, el primer ID será 1

            if (maxPedido != null)
            {
                // Si ya hay pedidos, le sumamos 1 al máximo actual
                nuevoIdPedido = maxPedido.Value + 1;
            }

            Pedido pedido = new Pedido
            {
                IdPedido = nuevoIdPedido,
                IdUsuario = idUsuario,
                FechaPedido = DateTime.Now,
                Total = productos.Sum(p => p.Precio),
                Estado = "Comprado"
            };
            await this.context.Pedidos.AddAsync(pedido);
            foreach (Producto producto in productos)
            {
                int maxDetallePedido = await this.context.DetallePedidos.
                    MaxAsync(p => p.IdDetallePedido);

                DetallePedido dp = new DetallePedido
                {
                    IdDetallePedido = maxDetallePedido +1,
                    IdPedido = nuevoIdPedido +1, 
                    IdProducto = producto.IdProducto,
                    Cantidad = 1,
                    PrecioUnitario = producto.Precio
                };
            }
        }
    }
}
