using HostelHand.Datos;
using HostelHand.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelHand.Negocio
{
    public class CatalogoService
    {
        private readonly CategoriaDAO categoriaDao = new CategoriaDAO();
        private readonly ProductoDAO productoDao = new ProductoDAO();

        //categorias
        public List<CategoriaProducto> ListarCategorias() => categoriaDao.ObtenerTodas();
        public void GuardarCategoria(CategoriaProducto categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new ArgumentException("El nombre de la categoría es obligatorio.");

            categoria.Nombre = categoria.Nombre.Trim();

            if (categoriaDao.ExisteNombre(categoria.Nombre, categoria.Id))
                throw new InvalidOperationException("Ya existe una categoría con ese nombre.");

            if (categoria.Id == 0)
                categoriaDao.Crear(categoria);
            else
                categoriaDao.Actualizar(categoria);
        }

        public void EliminarCategoria(int categoriaId)
        {
            if (categoriaDao.TieneProductosAsociados(categoriaId))
                throw new InvalidOperationException("No se puede eliminar la categoría porque tiene productos asociados.");

            categoriaDao.Eliminar(categoriaId);
        }

        //productos
        public List<Producto> ListarTodosLosProductos() => productoDao.ObtenerTodos(soloDisponibles: false);

        public List<Producto> ListarCartaDisponible() => productoDao.ObtenerTodos(soloDisponibles: true);

        public List<Producto> ListarProductosPorCategoria(int categoriaId, bool soloDisponibles = true) =>
            productoDao.ObtenerPorCategoria(categoriaId, soloDisponibles);

        public void GuardarProducto(Producto producto)
        {
            if (producto.CategoriaId <= 0)
                throw new ArgumentException("Debes seleccionar una categoría válida.");

            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new ArgumentException("El nombre del producto es obligatorio.");

            if (producto.Precio <= 0)
                throw new ArgumentException("El precio del producto debe ser mayor que cero.");

            producto.Nombre = producto.Nombre.Trim();
            producto.Descripcion = producto.Descripcion?.Trim();

            if (producto.Id == 0)
            {
                producto.Disponible = true;
                productoDao.Crear(producto);
            }
            else
            {
                productoDao.Actualizar(producto);
            }
        }

        public void AlternarDisponibilidad(int productoId, bool disponible)
        {
            productoDao.CambiarDisponibilidad(productoId, disponible);
        }
    }
}
