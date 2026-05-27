using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servyagro.Application.DTOs;
using Servyagro.Domain.Entities;
using Servyagro.Infrastructure.Data;
using Servyagro.Web.Controllers;
using Servyagro.Web.Mappings;

namespace Servyagro.Tests.Controllers
{
    [TestClass]
    public class CategoriaControllerTests
    {
        private ServyagroDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ServyagroDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ServyagroDbContext(options);
        }

        private IMapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            return config.CreateMapper();
        }

        private CategoriaController GetController(ServyagroDbContext context)
        {
            return new CategoriaController(context, GetMapper());
        }

        [TestMethod]
        public async Task Index_DeberiaRetornarVistaConCategorias()
        {
            using var context = GetDbContext();

            context.Categorias.Add(new Categoria
            {
                Nombre = "Fertilizantes",
                Descripcion = "Productos para el suelo",
                Estado = true
            });

            await context.SaveChangesAsync();

            var controller = GetController(context);

            var result = await controller.Index();

            Assert.IsInstanceOfType(result, typeof(ViewResult));

            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);

            var model = viewResult.Model as List<CategoriaDto>;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.Count);
            Assert.AreEqual("Fertilizantes", model[0].Nombre);
        }

        [TestMethod]
        public void Create_Get_DeberiaRetornarVista()
        {
            using var context = GetDbContext();
            var controller = GetController(context);

            var result = controller.Create();

            Assert.IsInstanceOfType(result, typeof(ViewResult));
        }

        [TestMethod]
        public async Task Create_Post_Valido_DeberiaGuardarCategoria()
        {
            using var context = GetDbContext();
            var controller = GetController(context);

            var dto = new CategoriaDto
            {
                Nombre = "Semillas",
                Descripcion = "Semillas agrícolas",
                Estado = true
            };

            var result = await controller.Create(dto);

            Assert.AreEqual(1, await context.Categorias.CountAsync());
            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));

            var redirect = result as RedirectToActionResult;
            Assert.AreEqual("Index", redirect?.ActionName);
        }

        [TestMethod]
        public async Task Create_Post_Invalido_DeberiaRetornarVista()
        {
            using var context = GetDbContext();
            var controller = GetController(context);

            controller.ModelState.AddModelError("Nombre", "El nombre es obligatorio");

            var dto = new CategoriaDto
            {
                Nombre = "",
                Descripcion = "Sin nombre",
                Estado = true
            };

            var result = await controller.Create(dto);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
            Assert.AreEqual(0, await context.Categorias.CountAsync());
        }

        [TestMethod]
        public async Task Edit_Get_Existente_DeberiaRetornarVistaConCategoria()
        {
            using var context = GetDbContext();

            var categoria = new Categoria
            {
                Nombre = "Herramientas",
                Descripcion = "Herramientas agrícolas",
                Estado = true
            };

            context.Categorias.Add(categoria);
            await context.SaveChangesAsync();

            var controller = GetController(context);

            var result = await controller.Edit(categoria.CategoriaId);

            Assert.IsInstanceOfType(result, typeof(ViewResult));

            var viewResult = result as ViewResult;
            var model = viewResult?.Model as CategoriaDto;

            Assert.IsNotNull(model);
            Assert.AreEqual("Herramientas", model.Nombre);
        }

        [TestMethod]
        public async Task Edit_Get_NoExistente_DeberiaRetornarNotFound()
        {
            using var context = GetDbContext();
            var controller = GetController(context);

            var result = await controller.Edit(999);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task Edit_Post_Valido_DeberiaActualizarCategoria()
        {
            using var context = GetDbContext();

            var categoria = new Categoria
            {
                Nombre = "Veterinarios",
                Descripcion = "Productos veterinarios",
                Estado = true
            };

            context.Categorias.Add(categoria);
            await context.SaveChangesAsync();

            var controller = GetController(context);

            var dto = new CategoriaDto
            {
                CategoriaId = categoria.CategoriaId,
                Nombre = "Veterinaria",
                Descripcion = "Productos para animales",
                Estado = true
            };

            var result = await controller.Edit(categoria.CategoriaId, dto);

            var categoriaActualizada = await context.Categorias.FindAsync(categoria.CategoriaId);

            Assert.IsNotNull(categoriaActualizada);
            Assert.AreEqual("Veterinaria", categoriaActualizada.Nombre);
            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
        }

        [TestMethod]
        public async Task Edit_Post_IdIncorrecto_DeberiaRetornarBadRequest()
        {
            using var context = GetDbContext();
            var controller = GetController(context);

            var dto = new CategoriaDto
            {
                CategoriaId = 1,
                Nombre = "Alimentos",
                Estado = true
            };

            var result = await controller.Edit(2, dto);

            Assert.IsInstanceOfType(result, typeof(BadRequestResult));
        }

        [TestMethod]
        public async Task Edit_Post_ModeloInvalido_DeberiaRetornarVista()
        {
            using var context = GetDbContext();
            var controller = GetController(context);

            controller.ModelState.AddModelError("Nombre", "El nombre es obligatorio");

            var dto = new CategoriaDto
            {
                CategoriaId = 1,
                Nombre = "",
                Estado = true
            };

            var result = await controller.Edit(1, dto);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
        }

        [TestMethod]
        public async Task Delete_Get_Existente_DeberiaRetornarVista()
        {
            using var context = GetDbContext();

            var categoria = new Categoria
            {
                Nombre = "Fungicidas",
                Descripcion = "Control de hongos",
                Estado = true
            };

            context.Categorias.Add(categoria);
            await context.SaveChangesAsync();

            var controller = GetController(context);

            var result = await controller.Delete(categoria.CategoriaId);

            Assert.IsInstanceOfType(result, typeof(ViewResult));
        }

        [TestMethod]
        public async Task Delete_Get_NoExistente_DeberiaRetornarNotFound()
        {
            using var context = GetDbContext();
            var controller = GetController(context);

            var result = await controller.Delete(999);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task DeleteConfirmed_Existente_DeberiaEliminarCategoria()
        {
            using var context = GetDbContext();

            var categoria = new Categoria
            {
                Nombre = "Insecticidas",
                Descripcion = "Control de plagas",
                Estado = true
            };

            context.Categorias.Add(categoria);
            await context.SaveChangesAsync();

            var controller = GetController(context);

            var result = await controller.DeleteConfirmed(categoria.CategoriaId);

            Assert.AreEqual(0, await context.Categorias.CountAsync());
            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
        }

        [TestMethod]
        public async Task DeleteConfirmed_NoExistente_DeberiaRetornarNotFound()
        {
            using var context = GetDbContext();
            var controller = GetController(context);

            var result = await controller.DeleteConfirmed(999);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }
    }
}