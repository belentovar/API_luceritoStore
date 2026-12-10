using API_luceritoStore.Data;
using API_luceritoStore.Models;
using API_luceritoStore.Models.Errores;

namespace API_luceritoStore.Services
{
    public class CategoriaService
    {
        private const int LargoMaximoNombre = 25;

        private readonly categoriaDatos categoriaDatos;

        public CategoriaService(categoriaDatos categoriaDatos)
        {
            this.categoriaDatos = categoriaDatos;
        }

        public List<CategoriaProducto> listarCategorias()
        {
            return categoriaDatos.listarCategorias();
        }

        public int agregarCategoria(CategoriaProducto categoria)
        {
            if (categoria == null)
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "La categoria no puede ser nula.");
            }

            if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "El nombre de la categoria es obligatorio.");
            }

            if (categoria.NombreCategoria.Length > LargoMaximoNombre)
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "El nombre no puede superar los " + LargoMaximoNombre + " caracteres.");
            }

            bool existeCategoria = categoriaDatos.ExisteCategoriaPorNombre(categoria.NombreCategoria);

            if (existeCategoria)
            {
                throw new NegocioException(ErrorNegocio.Duplicado, "La categoria ya existe.");
            }

            return categoriaDatos.AgregarCategoria(categoria);
        }

        public int darDeBajaCategoria(int idCategoria)
        {
            if (idCategoria <= 0)
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "El idCategoria tiene que ser mayor a cero.");
            }

            bool existeCategoria = categoriaDatos.ExisteCategoria(idCategoria);

            if (!existeCategoria)
            {
                throw new NegocioException(ErrorNegocio.NoEncontrado, "La categoria no existe.");
            }

            return categoriaDatos.darDeBajaCategoria(idCategoria);
        }

        public int darDeAltaCategoria(int idCategoria)
        {
            if (idCategoria <= 0)
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "El idCategoria tiene que ser mayor a cero.");
            }

            bool existeCategoria = categoriaDatos.ExisteCategoria(idCategoria);

            if (!existeCategoria)
            {
                throw new NegocioException(ErrorNegocio.NoEncontrado, "La categoria no existe.");
            }

            return categoriaDatos.darDeAltaCategoria(idCategoria);
        }
    }
}
