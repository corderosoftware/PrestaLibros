using Moq;
using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Implementaciones;

namespace PrestaLibros.Tests;

public class OrdenServiceTests
{
    private readonly Mock<IOrdenRepository> _mockOrdenRepository;
    private readonly Mock<ICarritoRepository> _mockCarritoRepository;
    private readonly Mock<ILibroRepository> _mockLibroRepository;
    private readonly OrdenServiceImp _service;

    public OrdenServiceTests()
    {
        _mockOrdenRepository = new Mock<IOrdenRepository>();
        _mockCarritoRepository = new Mock<ICarritoRepository>();
        _mockLibroRepository = new Mock<ILibroRepository>();
        _service = new OrdenServiceImp(
            _mockOrdenRepository.Object,
            _mockCarritoRepository.Object,
            _mockLibroRepository.Object
        );
    }

    #region CrearOrden Tests

    [Fact]
    public void CrearOrden_CarritoConItems_DebeCrearOrdenCorrectamente()
    {
        // Arrange
        var libro1 = new Libro
        {
            Id = 1,
            Titulo = "Libro 1",
            Precio = 25.50m,
            Disponible = true,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 2020
        };

        var libro2 = new Libro
        {
            Id = 2,
            Titulo = "Libro 2",
            Precio = 30.00m,
            Disponible = true,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 2021
        };

        var itemsCarrito = new List<CarritoItem>
        {
            new CarritoItem { Id = 1, UsuarioId = "user1", LibroId = 1, Cantidad = 2, Libro = libro1 },
            new CarritoItem { Id = 2, UsuarioId = "user1", LibroId = 2, Cantidad = 1, Libro = libro2 }
        };

        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(itemsCarrito);
        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro1);
        _mockLibroRepository.Setup(r => r.GetById(2)).Returns(libro2);

        // Act
        var orden = _service.CrearOrden("user1");

        // Assert
        Assert.NotNull(orden);
        Assert.Equal("user1", orden.UsuarioId);
        Assert.Equal("Completada", orden.Estado);
        Assert.Equal(81.00m, orden.Total); // (25.50 * 2) + (30.00 * 1)
        Assert.Equal(2, orden.Detalles.Count);

