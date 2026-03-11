using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace LastLink.Anticipation.IntegrationTests.Controllers;

public class AnticipationsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public AnticipationsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };
    }

    [Fact]
    public async Task Post_CreateAnticipation_ReturnsCreatedWithCorrectValues()
    {
        var request = new
        {
            creator_id = Guid.NewGuid(),
            valor_solicitado = 1000m,
            data_solicitacao = DateTime.UtcNow
        };

        var response = await _client.PostAsJsonAsync("/api/v1/anticipations", request, _jsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("valor_solicitado").GetDecimal().Should().Be(1000m);
        body.GetProperty("taxa").GetDecimal().Should().Be(50m);
        body.GetProperty("valor_liquido").GetDecimal().Should().Be(950m);
        body.GetProperty("status").GetString().Should().Be("pendente");
    }

    [Fact]
    public async Task Post_DuplicatePending_ReturnsConflictProblemDetails()
    {
        var creatorId = Guid.NewGuid();
        var request = new
        {
            creator_id = creatorId,
            valor_solicitado = 500m,
            data_solicitacao = DateTime.UtcNow
        };

        await _client.PostAsJsonAsync("/api/v1/anticipations", request, _jsonOptions);
        var response = await _client.PostAsJsonAsync("/api/v1/anticipations", request, _jsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("title").GetString().Should().Be("Conflict");
        body.GetProperty("status").GetInt32().Should().Be(409);
        body.GetProperty("detail").GetString().Should().NotBeNullOrWhiteSpace();
        body.GetProperty("type").GetString().Should().Contain("rfc7231");
    }

    [Fact]
    public async Task Post_WithValueBelowMinimum_ReturnsBadRequestProblemDetails()
    {
        var request = new
        {
            creator_id = Guid.NewGuid(),
            valor_solicitado = 50m,
            data_solicitacao = DateTime.UtcNow
        };

        var response = await _client.PostAsJsonAsync("/api/v1/anticipations", request, _jsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("title").GetString().Should().Be("Validation Error");
        body.GetProperty("status").GetInt32().Should().Be(400);
        body.GetProperty("detail").GetString().Should().NotBeNullOrWhiteSpace();
        body.GetProperty("type").GetString().Should().Contain("rfc7231");
    }

    [Fact]
    public async Task Patch_Approve_PendingRequest_ReturnsOk()
    {
        var createReq = new
        {
            creator_id = Guid.NewGuid(),
            valor_solicitado = 500m,
            data_solicitacao = DateTime.UtcNow
        };
        var createResp = await _client.PostAsJsonAsync("/api/v1/anticipations", createReq, _jsonOptions);
        var created = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetGuid();

        var response = await _client.PatchAsync($"/api/v1/anticipations/{id}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetString().Should().Be("aprovada");
    }

    [Fact]
    public async Task Patch_Reject_PendingRequest_ReturnsOk()
    {
        var createReq = new
        {
            creator_id = Guid.NewGuid(),
            valor_solicitado = 500m,
            data_solicitacao = DateTime.UtcNow
        };
        var createResp = await _client.PostAsJsonAsync("/api/v1/anticipations", createReq, _jsonOptions);
        var created = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetGuid();

        var response = await _client.PatchAsync($"/api/v1/anticipations/{id}/reject", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetString().Should().Be("recusada");
    }

    [Fact]
    public async Task Patch_Approve_NonExistent_ReturnsNotFoundProblemDetails()
    {
        var response = await _client.PatchAsync($"/api/v1/anticipations/{Guid.NewGuid()}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("title").GetString().Should().Be("Not Found");
        body.GetProperty("status").GetInt32().Should().Be(404);
        body.GetProperty("detail").GetString().Should().NotBeNullOrWhiteSpace();
        body.GetProperty("type").GetString().Should().Contain("rfc7231");
    }

    [Fact]
    public async Task Patch_Approve_AlreadyApproved_ReturnsUnprocessableEntityProblemDetails()
    {
        var createReq = new
        {
            creator_id = Guid.NewGuid(),
            valor_solicitado = 500m,
            data_solicitacao = DateTime.UtcNow
        };
        var createResp = await _client.PostAsJsonAsync("/api/v1/anticipations", createReq, _jsonOptions);
        var created = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetGuid();

        await _client.PatchAsync($"/api/v1/anticipations/{id}/approve", null);
        var response = await _client.PatchAsync($"/api/v1/anticipations/{id}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("title").GetString().Should().Be("Domain Rule Violation");
        body.GetProperty("status").GetInt32().Should().Be(422);
        body.GetProperty("detail").GetString().Should().NotBeNullOrWhiteSpace();
        body.GetProperty("type").GetString().Should().Contain("rfc4918");
    }

    [Fact]
    public async Task Get_ByCreator_ReturnsPagedResultForCreator()
    {
        var creatorId = Guid.NewGuid();
        var request = new
        {
            creator_id = creatorId,
            valor_solicitado = 500m,
            data_solicitacao = DateTime.UtcNow
        };
        await _client.PostAsJsonAsync("/api/v1/anticipations", request, _jsonOptions);

        var response = await _client.GetAsync($"/api/v1/anticipations?creator_id={creatorId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("items").GetArrayLength().Should().Be(1);
        body.GetProperty("page").GetInt32().Should().Be(1);
        body.GetProperty("page_size").GetInt32().Should().Be(10);
        body.GetProperty("total_count").GetInt32().Should().Be(1);
        body.GetProperty("has_next_page").GetBoolean().Should().BeFalse();
    }

    [Fact]
    public async Task Get_ByCreator_EmptyForUnknownCreator()
    {
        var response = await _client.GetAsync($"/api/v1/anticipations?creator_id={Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("items").GetArrayLength().Should().Be(0);
        body.GetProperty("total_count").GetInt32().Should().Be(0);
    }

    [Fact]
    public async Task Get_ByCreator_RespectsPageSizeParameter()
    {
        var creatorId = Guid.NewGuid();

        // Criar 3 solicitacoes (aprovando entre elas para permitir novas)
        for (var i = 0; i < 3; i++)
        {
            var req = new { creator_id = creatorId, valor_solicitado = 500m, data_solicitacao = DateTime.UtcNow };
            var resp = await _client.PostAsJsonAsync("/api/v1/anticipations", req, _jsonOptions);
            var created = await resp.Content.ReadFromJsonAsync<JsonElement>();
            var id = created.GetProperty("id").GetGuid();
            await _client.PatchAsync($"/api/v1/anticipations/{id}/approve", null);
        }

        // Buscar pagina 1 com page_size=2
        var response = await _client.GetAsync($"/api/v1/anticipations?creator_id={creatorId}&page=1&page_size=2");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("items").GetArrayLength().Should().Be(2);
        body.GetProperty("total_count").GetInt32().Should().Be(3);
        body.GetProperty("total_pages").GetInt32().Should().Be(2);
        body.GetProperty("has_next_page").GetBoolean().Should().BeTrue();

        // Buscar pagina 2
        var response2 = await _client.GetAsync($"/api/v1/anticipations?creator_id={creatorId}&page=2&page_size=2");
        var body2 = await response2.Content.ReadFromJsonAsync<JsonElement>();
        body2.GetProperty("items").GetArrayLength().Should().Be(1);
        body2.GetProperty("has_next_page").GetBoolean().Should().BeFalse();
        body2.GetProperty("has_previous_page").GetBoolean().Should().BeTrue();
    }

    [Fact]
    public async Task Get_Simulate_ReturnsCorrectCalculation()
    {
        var response = await _client.GetAsync("/api/v1/anticipations/simulate?valor_solicitado=2000");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("taxa").GetDecimal().Should().Be(100m);
        body.GetProperty("valor_liquido").GetDecimal().Should().Be(1900m);
    }

    [Fact]
    public async Task Get_Simulate_WithInvalidValue_ReturnsBadRequestProblemDetails()
    {
        var response = await _client.GetAsync("/api/v1/anticipations/simulate?valor_solicitado=50");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("title").GetString().Should().Be("Validation Error");
        body.GetProperty("status").GetInt32().Should().Be(400);
        body.GetProperty("detail").GetString().Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Post_AfterApproval_CreatorCanCreateNewRequest()
    {
        var creatorId = Guid.NewGuid();
        var request = new
        {
            creator_id = creatorId,
            valor_solicitado = 500m,
            data_solicitacao = DateTime.UtcNow
        };

        // Create first request
        var createResp = await _client.PostAsJsonAsync("/api/v1/anticipations", request, _jsonOptions);
        var created = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetGuid();

        // Approve it
        await _client.PatchAsync($"/api/v1/anticipations/{id}/approve", null);

        // Should be able to create another one
        var response = await _client.PostAsJsonAsync("/api/v1/anticipations", request, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
