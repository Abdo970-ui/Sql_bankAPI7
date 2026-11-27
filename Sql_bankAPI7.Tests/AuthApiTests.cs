using Microsoft.Extensions.DependencyInjection;
using Sql_bankAPI7.Data;
using Sql_bankAPI7.Models;
using System.Net;
using System.Net.Http.Json;

namespace Sql_bankAPI7.Tests;

public class AuthApiTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public AuthApiTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task GetUsers_EmptyDatabase_ReturnsOkWithEmptyList()
    {
        var response = await _client.GetAsync("/api/auth/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var users = await response.Content.ReadFromJsonAsync<List<UserDto>>();
        Assert.NotNull(users);
        Assert.Empty(users);
    }
    [Fact]
    public void Factory_UsesSqliteNotSqlServer()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        Assert.Equal("Microsoft.EntityFrameworkCore.Sqlite", db.Database.ProviderName);
    }
    private void SeedUser(string username, string password)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        db.Users.Add(new User { Username = username, Password = password });
        db.SaveChanges();
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOk()
    {
        // Arrange
        SeedUser("ali", "secret123");

        // Act
        var response = await _client.PostAsync(
            "/api/auth/login?username=ali&password=secret123", null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        // Arrange
        SeedUser("ali", "secret123");

        // Act
        var response = await _client.PostAsync(
            "/api/auth/login?username=ali&password=wrong", null);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    [Fact]
    public async Task Register_NewUser_SavesUserInDatabase()
    {
        // Act: نسجّل يوزر جديد عن طريق الـ API
        var response = await _client.PostAsync(
            $"/api/auth/register?username={Uri.EscapeDataString("testuser")}" +
            $"&password={Uri.EscapeDataString("Test@123")}", null);

        // Assert 1: الرد نجح
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Assert 2: اليوزر اتحفظ فعلاً في الداتابيز
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var saved = db.Users.SingleOrDefault(u => u.Username == "testuser");

        Assert.NotNull(saved);
        Assert.Equal("Test@123", saved.Password);
    }
}

public record UserDto(int Id, string Username, string Password);