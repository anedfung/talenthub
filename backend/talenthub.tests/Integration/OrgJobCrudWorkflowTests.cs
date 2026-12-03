using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using talenthub.DTOs;
using Xunit;
using Xunit.Abstractions;

namespace TalentHub.Api.Tests.Integration;

public class OrgJobCrudWorkflowTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public OrgJobCrudWorkflowTests(WebApplicationFactory<Program> factory, ITestOutputHelper output)
    {
        _client = factory.CreateClient();
        _output = output;
    }

    [Fact]
    public async Task OrgJobCrudWorkflow()
    {
        var createDto = new OrgJobSaveDto
        {
            JobName = "Test",
      JobDescription = "Test OrgJob",
        };

        var createResponse = await _client.PostAsJsonAsync("/api/orgjobs", createDto);

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await createResponse.Content.ReadFromJsonAsync<OrgJobDto>();

        var updateDto = new OrgJobSaveDto
        {
            JobName = "Test Modified",
      JobDescription = "Test OrgJob Modified",
        };

        var updateResponse = await _client.PutAsJsonAsync($"/api/orgjobs/{created!.Id}", updateDto);

        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = await updateResponse.Content.ReadFromJsonAsync<OrgJobDto>();

        updated!.JobName.Should().Be("Test Modified");
    updated!.JobDescription.Should().Be("Test OrgJob Modified");
    }
}
