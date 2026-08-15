using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using EstudioGrabacionCRUD.Controllers;
using EstudioGrabacionCRUD.Data;
using EstudioGrabacionCRUD.Models;
using Xunit;

namespace EstudioGrabacionCRUD.Tests
{
    public class ClientesControllerTests
    {
        private EstudioContext GetContextConNombreUnico()
        {
            var options = new DbContextOptionsBuilder<EstudioContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new EstudioContext(options);
        }

        [Fact]
        public async Task GetClientes_SinRegistros_DevuelveListaVacia()
        {
            var context = GetContextConNombreUnico();
            var controller = new ClientesController(context);

            var resultado = await controller.GetClientes();

            var lista = Assert.IsAssignableFrom<IEnumerable<Cliente>>(resultado.Value);
            Assert.Empty(lista);
        }

        [Fact]
        public async Task PostCliente_DatosValidos_CreaClienteCorrectamente()
        {
            var context = GetContextConNombreUnico();
            var controller = new ClientesController(context);

            var nuevoCliente = new Cliente
            {
                Nombre = "Pedro Julio",
                Email = "pedro.test@mail.com",
                GeneroMusical = "Dembow"
            };

            var resultado = await controller.PostCliente(nuevoCliente);
            var creado = Assert.IsType<CreatedAtActionResult>(resultado.Result);
            var clienteCreado = Assert.IsType<Cliente>(creado.Value);

            Assert.Equal("Pedro Julio", clienteCreado.Nombre);
            Assert.True(clienteCreado.ClienteId > 0);
        }

        [Fact]
        public async Task GetCliente_IdExistente_DevuelveCliente()
        {
            var context = GetContextConNombreUnico();
            context.Clientes.Add(new Cliente { Nombre = "Karina Sánchez", Email = "karina@mail.com" });
            await context.SaveChangesAsync();
            var controller = new ClientesController(context);

            var resultado = await controller.GetCliente(1);

            var cliente = Assert.IsType<Cliente>(resultado.Value);
            Assert.Equal("Karina Sánchez", cliente.Nombre);
        }

        [Fact]
        public async Task GetCliente_IdInexistente_DevuelveNotFound()
        {
            var context = GetContextConNombreUnico();
            var controller = new ClientesController(context);

            var resultado = await controller.GetCliente(999);

            Assert.IsType<NotFoundObjectResult>(resultado.Result);
        }

        [Fact]
        public async Task PutCliente_DatosValidos_ActualizaCliente()
        {
            var context = GetContextConNombreUnico();
            var cliente = new Cliente { Nombre = "Roberto Paulino", Email = "roberto@mail.com" };
            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var controller = new ClientesController(context);
            cliente.Nombre = "Roberto Paulino Actualizado";

            var resultado = await controller.PutCliente(cliente.ClienteId, cliente);

            Assert.IsType<NoContentResult>(resultado);
            var clienteActualizado = await context.Clientes.FindAsync(cliente.ClienteId);
            Assert.Equal("Roberto Paulino Actualizado", clienteActualizado!.Nombre);
        }

        [Fact]
        public async Task DeleteCliente_IdExistente_EliminaCliente()
        {
            var context = GetContextConNombreUnico();
            var cliente = new Cliente { Nombre = "Cliente a Borrar", Email = "borrar@mail.com" };
            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var controller = new ClientesController(context);
            var resultado = await controller.DeleteCliente(cliente.ClienteId);

            Assert.IsType<NoContentResult>(resultado);
            Assert.Empty(context.Clientes);
        }

        [Fact]
        public async Task DeleteCliente_IdInexistente_DevuelveNotFound()
        {
            var context = GetContextConNombreUnico();
            var controller = new ClientesController(context);

            var resultado = await controller.DeleteCliente(999);

            Assert.IsType<NotFoundObjectResult>(resultado);
        }
    }
}