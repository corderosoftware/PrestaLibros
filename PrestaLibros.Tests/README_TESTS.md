# PrestaLibros - Tests Unitarios

Este proyecto contiene los tests unitarios para la solución PrestaLibros, siguiendo el patrón AAA (Arrange-Act-Assert).

## Estructura de Tests

### 1. LibroServiceTests (21 tests)
- **Agregar**: Validaciones de título, año, autor, género
- **Actualizar**: Verificación de existencia y validaciones
- **Eliminar**: Verificación de existencia
- **Prestar**: Validación de disponibilidad y usuario
- **Devolver**: Validación de estado del libro
- **ObtenerPorId**: Búsqueda de libros
- **ObtenerTodos**: Listado completo

### 2. CarritoServiceTests (15 tests)
- **AgregarAlCarrito**: Validación de libro y disponibilidad
- **ActualizarCantidad**: Validación de cantidades
- **EliminarDelCarrito**: Eliminación de items
- **VaciarCarrito**: Limpieza completa
- **ObtenerTotalCarrito**: Cálculo de totales
- **ObtenerCantidadItems**: Suma de cantidades

### 3. OrdenServiceTests (11 tests)
- **CrearOrden**: Proceso completo de compra
- **ObtenerOrdenPorId**: Búsqueda de órdenes
- **ObtenerOrdenesPorUsuario**: Historial de usuario
- **ActualizarEstado**: Cambio de estados

### 4. PrestamoServiceTests (14 tests)
- **CrearPrestamo**: Creación de préstamos
- **DevolverPrestamo**: Devolución de libros
- **ObtenerPorId**: Búsqueda de préstamos
- **ObtenerTodos**: Listado completo
- **ObtenerPrestamosActivos**: Préstamos vigentes

## Total: 61 Tests Unitarios

## Ejecutar los Tests

### Desde Visual Studio
1. Abrir el Test Explorer (Test > Test Explorer)
2. Click en "Run All" para ejecutar todos los tests
3. Ver resultados en tiempo real

### Desde línea de comandos
```bash
cd PrestaLibros.Tests
dotnet test
```

### Ver resultados detallados
```bash
dotnet test --logger "console;verbosity=detailed"
```

### Ver cobertura de código
```bash
dotnet test /p:CollectCoverage=true
```

### Ejecutar tests específicos
```bash
# Ejecutar solo tests de LibroService
dotnet test --filter "FullyQualifiedName~LibroServiceTests"

# Ejecutar solo tests de CarritoService
dotnet test --filter "FullyQualifiedName~CarritoServiceTests"

# Ejecutar solo tests de OrdenService
dotnet test --filter "FullyQualifiedName~OrdenServiceTests"

# Ejecutar solo tests de PrestamoService
dotnet test --filter "FullyQualifiedName~PrestamoServiceTests"
```

## Tecnologías Utilizadas
- **xUnit**: Framework de testing
- **Moq**: Librería para crear mocks (versión 4.20.72)
- **coverlet**: Herramienta de cobertura de código

## Patrón AAA
Todos los tests siguen el patrón AAA:
- **Arrange**: Preparación de datos y mocks
- **Act**: Ejecución del método a testear
- **Assert**: Verificación de resultados

## Convenciones de Nombres
- Formato: `MetodoATestear_Escenario_ResultadoEsperado`
- Ejemplos:
  - `Agregar_LibroValido_DebeAgregarCorrectamente`
  - `Prestar_LibroYaPrestado_DebeLanzarExcepcion`
  - `ObtenerTotalCarrito_DebeCalcularCorrectamente`

## Mocks Utilizados
Cada clase de test utiliza mocks de los repositorios necesarios:
- `Mock<ILibroRepository>`
- `Mock<ICarritoRepository>`
- `Mock<IOrdenRepository>`
- `Mock<IPrestamoRepository>`

## Cobertura de Tests
Los tests cubren:
- ✅ Casos exitosos (happy path)
- ✅ Validaciones de entrada
- ✅ Manejo de excepciones
- ✅ Casos límite (edge cases)
- ✅ Cálculos y lógica de negocio
- ✅ Interacciones con repositorios

## Estructura del Proyecto
```
PrestaLibros.Tests/
├── LibroServiceTests.cs       (21 tests)
├── CarritoServiceTests.cs     (15 tests)
├── OrdenServiceTests.cs       (11 tests)
├── PrestamoServiceTests.cs    (14 tests)
├── PrestaLibros.Tests.csproj
└── README_TESTS.md
```

## Dependencias del Proyecto
```xml
<PackageReference Include="Moq" Version="4.20.72" />
<PackageReference Include="xunit" Version="2.9.3" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
```

## Referencias de Proyectos
- PrestaLibros.Services
- PrestaLibros.Entidades
- PrestaLibros.Data

## Notas Importantes
- Todos los tests son independientes entre sí
- No se requiere base de datos para ejecutar los tests
- Los mocks simulan el comportamiento de los repositorios
- Los tests se ejecutan en memoria y son muy rápidos
- Cada test verifica un único comportamiento específico

## Próximos Pasos
Para expandir la cobertura de tests, considera agregar:
- Tests para AutorService y GeneroService
- Tests de integración con base de datos en memoria
- Tests para los Controllers (MVC y API)
- Tests de validación de ViewModels
