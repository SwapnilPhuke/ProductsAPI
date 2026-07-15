using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using ProductsAPI.Application.DTOs.Auth;
using ProductsAPI.Application.DTOs.Common;
using Xunit;

namespace ProductsAPI.API.Tests.Integration;

/// <summary>
/// Integration tests using WebApplicationFactory — validates the full HTTP pipeline
/// (routing, middleware, validation, auth) without a real database.
/// </summary>
public class AuthIntegrationTests : IClassFixture<ProductsApiFactory>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(ProductsApiFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task Register_WithValidPayload_Returns201()
    {
        var request = new RegisterRequestDto
        {
            Email = $"user_{Guid.NewGuid():N}@test.com",
            Password = "Test@12345",
            FirstName = "John",
            LastName = "Doe"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<ApiResponseDto<AuthResponseDto>>();
        body!.Success.Should().BeTrue();
        body.Data!.AccessToken.Should().NotBeNullOrEmpty();
        body.Data.RefreshToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_WithInvalidEmail_Returns422()
    {
        var request = new RegisterRequestDto
        {
            Email = "not-an-email",
            Password = "Test@12345",
            FirstName = "John",
            LastName = "Doe"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Login_WithWrongCredentials_Returns401()
    {
        var request = new LoginRequestDto
        {
            Email = "nobody@test.com",
            Password = "WrongPass@1"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Products_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/v1/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task RegisterThenLogin_ThenGetProducts_Returns200()
    {
        // Register
        var email = $"e2e_{Guid.NewGuid():N}@test.com";
        var registerReq = new RegisterRequestDto
        {
            Email = email,
            Password = "Test@12345",
            FirstName = "E2E",
            LastName = "User"
        };
        var regResp = await _client.PostAsJsonAsync("/api/v1/auth/register", registerReq);
        regResp.EnsureSuccessStatusCode();

        var tokens = (await regResp.Content.ReadFromJsonAsync<ApiResponseDto<AuthResponseDto>>())!.Data!;

        // Use token
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        var productsResp = await _client.GetAsync("/api/v1/products");

        productsResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
