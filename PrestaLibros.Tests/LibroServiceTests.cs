using Moq;
using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Implementaciones;

namespace PrestaLibros.Tests;

public class LibroServiceTests
{
    private readonly Mock<ILibroRepository> _mockRepository;
    private readonly LibroServiceImp _service;

    public LibroServiceTests()
    {
        _mockRepository = new Mock<ILibroRepository>();
        _service = new LibroServiceImp(_mockRepository.Object);
    }

    #region Agregar Tests

    [Fact]
    public void Agregar_LibroValido_DebeAgregarCorrectamente()
    {
        // Arrange
        var libro = new Libro
        {
            Titulo = "El Quijote",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605,
            Precio = 25.50m
        };

        // Act
        _service.Agregar(libro);

        // Assert
        _mockRepository.Verify(r => r.Add(It.Is<Libro>(l =>
            l.Titulo == "El Quijote" &&
            l.Disponible == true &&
            l.PrestadoA == string.Empty
        )), Times.Once);
        _mockRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Agregar_TituloVacio_DebeLanzarExcepcion()
    {
        // Arrange
        var libro = new Libro
        {
            Titulo = "",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 2020
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.Agregar(libro));
        Assert.Equal("El título es requerido", exception.Message);
    }

    [Fact]
    public void Agregar_TituloMuyLargo_DebeLanzarExcepcion()
    {
        // Arrange
        var libro = new Libro
        {
            Titulo = new string('A', 201),
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 2020
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.Agregar(libro));
        Assert.Equal("El título no puede exceder 200 caracteres", exception.Message);
    }

    [Fact]
    public void Agregar_AnioInvalido_DebeLanzarExcepcion()
    {
        // Arrange
        var libro = new Libro
        {
            Titulo = "Libro Test",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 999
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.Agregar(libro));
        Assert.Contains("El año debe estar entre 1000 y", exception.Message);
    }

    [Fact]
    public void Agregar_AutorIdInvalido_DebeLanzarExcepcion()
    {
        // Arrange
        var libro = new Libro
        {
            Titulo = "Libro Test",
            AutorId = 0,
            GeneroId = 1,
            AnioPublicacion = 2020
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.Agregar(libro));
        Assert.Equal("Debe seleccionar un autor válido", exception.Message);
    }

    [Fact]
    public void Agregar_GeneroIdInvalido_DebeLanzarExcepcion()
    {
        // Arrange
        var libro = new Libro
        {
            Titulo = "Libro Test",
            AutorId = 1,
            GeneroId = -1,
            AnioPublicacion = 2020
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.Agregar(libro));
        Assert.Equal("Debe seleccionar un género válido", exception.Message);
    }

    #endregion

    #region Actualizar Tests

    [Fact]
    public void Actualizar_LibroExistente_DebeActualizarCorrectamente()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "Libro Actualizado",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 2020
        };

        _mockRepository.Setup(r => r.Exists(1)).Returns(true);

        // Act
        _service.Actualizar(libro);

