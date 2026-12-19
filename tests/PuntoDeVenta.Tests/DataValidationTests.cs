using PuntoDeVenta.Data;
using Xunit;

namespace PuntoDeVenta.Tests;

public class DataValidationTests
{
    [Theory]
    [InlineData("")]
    [InlineData("usuarios")]
    [InlineData("usuarios; DROP TABLE clientes")]
    public void FolioService_RejectsUnknownTable(string table)
    {
        Assert.Throws<ArgumentException>(() => FolioService.Siguiente(table));
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -5)]
    public void DeudorService_RejectsInvalidArguments(int codigoCliente, decimal cantidad)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DeudorService.RegistrarCargo(codigoCliente, cantidad));
    }
}
