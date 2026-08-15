using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using EstudioGrabacionCRUD.Controllers;
using EstudioGrabacionCRUD.Data;
using EstudioGrabacionCRUD.Models;
using Xunit;

namespace EstudioGrabacionCRUD.Tests
{
    public class SesionesControllerTests
    {
        private EstudioContext GetContextConNombreUnico()
        {
            var options = new DbContextOptionsBuilder<EstudioContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new EstudioContext(options);
        }

        private async Task<(Cliente cliente, SalaGrabacion sala)> CrearClienteYSala(EstudioContext context)
        {
            var cliente = new Cliente { Nombre = "Cliente Test", Email = $"{Guid.NewGuid()}@mail.com" };
            var sala = new SalaGrabacion { Nombre = "Sala Test", Tipo = TipoSala.GrabacionVocal, CapacidadPersonas = 3, TarifaPorHora = 45.00m };
            context.Clientes.Add(cliente);
            context.Salas.Add(sala);
            await context.SaveChangesAsync();
            return (cliente, sala);
        }

        [Fact]
        public async Task GetSesiones_SinRegistros_DevuelveListaVacia()
        {
            var context = GetContextConNombreUnico();
            var controller = new SesionesController(context);

            var resultado = await controller.GetSesiones();

            var lista = Assert.IsAssignableFrom<IEnumerable<SesionGrabacion>>(resultado.Value);
            Assert.Empty(lista);
        }

        [Fact]
        public async Task PostSesion_DatosValidos_CreaSesionCorrectamente()
        {
            var context = GetContextConNombreUnico();
            var (cliente, sala) = await CrearClienteYSala(context);
            var controller = new SesionesController(context);

            var nuevaSesion = new SesionGrabacion
            {
                CodigoReserva = "RES-TEST-001",
                ClienteId = cliente.ClienteId,
                SalaId = sala.SalaId,
                FechaHoraInicio = new DateTime(2026, 9, 1, 10, 0, 0),
                FechaHoraFin = new DateTime(2026, 9, 1, 13, 0, 0),
                CostoTotal = 135.00m
            };

            var resultado = await controller.PostSesion(nuevaSesion);
            var creado = Assert.IsType<CreatedAtActionResult>(resultado.Result);
            var sesionCreada = Assert.IsType<SesionGrabacion>(creado.Value);

            Assert.Equal("RES-TEST-001", sesionCreada.CodigoReserva);
            Assert.True(sesionCreada.SesionId > 0);
        }

        [Fact]
        public async Task PostSesion_FechaFinAntesDeInicio_DevuelveBadRequest()
        {
            var context = GetContextConNombreUnico();
            var (cliente, sala) = await CrearClienteYSala(context);
            var controller = new SesionesController(context);

            var sesionInvalida = new SesionGrabacion
            {
                CodigoReserva = "RES-TEST-002",
                ClienteId = cliente.ClienteId,
                SalaId = sala.SalaId,
                FechaHoraInicio = new DateTime(2026, 9, 1, 13, 0, 0),
                FechaHoraFin = new DateTime(2026, 9, 1, 10, 0, 0),
                CostoTotal = 100.00m
            };

            var resultado = await controller.PostSesion(sesionInvalida);

            Assert.IsType<BadRequestObjectResult>(resultado.Result);
        }

        [Fact]
        public async Task PostSesion_SalaYaReservadaEnEseHorario_DevuelveConflict()
        {
            var context = GetContextConNombreUnico();
            var (cliente, sala) = await CrearClienteYSala(context);
            var controller = new SesionesController(context);

            var primeraSesion = new SesionGrabacion
            {
                CodigoReserva = "RES-TEST-003",
                ClienteId = cliente.ClienteId,
                SalaId = sala.SalaId,
                FechaHoraInicio = new DateTime(2026, 9, 1, 10, 0, 0),
                FechaHoraFin = new DateTime(2026, 9, 1, 13, 0, 0),
                CostoTotal = 135.00m
            };
            await controller.PostSesion(primeraSesion);

            var sesionConflictiva = new SesionGrabacion
            {
                CodigoReserva = "RES-TEST-004",
                ClienteId = cliente.ClienteId,
                SalaId = sala.SalaId,
                FechaHoraInicio = new DateTime(2026, 9, 1, 11, 0, 0),
                FechaHoraFin = new DateTime(2026, 9, 1, 14, 0, 0),
                CostoTotal = 135.00m
            };

            var resultado = await controller.PostSesion(sesionConflictiva);

            Assert.IsType<ConflictObjectResult>(resultado.Result);
        }

        [Fact]
        public async Task PostSesion_MismaSalaHorarioDiferente_PermiteLaReserva()
        {
            var context = GetContextConNombreUnico();
            var (cliente, sala) = await CrearClienteYSala(context);
            var controller = new SesionesController(context);

            var primeraSesion = new SesionGrabacion
            {
                CodigoReserva = "RES-TEST-005",
                ClienteId = cliente.ClienteId,
                SalaId = sala.SalaId,
                FechaHoraInicio = new DateTime(2026, 9, 1, 10, 0, 0),
                FechaHoraFin = new DateTime(2026, 9, 1, 13, 0, 0),
                CostoTotal = 135.00m
            };
            await controller.PostSesion(primeraSesion);

            var segundaSesion = new SesionGrabacion
            {
                CodigoReserva = "RES-TEST-006",
                ClienteId = cliente.ClienteId,
                SalaId = sala.SalaId,
                FechaHoraInicio = new DateTime(2026, 9, 1, 14, 0, 0),
                FechaHoraFin = new DateTime(2026, 9, 1, 16, 0, 0),
                CostoTotal = 90.00m
            };

            var resultado = await controller.PostSesion(segundaSesion);

            Assert.IsType<CreatedAtActionResult>(resultado.Result);
        }

        [Fact]
        public async Task GetSesion_IdInexistente_DevuelveNotFound()
        {
            var context = GetContextConNombreUnico();
            var controller = new SesionesController(context);

            var resultado = await controller.GetSesion(999);

            Assert.IsType<NotFoundObjectResult>(resultado.Result);
        }

        [Fact]
        public async Task DeleteSesion_IdExistente_EliminaSesion()
        {
            var context = GetContextConNombreUnico();
            var (cliente, sala) = await CrearClienteYSala(context);
            var controller = new SesionesController(context);

            var sesion = new SesionGrabacion
            {
                CodigoReserva = "RES-TEST-007",
                ClienteId = cliente.ClienteId,
                SalaId = sala.SalaId,
                FechaHoraInicio = new DateTime(2026, 9, 1, 10, 0, 0),
                FechaHoraFin = new DateTime(2026, 9, 1, 13, 0, 0),
                CostoTotal = 135.00m
            };
            await controller.PostSesion(sesion);

            var resultado = await controller.DeleteSesion(sesion.SesionId);

            Assert.IsType<NoContentResult>(resultado);
            Assert.Empty(context.Sesiones);
        }
    }
}