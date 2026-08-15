using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using EstudioGrabacionCRUD.Controllers;
using EstudioGrabacionCRUD.Data;
using EstudioGrabacionCRUD.Models;
using Xunit;

namespace EstudioGrabacionCRUD.Tests
{
    public class SalasControllerTests
    {
        private EstudioContext GetContextConNombreUnico()
        {
            var options = new DbContextOptionsBuilder<EstudioContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new EstudioContext(options);
        }

        [Fact]
        public async Task GetSalas_SinRegistros_DevuelveListaVacia()
        {
            var context = GetContextConNombreUnico();
            var controller = new SalasController(context);

            var resultado = await controller.GetSalas();

            var lista = Assert.IsAssignableFrom<IEnumerable<SalaGrabacion>>(resultado.Value);
            Assert.Empty(lista);
        }

        [Fact]
        public async Task PostSala_DatosValidos_CreaSalaCorrectamente()
        {
            var context = GetContextConNombreUnico();
            var controller = new SalasController(context);

            var nuevaSala = new SalaGrabacion
            {
                Nombre = "Sala Test",
                Tipo = TipoSala.GrabacionVocal,
                CapacidadPersonas = 3,
                TarifaPorHora = 50.00m,
                Activa = true
            };

            var resultado = await controller.PostSala(nuevaSala);
            var creado = Assert.IsType<CreatedAtActionResult>(resultado.Result);
            var salaCreada = Assert.IsType<SalaGrabacion>(creado.Value);

            Assert.Equal("Sala Test", salaCreada.Nombre);
            Assert.True(salaCreada.SalaId > 0);
        }

        [Fact]
        public async Task GetSala_IdExistente_DevuelveSala()
        {
            var context = GetContextConNombreUnico();
            context.Salas.Add(new SalaGrabacion { Nombre = "Sala B", Tipo = TipoSala.GrabacionBanda, CapacidadPersonas = 8, TarifaPorHora = 80.00m });
            await context.SaveChangesAsync();
            var controller = new SalasController(context);

            var resultado = await controller.GetSala(1);

            var sala = Assert.IsType<SalaGrabacion>(resultado.Value);
            Assert.Equal("Sala B", sala.Nombre);
        }

        [Fact]
        public async Task GetSala_IdInexistente_DevuelveNotFound()
        {
            var context = GetContextConNombreUnico();
            var controller = new SalasController(context);

            var resultado = await controller.GetSala(999);

            Assert.IsType<NotFoundObjectResult>(resultado.Result);
        }

        [Fact]
        public async Task PutSala_DatosValidos_ActualizaSala()
        {
            var context = GetContextConNombreUnico();
            var sala = new SalaGrabacion { Nombre = "Sala C", Tipo = TipoSala.Ensayo, CapacidadPersonas = 6, TarifaPorHora = 25.00m };
            context.Salas.Add(sala);
            await context.SaveChangesAsync();

            var controller = new SalasController(context);
            sala.TarifaPorHora = 30.00m;

            var resultado = await controller.PutSala(sala.SalaId, sala);

            Assert.IsType<NoContentResult>(resultado);
            var salaActualizada = await context.Salas.FindAsync(sala.SalaId);
            Assert.Equal(30.00m, salaActualizada!.TarifaPorHora);
        }

        [Fact]
        public async Task DeleteSala_IdExistente_EliminaSala()
        {
            var context = GetContextConNombreUnico();
            var sala = new SalaGrabacion { Nombre = "Sala a Borrar", Tipo = TipoSala.MezclaMasterizacion, CapacidadPersonas = 2, TarifaPorHora = 60.00m };
            context.Salas.Add(sala);
            await context.SaveChangesAsync();

            var controller = new SalasController(context);
            var resultado = await controller.DeleteSala(sala.SalaId);

            Assert.IsType<NoContentResult>(resultado);
            Assert.Empty(context.Salas);
        }

        [Fact]
        public async Task DeleteSala_IdInexistente_DevuelveNotFound()
        {
            var context = GetContextConNombreUnico();
            var controller = new SalasController(context);

            var resultado = await controller.DeleteSala(999);

            Assert.IsType<NotFoundObjectResult>(resultado);
        }
    }
}