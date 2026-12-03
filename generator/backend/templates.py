CONTROLLER_TEMPLATE = """using Microsoft.AspNetCore.Mvc;
using talenthub.DTOs;
using talenthub.Models;
using talenthub.Services;

namespace talenthub.Controllers;

[Route("api/{entity_lower}s")]
public class {entity}Controller : GenericCrudController<{entity}, {entity}Dto, {entity}SaveDto>
{{
    public {entity}Controller(IService<{entity}, {entity}Dto, {entity}SaveDto> service)
        : base(service)
    {{
    }}
}}
"""

DTO_TEMPLATE = """using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class {entity}Dto
{{
    {fields}
}}
"""

SAVE_DTO_TEMPLATE = """using System.ComponentModel.DataAnnotations;

namespace talenthub.DTOs;

public class {entity}SaveDto
{{
    {fields}
}}
"""

MAPPER_TEMPLATE = """using talenthub.DTOs;
using talenthub.Models;

namespace talenthub.Mappers;

public class {entity}Mapper : IMapper<{entity}, {entity}Dto, {entity}SaveDto>
{{
    public {entity} toEntity({entity}Dto dto)
    {{
        return new {entity}
        {{
            {dto_to_entity_assignments}
        }};
    }}

    public {entity} toEntity({entity}SaveDto dto)
    {{
        return new {entity}
        {{
            {save_to_entity_assignments}
        }};
    }}

    public {entity} toEntity({entity}SaveDto dto, {entity} entity)
    {{
        {update_assignments}

        return entity;
    }}

    public {entity}Dto toDto({entity} entity)
    {{
        return new {entity}Dto
        {{
            {entity_to_dto_assignments}
        }};
    }}
}}
"""

TEST_TEMPLATE = """using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using talenthub.DTOs;
using Xunit;
using Xunit.Abstractions;

namespace TalentHub.Api.Tests.Integration;

public class {entity}CrudWorkflowTests : IClassFixture<WebApplicationFactory<Program>>
{{
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public {entity}CrudWorkflowTests(WebApplicationFactory<Program> factory, ITestOutputHelper output)
    {{
        _client = factory.CreateClient();
        _output = output;
    }}

    [Fact]
    public async Task {entity}CrudWorkflow()
    {{
        var createDto = new {entity}SaveDto
        {{
            {create_values}
        }};

        var createResponse = await _client.PostAsJsonAsync("/api/{entity_lower}s", createDto);

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await createResponse.Content.ReadFromJsonAsync<{entity}Dto>();

        var updateDto = new {entity}SaveDto
        {{
            {update_values}
        }};

        var updateResponse = await _client.PutAsJsonAsync($"/api/{entity_lower}s/{{created!.Id}}", updateDto);

        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = await updateResponse.Content.ReadFromJsonAsync<{entity}Dto>();

        {assertions}
    }}
}}
"""