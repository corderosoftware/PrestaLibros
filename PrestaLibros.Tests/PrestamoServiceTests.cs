using Moq;
using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Implementaciones;

namespace PrestaLibros.Tests;

public class PrestamoServiceTests
{
    private readonly Mock<IPrestamoRepository> _mockPrestamoRepository;
    private readonly Mock<ILibroRepository> _mockLibroRepository;
    private readonly PrestamoServiceImp _service;

    public PrestamoServiceTests()
    {
        _mockPrestamoRepository = new Mock<IPrestamoRepository>();
        _mockLibroRepository = new Mock<ILibroRepository>();
        _service = new PrestamoServiceImp(_mockPrestamoRepository.Object, _mockLibroRepository.Object);
    }

    #region CrearPrestamo Tests

    [Fact]
    public void CrearPrestamo_LibroDisponible_DebeCrearPrestamoCorrectamente()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Disponible = true,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        var fechaDevolucion = DateTime.Now.AddDays(15);

        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act
        _service.CrearPrestamo(1, "user1", fechaDevolucion);

        // Assert
        _mockPrestamoRepository.Verify(r => r.Add(It.Is<Prestamo>(p =>
            p.LibroId == 1 &&
            p.UsuarioId == "user1" &&
            p.FechaDevolucion == fechaDevolucion &&
            p.Estado == "Prestado"
        )), Times.Once);

        Assert.False(libro.Disponible);
        Assert.Equal("user1", libro.PrestadoA);
        _mockLibroRepository.Verify(r => r.Update(libro), Times.Once);
        _mockPrestamoRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void CrearPrestamo_LibroNoDisponible_NoDebeCrearPrestamo()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Disponible = false,
            PrestadoA = "otro_usuario",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        var fechaDevolucion = DateTime.Now.AddDays(15);

        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act
        _service.CrearPrestamo(1, "user1", fechaDevolucion);

        // Assert
        _mockPrestamoRepository.Verify(r => r.Add(It.IsAny<Prestamo>()), Times.Never);
        _mockPrestamoRepository.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void CrearPrestamo_LibroNoExiste_NoDebeCrearPrestamo()
    {
        // Arrange
        _mockLibroRepository.Setup(r => r.GetById(999)).Returns((Libro?)null);
        var fechaDevolucion = DateTime.Now.AddDays(15);

        // Act
        _service.CrearPrestamo(999, "user1", fechaDevolucion);

        // Assert
        _mockPrestamoRepository.Verify(r => r.Add(It.IsAny<Prestamo>()), Times.Never);
        _mockPrestamoRepository.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void CrearPrestamo_DebeEstablecerFechaPrestamoActual()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Disponible = true,
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        var fechaDevolucion = DateTime.Now.AddDays(15);
        var fechaAntes = DateTime.Now;

        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act
        _service.CrearPrestamo(1, "user1", fechaDevolucion);

        // Assert
        _mockPrestamoRepository.Verify(r => r.Add(It.Is<Prestamo>(p =>
            p.FechaPrestamo >= fechaAntes &&
            p.FechaPrestamo <= DateTime.Now
        )), Times.Once);
    }

    #endregion

    #region DevolverPrestamo Tests

