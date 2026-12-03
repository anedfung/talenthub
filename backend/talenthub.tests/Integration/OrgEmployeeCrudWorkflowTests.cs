using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using talenthub.DTOs;
using Xunit;
using Xunit.Abstractions;

namespace TalentHub.Api.Tests.Integration;

public class OrgEmployeeCrudWorkflowTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public OrgEmployeeCrudWorkflowTests(WebApplicationFactory<Program> factory, ITestOutputHelper output)
    {
        _client = factory.CreateClient();
        _output = output;
    }

    [Fact]
    public async Task OrgEmployeeCrudWorkflow()
    {
        var createDto = new OrgEmployeeSaveDto
        {
            FirstName = "Test",
        };

        var createResponse = await _client.PostAsJsonAsync("/api/orgemployees", createDto);

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await createResponse.Content.ReadFromJsonAsync<OrgEmployeeDto>();

        var updateDto = new OrgEmployeeSaveDto
        {
            FirstName = "Test Modified",
        };

        var updateResponse = await _client.PutAsJsonAsync($"/api/orgemployees/{created!.Id}", updateDto);

        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = await updateResponse.Content.ReadFromJsonAsync<OrgEmployeeDto>();

        updated!.FirstName.Should().Be("Test Modified");
    }
}
