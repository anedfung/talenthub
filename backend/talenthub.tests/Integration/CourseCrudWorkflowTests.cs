using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using talenthub.DTOs;
using Xunit;
using Xunit.Abstractions;

namespace TalentHub.Api.Tests.Integration;

public class CourseCrudWorkflowTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public CourseCrudWorkflowTests(
        WebApplicationFactory<Program> factory,
        ITestOutputHelper output)
    {
        _client = factory.CreateClient();
        _output = output;
    }

    [Fact]
    public async Task CourseCrudWorkflow()
    {
        _output.WriteLine("STEP 1 - GET ALL ROWS");

        var getAllBeforeResponse =
            await _client.GetAsync("/api/courses");

        getAllBeforeResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var coursesBefore =
            await getAllBeforeResponse.Content
                .ReadFromJsonAsync<List<CourseDto>>();

        _output.WriteLine(
            JsonSerializer.Serialize(
                coursesBefore,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));

        _output.WriteLine("STEP 2 - CREATE ROW");

        var createDto = new CourseSaveDto
        {
            CourseName = "Test",
            CourseDescription = "Test Course",
            DurationMinutes = 30
        };

        var createResponse =
            await _client.PostAsJsonAsync(
                "/api/courses",
                createDto);

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdCourse =
            await createResponse.Content
                .ReadFromJsonAsync<CourseDto>();

        createdCourse.Should().NotBeNull();

        _output.WriteLine(
            JsonSerializer.Serialize(
                createdCourse,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));

        var courseId = createdCourse!.Id;

        _output.WriteLine("STEP 3 - GET CREATED ROW");

        var getCreatedResponse =
            await _client.GetAsync(
                $"/api/courses/{courseId}");

        getCreatedResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var createdCourseFromApi =
            await getCreatedResponse.Content
                .ReadFromJsonAsync<CourseDto>();

        _output.WriteLine(
            JsonSerializer.Serialize(
                createdCourseFromApi,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));

        _output.WriteLine("STEP 4 - UPDATE ROW");

        var updateDto = new CourseSaveDto
        {
            CourseName = "Test Modified",
            CourseDescription = "Test Course Modified",
            DurationMinutes = 120
        };

        var updateResponse =
            await _client.PutAsJsonAsync(
                $"/api/courses/{courseId}",
                updateDto);

        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedCourse =
            await updateResponse.Content
                .ReadFromJsonAsync<CourseDto>();

        updatedCourse.Should().NotBeNull();

        _output.WriteLine(
            JsonSerializer.Serialize(
                updatedCourse,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));

        _output.WriteLine("STEP 5 - GET UPDATED ROW");

        var getUpdatedResponse =
            await _client.GetAsync(
                $"/api/courses/{courseId}");

        getUpdatedResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedCourseFromApi =
            await getUpdatedResponse.Content
                .ReadFromJsonAsync<CourseDto>();

        updatedCourseFromApi.Should().NotBeNull();

        updatedCourseFromApi!.CourseName.Should()
            .Be("Test Modified");

        updatedCourseFromApi.CourseDescription.Should()
            .Be("Test Course Modified");

        updatedCourseFromApi.DurationMinutes.Should()
            .Be(120);

        _output.WriteLine(
            JsonSerializer.Serialize(
                updatedCourseFromApi,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));

        _output.WriteLine("STEP 6 - DELETE ROW");

        var deleteResponse =
            await _client.DeleteAsync(
                $"/api/courses/{courseId}");

        deleteResponse.StatusCode.Should()
            .Be(HttpStatusCode.NoContent);

        _output.WriteLine(
            $"Course {courseId} deleted successfully.");

        _output.WriteLine("STEP 7 - GET ALL ROWS");

        var getAllAfterResponse =
            await _client.GetAsync("/api/courses");

        getAllAfterResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var coursesAfter =
            await getAllAfterResponse.Content
                .ReadFromJsonAsync<List<CourseDto>>();

        _output.WriteLine(
            JsonSerializer.Serialize(
                coursesAfter,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));
    }
}