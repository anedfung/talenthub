using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using talenthub.DTOs;
using Xunit;
using Xunit.Abstractions;

namespace TalentHub.Api.Tests.Integration;

public class SkillCrudWorkflowTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public SkillCrudWorkflowTests(WebApplicationFactory<Program> factory, ITestOutputHelper output)
    {
        _client = factory.CreateClient();
        _output = output;
    }

    [Fact]
    public async Task SkillCrudWorkflow()
    {
        var createDto = new SkillSaveDto
        {
            SkillName = "Test",
      SkillDescription = "Test Skill",
        };

        var createResponse = await _client.PostAsJsonAsync("/api/skills", createDto);

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await createResponse.Content.ReadFromJsonAsync<SkillDto>();

        var updateDto = new SkillSaveDto
        {
            SkillName = "Test Modified",
      SkillDescription = "Test Skill Modified",
        };

        var updateResponse = await _client.PutAsJsonAsync($"/api/skills/{created!.Id}", updateDto);

        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = await updateResponse.Content.ReadFromJsonAsync<SkillDto>();

        updated!.SkillName.Should().Be("Test Modified");
    updated!.SkillDescription.Should().Be("Test Skill Modified");
    }
}
