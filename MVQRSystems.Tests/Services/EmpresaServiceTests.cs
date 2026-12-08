
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.Empresas;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Persistence;
using MVQRSystems.Infrastructure.Services;
using Xunit;

namespace MVQRSystems.Tests.Services;

/// <summary>
/// Contiene las pruebas unitarias del servicio EmpresaService.
/// </summary>
public class EmpresaServiceTests
{
    /// <summary>
    /// Verifica que el registro inicial guarde correctamente
    /// la empresa y su configuración regional.
    /// </summary>
    [Fact]
    public async Task RegistrarEmpresaInicialAsync_DatosValidos_RegistraEmpresaYConfiguracion()
    {
        // Configura una base de datos temporal para la prueba.
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        await using var context = new ApplicationDbContext(options);

        var service = new EmpresaService(context);

        // Prepara los datos de entrada.
        var solicitud = CrearSolicitudValida();

        // Ejecuta el registro.
        int empresaId = await service.RegistrarEmpresaInicialAsync(solicitud);

        // Consulta los registros guardados.
        var empresaGuardada = await context.Empresas
            .Include(e => e.ConfiguracionRegional)
            .FirstOrDefaultAsync(e => e.Id == empresaId);

        // Comprueba los resultados.
        Assert.True(empresaId > 0);
        Assert.NotNull(empresaGuardada);
        Assert.Equal("Empresa de Prueba", empresaGuardada.NombreComercial);
        Assert.NotNull(empresaGuardada.ConfiguracionRegional);
        Assert.Equal("US", empresaGuardada.ConfiguracionRegional.CodigoPais);
        Assert.Equal("USD", empresaGuardada.ConfiguracionRegional.CodigoMoneda);
    }

    /// <summary>
    /// Verifica que no se permita registrar una segunda empresa.
    /// </summary>
    [Fact]
    public async Task RegistrarEmpresaInicialAsync_EmpresaExistente_RechazaRegistro()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        await using var context = new ApplicationDbContext(options);

        // Registra previamente una empresa.
        context.Empresas.Add(new Empresa
        {
            NombreComercial = "Empresa Existente"
        });

        await context.SaveChangesAsync();

        var service = new EmpresaService(context);

        // Comprueba que el segundo registro sea rechazado.
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegistrarEmpresaInicialAsync(CrearSolicitudValida()));
    }

    /// <summary>
    /// Construye una solicitud válida para las pruebas.
    /// </summary>
    private static EmpresaRegistroInicialDto CrearSolicitudValida()
    {
        return new EmpresaRegistroInicialDto
        {
            Empresa = new()
            {
                NombreComercial = "Empresa de Prueba",
                RazonSocial = "Empresa de Prueba LLC",
                Direccion = "Manhattan, New York",
                Correo = "prueba@empresa.com"
            },
            ConfiguracionRegional = new()
            {
                Pais = "United States",
                CodigoPais = "US",
                Moneda = "US Dollar",
                CodigoMoneda = "USD",
                SimboloMoneda = "$",
                Idioma = "en",
                FormatoFecha = "MM/dd/yyyy",
                ZonaHoraria = "America/New_York",
                CodigoTelefonico = "+1"
            }
        };
    }
}