        // Assert
        _mockRepository.Verify(r => r.Update(libro), Times.Once);
        _mockRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Actualizar_LibroNoExistente_DebeLanzarExcepcion()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 999,
            Titulo = "Libro Test",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 2020
        };

        _mockRepository.Setup(r => r.Exists(999)).Returns(false);

        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.Actualizar(libro));
        Assert.Equal("Libro con Id 999 no existe", exception.Message);
    }

    #endregion

    #region Eliminar Tests

    [Fact]
    public void Eliminar_LibroExistente_DebeEliminarCorrectamente()
    {
        // Arrange
        int libroId = 1;
        _mockRepository.Setup(r => r.Exists(libroId)).Returns(true);

        // Act
        _service.Eliminar(libroId);

        // Assert
        _mockRepository.Verify(r => r.Delete(libroId), Times.Once);
        _mockRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Eliminar_LibroNoExistente_DebeLanzarExcepcion()
    {
        // Arrange
        int libroId = 999;
        _mockRepository.Setup(r => r.Exists(libroId)).Returns(false);

        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.Eliminar(libroId));
        Assert.Equal("Libro con Id 999 no existe", exception.Message);
    }

    #endregion

    #region ObtenerPorId Tests

    [Fact]
    public void ObtenerPorId_LibroExistente_DebeRetornarLibro()
    {
        // Arrange
        var libroEsperado = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        _mockRepository.Setup(r => r.GetById(1)).Returns(libroEsperado);

        // Act
        var resultado = _service.ObtenerPorId(1);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(1, resultado.Id);
        Assert.Equal("El Quijote", resultado.Titulo);
    }

    [Fact]
    public void ObtenerPorId_LibroNoExistente_DebeLanzarExcepcion()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(999)).Returns((Libro?)null);

        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.ObtenerPorId(999));
        Assert.Equal("Libro con Id 999 no existe", exception.Message);
    }

    #endregion

    #region ObtenerTodos Tests

    [Fact]
    public void ObtenerTodos_DebeRetornarListaDeLibros()
    {
        // Arrange
        var librosEsperados = new List<Libro>
        {
            new Libro { Id = 1, Titulo = "Libro 1", AutorId = 1, GeneroId = 1, AnioPublicacion = 2020 },
            new Libro { Id = 2, Titulo = "Libro 2", AutorId = 2, GeneroId = 2, AnioPublicacion = 2021 }
        };

        _mockRepository.Setup(r => r.GetAllWithRelations()).Returns(librosEsperados);

        // Act
        var resultado = _service.ObtenerTodos();

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count);
    }

    #endregion

    #region Prestar Tests

    [Fact]
    public void Prestar_LibroDisponible_DebePrestarse()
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

        _mockRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act
        _service.Prestar(1, "Juan Pérez");

        // Assert
        _mockRepository.Verify(r => r.Update(It.Is<Libro>(l =>
            l.Disponible == false &&
            l.PrestadoA == "Juan Pérez"
        )), Times.Once);
        _mockRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Prestar_LibroYaPrestado_DebeLanzarExcepcion()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Disponible = false,
            PrestadoA = "María García",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        _mockRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Prestar(1, "Juan Pérez"));
        Assert.Contains("ya está prestado a María García", exception.Message);
    }

    [Fact]
    public void Prestar_NombreUsuarioVacio_DebeLanzarExcepcion()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.Prestar(1, ""));
        Assert.Equal("Debe especificar el nombre de la persona", exception.Message);
    }

    [Fact]
    public void Prestar_LibroNoExistente_DebeLanzarExcepcion()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(999)).Returns((Libro?)null);

        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.Prestar(999, "Juan Pérez"));
        Assert.Equal("Libro con Id 999 no existe", exception.Message);
    }

    #endregion

    #region Devolver Tests

    [Fact]
    public void Devolver_LibroPrestado_DebeDevolver()
    {
        // Arrange
        var libro = new Libro
        {
            Id = 1,
            Titulo = "El Quijote",
            Disponible = false,
            PrestadoA = "Juan Pérez",
            AutorId = 1,
            GeneroId = 1,
            AnioPublicacion = 1605
        };

        _mockRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act
        _service.Devolver(1);

        // Assert
        _mockRepository.Verify(r => r.Update(It.Is<Libro>(l =>
            l.Disponible == true &&
            l.PrestadoA == string.Empty
        )), Times.Once);
        _mockRepository.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Devolver_LibroYaDisponible_DebeLanzarExcepcion()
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

        _mockRepository.Setup(r => r.GetById(1)).Returns(libro);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Devolver(1));
        Assert.Contains("no está prestado", exception.Message);
    }

    [Fact]
    public void Devolver_LibroNoExistente_DebeLanzarExcepcion()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(999)).Returns((Libro?)null);

        // Act & Assert
        var exception = Assert.Throws<KeyNotFoundException>(() => _service.Devolver(999));
        Assert.Equal("Libro con Id 999 no existe", exception.Message);
    }

    #endregion
}
