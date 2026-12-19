using System.Security.Cryptography;
using PuntoDeVenta.Security;
using Xunit;

namespace PuntoDeVenta.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_ThenVerify_WorksAndUsesRandomSalt()
    {
        const string password = "Clave-Segura-2026";

        string first = PasswordHasher.Hash(password);
        string second = PasswordHasher.Hash(password);

        Assert.NotEqual(first, second);
        Assert.StartsWith("PBKDF2-SHA256$600000$", first);
        Assert.True(PasswordHasher.Verify(password, first));
        Assert.True(PasswordHasher.Verify(password, second));
        Assert.False(PasswordHasher.Verify("otra-clave", first));
        Assert.False(PasswordHasher.Verify(password, second[..^4] + "AAAA"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("texto-plano")]
    [InlineData("PBKDF2-SHA256$600000$no-es-base64$tampoco")]
    [InlineData(
        "PBKDF2-SHA256$1000$AAAAAAAAAAAAAAAAAAAAAA==$" +
        "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [InlineData("PBKDF2-SHA256$600000$AAAA$AAAA")]
    [InlineData(
        "OTRO$600000$jzwqcbbZTgWhx/II1OazmQ==$" +
        "VFPKZOUaRUmiuZ+XY+64kfdEo7bJzE6MemD+DceifZM=")]
    public void Verify_MalformedOrWeakHash_ReturnsFalse(string storedHash)
    {
        Assert.False(PasswordHasher.Verify("Clave-Segura-2026", storedHash));
    }

    [Fact]
    public void Hash_NullPassword_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => PasswordHasher.Hash(null!));
    }

    [Fact]
    public void Verify_SchemaSeedHash_MatchesDocumentedDemoPassword()
    {
        const string seedHash =
            "PBKDF2-SHA256$600000$jzwqcbbZTgWhx/II1OazmQ==$" +
            "VFPKZOUaRUmiuZ+XY+64kfdEo7bJzE6MemD+DceifZM=";

        Assert.True(PasswordHasher.Verify("admin123", seedHash));
        Assert.False(PasswordHasher.Verify("admin", seedHash));
    }
}