        _mockOrdenRepository.Verify(r => r.Add(It.IsAny<Orden>()), Times.Once);
        _mockOrdenRepository.Verify(r => r.SaveChanges(), Times.Once);
        _mockLibroRepository.Verify(r => r.Update(It.Is<Libro>(l => l.Disponible == false)), Times.Exactly(2));
        _mockCarritoRepository.Verify(r => r.DeleteByUsuarioId("user1"), Times.Once);
    }

    [Fact]
    public void CrearOrden_CarritoVacio_DebeLanzarExcepcion()
    {
        // Arrange
        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(new List<CarritoItem>());

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.CrearOrden("user1"));
        Assert.Equal("El carrito está vacío", exception.Message);
    }

    [Fact]
    public void CrearOrden_DebeCrearDetallesCorrectamente()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Precio = 25.50m,
            Disponible = true,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        var itemsCarrito = new List<CarritoItem>
        {
            new CarritoItem { Id = 1, UsuarioId = "user1", LibroId = 1, Cantidad = 3, Libro = libro }
        };

        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(itemsCarrito);
        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act
        var orden = _service.CrearOrden("user1");

        // Assert
        var detalle = orden.Detalles.First();
        Assert.Equal(1, detalle.LibroId);
        Assert.Equal(3, detalle.Cantidad);
        Assert.Equal(25.50m, detalle.PrecioUnitario);
    }

    [Fact]
    public void CrearOrden_DebeMarcarLibrosComoNoDisponibles()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Precio = 25.50m,
            Disponible = true,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        var itemsCarrito = new List<CarritoItem>
        {
            new CarritoItem { Id = 1, UsuarioId = "user1", LibroId = 1, Cantidad = 1, Libro = libro }
        };

        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(itemsCarrito);
        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act
        _service.CrearOrden("user1");

        // Assert
        Assert.False(libro.Disponible);
        _mockLibroRepository.Verify(r => r.Update(libro), Times.Once);
        _mockLibroRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void CrearOrden_DebeVaciarCarritoDespuesDeCrear()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Precio = 25.50m,
            Disponible = true,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        var itemsCarrito = new List<CarritoItem>
        {
            new CarritoItem { Id = 1, UsuarioId = "user1", LibroId = 1, Cantidad = 1, Libro = libro }
        };

        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(itemsCarrito);
        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act
        _service.CrearOrden("user1");

        // Assert
        _mockCarritoRepository.Verify(r => r.DeleteByUsuarioId("user1"), Times.Once);
        _mockCarritoRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    #endregion

    #region ObtenerOrdenPorId Tests

    [Fact]
    public void ObtenerOrdenPorId_OrdenExistente_DebeRetornarOrden()
    {
        // Arrange
        var ordenEsperada = new Orden
        {
            Id = 1,
            UsuarioId = "user1",
            Total = 100.00m,
            Estado = "Completada"
        };

        _mockOrdenRepository.Setup(r => r.GetByIdWithDetalles(1)).Returns(ordenEsperada);

        // Act
        var resultado = _service.ObtenerOrdenPorId(1);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(1, resultado.Id);
        Assert.Equal("user1", resultado.UsuarioId);
        Assert.Equal(100.00m, resultado.Total);
    }

    [Fact]
    public void ObtenerOrdenPorId_OrdenNoExistente_DebeRetornarNull()
    {
        // Arrange
        _mockOrdenRepository.Setup(r => r.GetByIdWithDetalles(999)).Returns((Orden?)null);

        // Act
        var resultado = _service.ObtenerOrdenPorId(999);

        // Assert
        Assert.Null(resultado);
    }

    #endregion

    #region ObtenerOrdenesPorUsuario Tests

    [Fact]
    public void ObtenerOrdenesPorUsuario_DebeRetornarOrdenesDelUsuario()
    {
        // Arrange
        var ordenesEsperadas = new List<Orden>
        {
            new Orden { Id = 1, UsuarioId = "user1", Total = 50.00m, Estado = "Completada" },
            new Orden { Id = 2, UsuarioId = "user1", Total = 75.00m, Estado = "Completada" }
        };

        _mockOrdenRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(ordenesEsperadas);

        // Act
        var resultado = _service.ObtenerOrdenesPorUsuario("user1");

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count());
        Assert.All(resultado, o => Assert.Equal("user1", o.UsuarioId));
    }

    [Fact]
    public void ObtenerOrdenesPorUsuario_UsuarioSinOrdenes_DebeRetornarListaVacia()
    {
        // Arrange
        _mockOrdenRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(new List<Orden>());

        // Act
        var resultado = _service.ObtenerOrdenesPorUsuario("user1");

        // Assert
        Assert.NotNull(resultado);
        Assert.Empty(resultado);
    }

    #endregion

    #region ActualizarEstado Tests

    [Fact]
    public void ActualizarEstado_OrdenExistente_DebeActualizarCorrectamente()
    {
        // Arrange
        var orden = new Orden
        {
            Id = 1,
            UsuarioId = "user1",
            Estado = "Pendiente"
        };

        _mockOrdenRepository.Setup(r => r.GetById(1)).Returns(orden);

        // Act
        _service.ActualizarEstado(1, "Enviada");

        // Assert
        Assert.Equal("Enviada", orden.Estado);
        _mockOrdenRepository.Verify(r => r.Update(orden), Times.Once);
        _mockOrdenRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void ActualizarEstado_OrdenNoExistente_DebeLanzarExcepcion()
    {
        // Arrange
        _mockOrdenRepository.Setup(r => r.GetById(999)).Returns((Orden?)null);

        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.ActualizarEstado(999, "Enviada"));
        Assert.Equal("Orden no encontrada", exception.Message);
    }

    #endregion
}
