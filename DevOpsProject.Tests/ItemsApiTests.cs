using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DevOpsProject.Tests;

public class ItemsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ItemsApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    // Cada teste usa um client novo, e a factory cria a API do zero para cada classe.
    // Por isso os testes criam seus próprios itens e não dependem de ordem.

    [Fact]
    public async Task Post_ComNomeValido_RetornaCreated()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/items", new { name = "Tarefa 1" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Post_SemNome_RetornaBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/items", new { name = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Items_RetornaOkComListaContendoItemCriado()
    {
        var client = _factory.CreateClient();
        await client.PostAsJsonAsync("/items", new { name = "Item da listagem" });

        var response = await client.GetAsync("/items");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Item da listagem", body);
    }

    [Fact]
    public async Task Get_IdInexistente_RetornaNotFound()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/items/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ItemExistente_RetornaNoContentEDepoisNotFound()
    {
        var client = _factory.CreateClient();
        var created = await client.PostAsJsonAsync("/items", new { name = "Item para remover" });
        var location = created.Headers.Location!.ToString();

        var deleteResponse = await client.DeleteAsync(location);
        var getAfterDelete = await client.GetAsync(location);

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);
    }
}