    [Fact]
    public void DevolverPrestamo_PrestamoActivo_DebeDevolver()
    {
        // Arrange
        var prestamo = new Prestamo
        {
            Id = 1,
            LibroId = 1,
            UsuarioId = "user1",
            Estado = "Prestado",
            FechaPrestamo = DateTime.Now.AddDays(-10),
            FechaDevolucion = DateTime.Now.AddDays(5)
        };

        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Disponible = false,
            PrestadoA = "user1",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        _mockPrestamoRepository.Setup(r => r.GetById(1)).Returns(prestamo);
        _mockLibroRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act
        _service.DevolverPrestamo(1);

        // Assert
        Assert.Equal("Devuelto", prestamo.Estado);
        Assert.NotNull(prestamo.FechaDevolucionReal);
        Assert.True(libro.Disponible);
        Assert.Equal(string.Empty, libro.PrestadoA);

        _mockPrestamoRepository.Verify(r => r.Update(prestamo), Times.Once);
        _mockLibroRepository.Verify(r => r.Update(libro), Times.Once);
        _mockPrestamoRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void DevolverPrestamo_PrestamoYaDevuelto_NoDebeActualizar()
    {
        // Arrange
        var prestamo = new Prestamo
        {
            Id = 1,
            LibroId = 1,
            UsuarioId = "user1",
            Estado = "Devuelto",
            FechaPrestamo = DateTime.Now.AddDays(-10),
            FechaDevolucion = DateTime.Now.AddDays(5),
            FechaDevolucionReal = DateTime.Now.AddDays(-1)
        };

        _mockPrestamoRepository.Setup(r => r.GetById(1)).Returns(prestamo);

        // Act
        _service.DevolverPrestamo(1);

        // Assert
        _mockPrestamoRepository.Verify(r => r.Update(It.IsAny<Prestamo>()), Times.Never);
        _mockLibroRepository.Verify(r => r.Update(It.IsAny<Libro>()), Times.Never);
        _mockPrestamoRepository.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void DevolverPrestamo_PrestamoNoExiste_NoDebeActualizar()
    {
        // Arrange
        _mockPrestamoRepository.Setup(r => r.GetById(999)).Returns((Prestamo?)null);

        // Act
        _service.DevolverPrestamo(999);

        // Assert
        _mockPrestamoRepository.Verify(r => r.Update(It.IsAny<Prestamo>()), Times.Never);
        _mockPrestamoRepository.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void DevolverPrestamo_LibroNoExiste_DebeActualizarSoloPrestamo()
    {
        // Arrange
        var prestamo = new Prestamo
        {
            Id = 1,
            LibroId = 999,
            UsuarioId = "user1",
            Estado = "Prestado",
            FechaPrestamo = DateTime.Now.AddDays(-10),
            FechaDevolucion = DateTime.Now.AddDays(5)
        };

        _mockPrestamoRepository.Setup(r => r.GetById(1)).Returns(prestamo);
        _mockLibroRepository.Setup(r => r.GetById(999)).Returns((Libro?)null);

        // Act
        _service.DevolverPrestamo(1);

        // Assert
        Assert.Equal("Devuelto", prestamo.Estado);
        _mockPrestamoRepository.Verify(r => r.Update(prestamo), Times.Once);
        _mockLibroRepository.Verify(r => r.Update(It.IsAny<Libro>()), Times.Never);
    }

    #endregion

    #region ObtenerPorId Tests

    [Fact]
    public void ObtenerPorId_PrestamoExistente_DebeRetornarPrestamo()
    {
        // Arrange
        var prestamoEsperado = new Prestamo
        {
            Id = 1,
            LibroId = 1,
            UsuarioId = "user1",
            Estado = "Prestado"
        };

        _mockPrestamoRepository.Setup(r => r.GetById(1)).Returns(prestamoEsperado);

        // Act
        var resultado = _service.ObtenerPorId(1);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(1, resultado.Id);
        Assert.Equal("user1", resultado.UsuarioId);
    }

    [Fact]
    public void ObtenerPorId_PrestamoNoExistente_DebeRetornarNull()
    {
        // Arrange
        _mockPrestamoRepository.Setup(r => r.GetById(999)).Returns((Prestamo?)null);

        // Act
        var resultado = _service.ObtenerPorId(999);

        // Assert
        Assert.Null(resultado);
    }

    #endregion

    #region ObtenerTodos Tests

    [Fact]
    public void ObtenerTodos_DebeRetornarListaDePrestamos()
    {
        // Arrange
        var prestamosEsperados = new List<Prestamo>
        {
            new Prestamo { Id = 1, LibroId = 1, UsuarioId = "user1", Estado = "Prestado" },
            new Prestamo { Id = 2, LibroId = 2, UsuarioId = "user2", Estado = "Devuelto" }
        };

        _mockPrestamoRepository.Setup(r => r.GetAllWithRelations()).Returns(prestamosEsperados);

        // Act
        var resultado = _service.ObtenerTodos();

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count);
    }

    [Fact]
    public void ObtenerTodos_SinPrestamos_DebeRetornarListaVacia()
    {
        // Arrange
        _mockPrestamoRepository.Setup(r => r.GetAllWithRelations()).Returns(new List<Prestamo>());

        // Act
        var resultado = _service.ObtenerTodos();

        // Assert
        Assert.NotNull(resultado);
        Assert.Empty(resultado);
    }

    #endregion

    #region ObtenerPrestamosActivos Tests

    [Fact]
    public void ObtenerPrestamosActivos_DebeRetornarSoloPrestamosActivos()
    {
        // Arrange
        var prestamosActivos = new List<Prestamo>
        {
            new Prestamo { Id = 1, LibroId = 1, UsuarioId = "user1", Estado = "Prestado" },
            new Prestamo { Id = 2, LibroId = 2, UsuarioId = "user2", Estado = "Prestado" }
        };

        _mockPrestamoRepository.Setup(r => r.GetPrestamosActivos()).Returns(prestamosActivos);

        // Act
        var resultado = _service.ObtenerPrestamosActivos();

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, p => Assert.Equal("Prestado", p.Estado));
    }

    [Fact]
    public void ObtenerPrestamosActivos_SinPrestamosActivos_DebeRetornarListaVacia()
    {
        // Arrange
        _mockPrestamoRepository.Setup(r => r.GetPrestamosActivos()).Returns(new List<Prestamo>());

        // Act
        var resultado = _service.ObtenerPrestamosActivos();

        // Assert
        Assert.NotNull(resultado);
        Assert.Empty(resultado);
    }

    #endregion
}
