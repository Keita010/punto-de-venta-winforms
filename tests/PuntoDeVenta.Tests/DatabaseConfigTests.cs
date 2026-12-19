using MySqlConnector;
using PuntoDeVenta.Database;
using Xunit;

namespace PuntoDeVenta.Tests;

public class DatabaseConfigTests : IDisposable
{
    private static readonly string[] Variables =
    {
        "POS_DB_HOST", "POS_DB_PORT", "POS_DB_USER", "POS_DB_PASSWORD", "POS_DB_NAME"
    };

    private readonly Dictionary<string, string?> _original = new();

    public DatabaseConfigTests()
    {
        foreach (string name in Variables)
        {
            _original[name] = Environment.GetEnvironmentVariable(name);
            Environment.SetEnvironmentVariable(name, null);
        }
    }

    public void Dispose()
    {
        foreach (string name in Variables)
        {
            Environment.SetEnvironmentVariable(name, _original[name]);
        }
    }

    [Fact]
    public void Defaults_AreSafeLocalValues()
    {
        Assert.Equal("127.0.0.1", DatabaseConfig.Host);
        Assert.Equal(3306u, DatabaseConfig.Port);
        Assert.Equal("pos_user", DatabaseConfig.User);
        Assert.Equal(string.Empty, DatabaseConfig.Password);
        Assert.Equal("bdpymes", DatabaseConfig.Database);
    }

    [Fact]
    public void EnvironmentVariables_OverrideConfiguration()
    {
        Environment.SetEnvironmentVariable("POS_DB_HOST", "db.interno");
        Environment.SetEnvironmentVariable("POS_DB_PORT", "3307");
        Environment.SetEnvironmentVariable("POS_DB_USER", "pos");
        Environment.SetEnvironmentVariable("POS_DB_PASSWORD", "secreto");
        Environment.SetEnvironmentVariable("POS_DB_NAME", "ventas");

        var builder = new MySqlConnectionStringBuilder(DatabaseConfig.ConnectionString);

        Assert.Equal("db.interno", builder.Server);
        Assert.Equal(3307u, builder.Port);
        Assert.Equal("pos", builder.UserID);
        Assert.Equal("secreto", builder.Password);
        Assert.Equal("ventas", builder.Database);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("65536")]
    [InlineData("-1")]
    public void InvalidPort_FallsBackToDefault(string value)
    {
        Environment.SetEnvironmentVariable("POS_DB_PORT", value);

        Assert.Equal(3306u, DatabaseConfig.Port);
    }
}
