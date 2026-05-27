using Servyagro.Application.DTOs;
using System.ComponentModel.DataAnnotations;

namespace Servyagro.Tests.DTOs
{
    [TestClass]
    public class CategoriaDtoTests
    {
        private IList<ValidationResult> ValidarModelo(object modelo)
        {
            var context = new ValidationContext(modelo);
            var results = new List<ValidationResult>();

            Validator.TryValidateObject(
                modelo,
                context,
                results,
                true);

            return results;
        }

        [TestMethod]
        public void CategoriaDto_Valido_NoDebeGenerarErrores()
        {
            var dto = new CategoriaDto
            {
                CategoriaId = 1,
                Nombre = "Fertilizantes",
                Descripcion = "Productos agrícolas",
                Estado = true
            };

            var resultados = ValidarModelo(dto);

            Assert.AreEqual(0, resultados.Count);
        }

        [TestMethod]
        public void CategoriaDto_SinNombre_DebeGenerarError()
        {
            var dto = new CategoriaDto
            {
                Nombre = ""
            };

            var resultados = ValidarModelo(dto);

            Assert.IsTrue(resultados.Count > 0);
        }

        [TestMethod]
        public void CategoriaDto_NombreMuyLargo_DebeGenerarError()
        {
            var dto = new CategoriaDto
            {
                Nombre = new string('A', 101)
            };

            var resultados = ValidarModelo(dto);

            Assert.IsTrue(resultados.Count > 0);
        }

        [TestMethod]
        public void CategoriaDto_DescripcionLarga_NoDebeGenerarError()
        {
            var dto = new CategoriaDto
            {
                Nombre = "Semillas",
                Descripcion = new string('B', 200),
                Estado = true
            };

            var resultados = ValidarModelo(dto);

            Assert.AreEqual(0, resultados.Count);
        }
    }
}