using API_luceritoStore.Data;
using API_luceritoStore.Models;
using API_luceritoStore.Models.Errores;

namespace API_luceritoStore.Services
{
    public class ProvinciaService
    {
        private const int LargoMaximoNombre = 50;

        private readonly ProvinciaDatos provinciaDatos;
        public ProvinciaService(ProvinciaDatos provinciaDatos)
        {
            this.provinciaDatos = provinciaDatos;
        }

        public List<Provincia> listarProvincias()
        {
            return provinciaDatos.ListarProvincias();
        }

        public int agregarProvincia(Provincia provincia)
        {
            // --- el objeto ---
            if (provincia == null)
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "La provincia no puede ser nula.");
            }

            // --- los campos ---
            if (string.IsNullOrWhiteSpace(provincia.NombreProvincia))
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "El nombre de la provincia es obligatorio.");
            }

            if (provincia.NombreProvincia.Length > LargoMaximoNombre)
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "El nombre no puede superar los " + LargoMaximoNombre + " caracteres.");
            }

            return provinciaDatos.agregarProvincia(provincia);
        }

        public int darDeBajaProvincia(int idProvincia)
        {
            if (idProvincia <= 0)
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "El id de la provincia es invalido.");
            }

            int filas = provinciaDatos.darDeBajaProvincia(idProvincia);

            if (filas == 0)
            {
                throw new NegocioException(ErrorNegocio.NoEncontrado, "La provincia no existe.");
            }

            return filas;
        }

        public int darDeAltaProvincia(int idProvincia)
        {
            if (idProvincia <= 0)
            {
                throw new NegocioException(ErrorNegocio.DatosInvalidos, "El id de la provincia es invalido.");
            }

            int filas = provinciaDatos.darDeAltaProvincia(idProvincia);

            if (filas == 0)
            {
                throw new NegocioException(ErrorNegocio.NoEncontrado, "La provincia no existe.");
            }

            return filas;
        }
    }
}
