using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using EstudioGrabacionCRUD.Controllers;
using EstudioGrabacionCRUD.Data;
using EstudioGrabacionCRUD.Models;
using Xunit;

namespace EstudioGrabacionCRUD.Tests
{
    public class IngenierosControllerTests
    {
        private EstudioContext GetContextConNombreUnico()
        {
            var options = new DbContextOptionsBuilder<EstudioContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new EstudioContext(options);
        }

        [Fact]
        public async Task GetIngenieros_SinRegistros_DevuelveListaVacia()
        {
            var context = GetContextConNombreUnico();
            var controller = new IngenierosController(context);

            var resultado = await controller.GetIngenieros();

            var lista = Assert.IsAssignableFrom<IEnumerable<IngenieroSonido>>(resultado.Value);
            Assert.Empty(lista);
        }

        [Fact]
        public async Task PostIngeniero_DatosValidos_CreaIngenieroCorrectamente()
        {
            var context = GetContextConNombreUnico();
            var controller = new IngenierosController(context);

            var nuevoIngeniero = new IngenieroSonido
            {
                Nombre = "Carlos Test",
                Email = "carlos.test@mail.com",
                Especialidad = Especialidad.Mezcla,
                AniosExperiencia = 8,
                Disponible = true
            };

            var resultado = await controller.PostIngeniero(nuevoIngeniero);
            var creado = Assert.IsType<CreatedAtActionResult>(resultado.Result);
            var ingenieroCreado = Assert.IsType<IngenieroSonido>(creado.Value);

            Assert.Equal("Carlos Test", ingenieroCreado.Nombre);
            Assert.True(ingenieroCreado.IngenieroId > 0);
        }

        [Fact]
        public async Task GetIngeniero_IdExistente_DevuelveIngeniero()
        {
            var context = GetContextConNombreUnico();
            context.Ingenieros.Add(new IngenieroSonido { Nombre = "Ana Fernández", Email = "ana@mail.com", Especialidad = Especialidad.Masterizacion, AniosExperiencia = 12 });
            await context.SaveChangesAsync();
            var controller = new IngenierosController(context);

            var resultado = await controller.GetIngeniero(1);

            var ingeniero = Assert.IsType<IngenieroSonido>(resultado.Value);
            Assert.Equal("Ana Fernández", ingeniero.Nombre);
        }

        [Fact]
        public async Task GetIngeniero_IdInexistente_DevuelveNotFound()
        {
            var context = GetContextConNombreUnico();
            var controller = new IngenierosController(context);

            var resultado = await controller.GetIngeniero(999);

            Assert.IsType<NotFoundObjectResult>(resultado.Result);
        }

        [Fact]
        public async Task PutIngeniero_DatosValidos_ActualizaIngeniero()
        {
            var context = GetContextConNombreUnico();
            var ingeniero = new IngenieroSonido { Nombre = "Luis Ortega", Email = "luis@mail.com", Especialidad = Especialidad.GrabacionEnVivo, AniosExperiencia = 5 };
            context.Ingenieros.Add(ingeniero);
            await context.SaveChangesAsync();

            var controller = new IngenierosController(context);
            ingeniero.AniosExperiencia = 6;

            var resultado = await controller.PutIngeniero(ingeniero.IngenieroId, ingeniero);

            Assert.IsType<NoContentResult>(resultado);
            var ingenieroActualizado = await context.Ingenieros.FindAsync(ingeniero.IngenieroId);
            Assert.Equal(6, ingenieroActualizado!.AniosExperiencia);
        }

        [Fact]
        public async Task DeleteIngeniero_IdExistente_EliminaIngeniero()
        {
            var context = GetContextConNombreUnico();
            var ingeniero = new IngenieroSonido { Nombre = "Ingeniero a Borrar", Email = "borrar@mail.com", Especialidad = Especialidad.ProduccionMusical, AniosExperiencia = 3 };
            context.Ingenieros.Add(ingeniero);
            await context.SaveChangesAsync();

            var controller = new IngenierosController(context);
            var resultado = await controller.DeleteIngeniero(ingeniero.IngenieroId);

            Assert.IsType<NoContentResult>(resultado);
            Assert.Empty(context.Ingenieros);
        }

        [Fact]
        public async Task DeleteIngeniero_IdInexistente_DevuelveNotFound()
        {
            var context = GetContextConNombreUnico();
            var controller = new IngenierosController(context);

            var resultado = await controller.DeleteIngeniero(999);

            Assert.IsType<NotFoundObjectResult>(resultado);
        }
    }
}