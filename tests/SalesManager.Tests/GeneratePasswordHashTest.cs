using Xunit;
using Xunit.Abstractions;

namespace SalesManager.Tests;

public class GeneratePasswordHashTest
{
    private readonly ITestOutputHelper _output;

    public GeneratePasswordHashTest(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void GenerateHashFor123()
    {
        string password = "123";
        
        // Gerar novo hash
        string newHash = BCrypt.Net.BCrypt.HashPassword(password);
        _output.WriteLine("=================================");
        _output.WriteLine($"HASH CORRETO PARA SENHA '123':");
        _output.WriteLine(newHash);
        _output.WriteLine("=================================");
        _output.WriteLine("");
        
        // Testar o hash existente
        string existingHash = "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy";
        bool existingIsValid = BCrypt.Net.BCrypt.Verify(password, existingHash);
        _output.WriteLine($"Hash atual no banco funciona para '123'? {existingIsValid}");
        _output.WriteLine("");
        
        // Testar o novo hash
        bool newIsValid = BCrypt.Net.BCrypt.Verify(password, newHash);
        _output.WriteLine($"Novo hash funciona? {newIsValid}");
        _output.WriteLine("");
        
        _output.WriteLine("=== SQL PARA ATUALIZAR NO BANCO ===");
        _output.WriteLine($"UPDATE Users SET PasswordHash = '{newHash}' WHERE Username = 'darleidhein';");
        _output.WriteLine("=================================");
        
        Assert.True(newIsValid);
    }
}


