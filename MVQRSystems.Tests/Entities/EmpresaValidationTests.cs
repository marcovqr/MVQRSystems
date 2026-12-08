
using System.ComponentModel.DataAnnotations;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Tests.Entities;

/// <summary>
/// Contiene las pruebas unitarias de las validaciones
/// definidas para la entidad Empresa.
/// </summary>
public class EmpresaValidationTests
{
    /// <summary>
    /// Comprueba si una empresa cumple todas las validaciones
    /// de sus propiedades.
    /// </summary>
    private static bool EsValida(Empresa empresa)
    {
        var resultados = new List<ValidationResult>();
        var contexto = new ValidationContext(empresa);

        return Validator.TryValidateObject(
            empresa,
            contexto,
            resultados,
            validateAllProperties: true);
    }

    [Fact]
    public void NombreComercial_Vacio_DebeSerInvalido()
    {
        var empresa = new Empresa
        {
            NombreComercial = ""
        };

        Assert.False(EsValida(empresa));
    }

    [Fact]
    public void NombreComercial_Correcto_DebeSerValido()
    {
        var empresa = new Empresa
        {
            NombreComercial = "Empresa de Prueba"
        };

        Assert.True(EsValida(empresa));
    }

    [Fact]
    public void Correo_Incorrecto_DebeSerInvalido()
    {
        var empresa = new Empresa
        {
            NombreComercial = "Empresa de Prueba",
            Correo = "correo-invalido"
        };

        Assert.False(EsValida(empresa));
    }

    [Fact]
    public void Correo_Vacio_DebeSerValido()
    {
        var empresa = new Empresa
        {
            NombreComercial = "Empresa de Prueba",
            Correo = null
        };

        Assert.True(EsValida(empresa));
    }

    [Fact]
    public void ColorPrimario_HexadecimalCorrecto_DebeSerValido()
    {
        var empresa = new Empresa
        {
            NombreComercial = "Empresa de Prueba",
            ColorPrimario = "#FFFFFF"
        };

        Assert.True(EsValida(empresa));
    }

    [Fact]
    public void ColorPrimario_SinNumeral_DebeSerInvalido()
    {
        var empresa = new Empresa
        {
            NombreComercial = "Empresa de Prueba",
            ColorPrimario = "FFFFFF"
        };

        Assert.False(EsValida(empresa));
    }

    [Fact]
    public void SitioWeb_Incorrecto_DebeSerInvalido()
    {
        var empresa = new Empresa
        {
            NombreComercial = "Empresa de Prueba",
            SitioWeb = "esto-no-es-url"
        };

        Assert.False(EsValida(empresa));
    }

    [Fact]
    public void Notas_ConMasDe1000Caracteres_DebeSerInvalido()
    {
        var empresa = new Empresa
        {
            NombreComercial = "Empresa de Prueba",
            Notas = new string('A', 1001)
        };

        Assert.False(EsValida(empresa));
    }
}
