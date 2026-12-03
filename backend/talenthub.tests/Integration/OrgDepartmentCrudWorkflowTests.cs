using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using talenthub.DTOs;
using Xunit;
using Xunit.Abstractions;

namespace TalentHub.Api.Tests.Integration;

public class OrgDepartmentCrudWorkflowTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public OrgDepartmentCrudWorkflowTests(WebApplicationFactory<Program> factory, ITestOutputHelper output)
    {
        _client = factory.CreateClient();
        _output = output;
    }

    [Fact]
    public async Task OrgDepartmentCrudWorkflow()
    {
        var createDto = new OrgDepartmentSaveDto
        {
            DepartmentName = "Test",
      DepartmentDescription = "Test OrgDepartment",
        };

        var createResponse = await _client.PostAsJsonAsync("/api/orgdepartments", createDto);

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await createResponse.Content.ReadFromJsonAsync<OrgDepartmentDto>();

        var updateDto = new OrgDepartmentSaveDto
        {
            DepartmentName = "Test Modified",
      DepartmentDescription = "Test OrgDepartment Modified",
        };

        var updateResponse = await _client.PutAsJsonAsync($"/api/orgdepartments/{created!.Id}", updateDto);

        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = await updateResponse.Content.ReadFromJsonAsync<OrgDepartmentDto>();

        updated!.DepartmentName.Should().Be("Test Modified");
    updated!.DepartmentDescription.Should().Be("Test OrgDepartment Modified");
    }
}
