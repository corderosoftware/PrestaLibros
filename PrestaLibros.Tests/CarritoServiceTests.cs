using Moq;
using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Implementaciones;

namespace PrestaLibros.Tests;

public class CarritoServiceTests
{
    private readonly Mock<ICarritoRepository> _mockCarritoRepository;
    private readonly Mock<ILibroRepository> _mockLibroRepository;
    private readonly CarritoServiceImp _service;

    public CarritoServiceTests()
    {
        _mockCarritoRepository = new Mock<ICarritoRepository>();
        _mockLibroRepository = new Mock<ILibroRepository>();
        _service = new CarritoServiceImp(_mockCarritoRepository.Object, _mockLibroRepository.Object);
    }

    #region AgregarAlCarrito Tests

    [Fact]
    public void AgregarAlCarrito_LibroNuevo_DebeAgregarCorrectamente()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Disponible = true,
            Precio = 25.50m,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);
        _mockCarritoRepository.Setup(r => r.GetByUsuarioAndLibro("user1", 1)).Returns((CarritoItem?)null);

        // Act
        _service.AgregarAlCarrito("user1", 1, 2);

        // Assert
        _mockCarritoRepository.Verify(r => r.Add(It.Is<CarritoItem>(c =>
            c.UsuarioId == "user1" &&
            c.LibroId == 1 &&
            c.Cantidad == 2
        )), Times.Once);
        _mockCarritoRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void AgregarAlCarrito_LibroYaExisteEnCarrito_DebeIncrementarCantidad()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Disponible = true,
            Precio = 25.50m,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        var itemExistente = new CarritoItem
        {
            Id = 1,
            UsuarioId = "user1",
            LibroId = 1,
            Cantidad = 1
        };

        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);
        _mockCarritoRepository.Setup(r => r.GetByUsuarioAndLibro("user1", 1)).Returns(itemExistente);

        // Act
        _service.AgregarAlCarrito("user1", 1, 2);

        // Assert
        Assert.Equal(3, itemExistente.Cantidad);
        _mockCarritoRepository.Verify(r => r.Update(itemExistente), Times.Once);
        _mockCarritoRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void AgregarAlCarrito_LibroNoExiste_DebeLanzarExcepcion()
    {
        // Arrange
        _mockLibroRepository.Setup(r => r.GetById(999)).Returns((Libro?)null);

        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.AgregarAlCarrito("user1", 999));
        Assert.Equal("El libro no existe", exception.Message);
    }

    [Fact]
    public void AgregarAlCarrito_LibroNoDisponible_DebeLanzarExcepcion()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Disponible = false,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.AgregarAlCarrito("user1", 1));
        Assert.Equal("El libro no está disponible para compra", exception.Message);
    }

    #endregion

    #region ActualizarCantidad Tests

    [Fact]
    public void ActualizarCantidad_CantidadValida_DebeActualizar()
    {
        // Arrange
        var item = new CarritoItem
        {
            Id = 1,
            UsuarioId = "user1",
            LibroId = 1,
            Cantidad = 2
        };

        _mockCarritoRepository.Setup(r => r.GetById(1)).Returns(item);

        // Act
        _service.ActualizarCantidad(1, 5);

        // Assert
        Assert.Equal(5, item.Cantidad);
        _mockCarritoRepository.Verify(r => r.Update(item), Times.Once);
        _mockCarritoRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void ActualizarCantidad_CantidadCeroONegativa_DebeLanzarExcepcion()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.ActualizarCantidad(1, 0));
        Assert.Equal("La cantidad debe ser mayor a 0", exception.Message);
    }

    [Fact]
    public void ActualizarCantidad_ItemNoExiste_DebeLanzarExcepcion()
    {
        // Arrange
        _mockCarritoRepository.Setup(r => r.GetById(999)).Returns((CarritoItem?)null);

        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.ActualizarCantidad(999, 5));
        Assert.Equal("Item del carrito no encontrado", exception.Message);
    }

    #endregion

    #region EliminarDelCarrito Tests

    [Fact]
    public void EliminarDelCarrito_DebeEliminarCorrectamente()
    {
        // Arrange
        int itemId = 1;

        // Act
        _service.EliminarDelCarrito(itemId);

        // Assert
        _mockCarritoRepository.Verify(r => r.Delete(itemId), Times.Once);
        _mockCarritoRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    #endregion

    #region VaciarCarrito Tests

    [Fact]
    public void VaciarCarrito_DebeEliminarTodosLosItems()
    {
        // Arrange
        string usuarioId = "user1";

        // Act
        _service.VaciarCarrito(usuarioId);

        // Assert
        _mockCarritoRepository.Verify(r => r.DeleteByUsuarioId(usuarioId), Times.Once);
        _mockCarritoRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    #endregion

    #region ObtenerCarritoPorUsuario Tests

    [Fact]
    public void ObtenerCarritoPorUsuario_DebeRetornarItems()
    {
        // Arrange
        var itemsEsperados = new List<CarritoItem>
        {
            new CarritoItem { Id = 1, UsuarioId = "user1", LibroId = 1, Cantidad = 2 },
            new CarritoItem { Id = 2, UsuarioId = "user1", LibroId = 2, Cantidad = 1 }
        };

        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(itemsEsperados);

        // Act
        var resultado = _service.ObtenerCarritoPorUsuario("user1");

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count());
    }

    #endregion

    #region ObtenerTotalCarrito Tests

    [Fact]
    public void ObtenerTotalCarrito_DebeCalcularCorrectamente()
    {
        // Arrange
        var items = new List<CarritoItem>
        {
            new CarritoItem
            {
                Id = 1,
                UsuarioId = "user1",
                LibroId = 1,
                Cantidad = 2,
                Libro = new Libro { Id = 1, Precio = 25.50m, Titulo = "Libro 1", AutorId = 1, GeneroId = 1, AnioPublicacion = 2020 }
            },
            new CarritoItem
            {
                Id = 2,
                UsuarioId = "user1",
                LibroId = 2,
                Cantidad = 1,
                Libro = new Libro { Id = 2, Precio = 30.00m, Titulo = "Libro 2", AutorId = 1, GeneroId = 1, AnioPublicacion = 2021 }
            }
        };

        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(items);

        // Act
        var total = _service.ObtenerTotalCarrito("user1");

        // Assert
        Assert.Equal(81.00m, total); // (25.50 * 2) + (30.00 * 1) = 81.00
    }

    [Fact]
    public void ObtenerTotalCarrito_CarritoVacio_DebeRetornarCero()
    {
        // Arrange
        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(new List<CarritoItem>());

        // Act
        var total = _service.ObtenerTotalCarrito("user1");

        // Assert
        Assert.Equal(0m, total);
    }

    #endregion

    #region ObtenerCantidadItems Tests

    [Fact]
    public void ObtenerCantidadItems_DebeCalcularCorrectamente()
    {
        // Arrange
        var items = new List<CarritoItem>
        {
            new CarritoItem { Id = 1, UsuarioId = "user1", LibroId = 1, Cantidad = 2 },
            new CarritoItem { Id = 2, UsuarioId = "user1", LibroId = 2, Cantidad = 3 }
        };

        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(items);

        // Act
        var cantidad = _service.ObtenerCantidadItems("user1");

        // Assert
        Assert.Equal(5, cantidad); // 2 + 3 = 5
    }

    [Fact]
    public void ObtenerCantidadItems_CarritoVacio_DebeRetornarCero()
    {
        // Arrange
        _mockCarritoRepository.Setup(r => r.GetByUsuarioId("user1")).Returns(new List<CarritoItem>());

        // Act
        var cantidad = _service.ObtenerCantidadItems("user1");

        // Assert
        Assert.Equal(0, cantidad);
    }

    #endregion
}
