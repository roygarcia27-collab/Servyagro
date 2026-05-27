using AutoMapper;
using Servyagro.Application.DTOs;
using Servyagro.Domain.Entities;
using Servyagro.Web.Mappings;

namespace Servyagro.Tests.Mappings
{
    [TestClass]
    public class MappingProfileTests
    {
        private IMapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            return config.CreateMapper();
        }

        [TestMethod]
        public void MappingProfile_DeberiaSerValido()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            config.AssertConfigurationIsValid();
        }

        [TestMethod]
        public void Categoria_A_CategoriaDto_DeberiaMapearCorrectamente()
        {
            var mapper = GetMapper();

            var categoria = new Categoria
            {
                CategoriaId = 1,
                Nombre = "Fertilizantes",
                Descripcion = "Productos agrícolas",
                Estado = true
            };

            var dto = mapper.Map<CategoriaDto>(categoria);

            Assert.IsNotNull(dto);
            Assert.AreEqual(categoria.CategoriaId, dto.CategoriaId);
            Assert.AreEqual(categoria.Nombre, dto.Nombre);
            Assert.AreEqual(categoria.Descripcion, dto.Descripcion);
            Assert.AreEqual(categoria.Estado, dto.Estado);
        }

        [TestMethod]
        public void CategoriaDto_A_Categoria_DeberiaMapearCorrectamente()
        {
            var mapper = GetMapper();

            var dto = new CategoriaDto
            {
                CategoriaId = 2,
                Nombre = "Semillas",
                Descripcion = "Semillas agrícolas",
                Estado = true
            };

            var categoria = mapper.Map<Categoria>(dto);

            Assert.IsNotNull(categoria);
            Assert.AreEqual(dto.CategoriaId, categoria.CategoriaId);
            Assert.AreEqual(dto.Nombre, categoria.Nombre);
            Assert.AreEqual(dto.Descripcion, categoria.Descripcion);
            Assert.AreEqual(dto.Estado, categoria.Estado);
        }
    }
}