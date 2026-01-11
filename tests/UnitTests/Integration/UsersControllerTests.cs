// using System.Net;
// using System.Net.Http.Json;
// using System.Text.Json;
// using FluentAssertions;
// using top.carservices.Application.Users.Commands.CreateUser;

// namespace top.carservices.UnitTests.Integration;

// public class UsersControllerTests : IClassFixture<CustomWebApplicationFactory>
// {
//     private readonly HttpClient _client;
//     private readonly JsonSerializerOptions _jsonOptions;

//     public UsersControllerTests(CustomWebApplicationFactory factory)
//     {
//         _client = factory.CreateClient();
//         _jsonOptions = new JsonSerializerOptions
//         {
//             PropertyNameCaseInsensitive = true
//         };
//     }

//     [Fact]
//     public async Task CreateUser_WithValidData_ReturnsCreated()
//     {
//         // Arrange
//         var command = new CreateUserCommand("test@example.com", "Test User");

//         // Act
//         var response = await _client.PostAsJsonAsync("/api/users", command);

//         // Assert
//         response.StatusCode.Should().Be(HttpStatusCode.Created);
        
//         var content = await response.Content.ReadAsStringAsync();
//         var userId = JsonSerializer.Deserialize<Guid>(content, _jsonOptions);
//         userId.Should().NotBeEmpty();
//     }

//     [Fact]
//     public async Task CreateUser_WithInvalidEmail_ReturnsBadRequest()
//     {
//         // Arrange
//         var command = new CreateUserCommand("invalid-email", "Test User");

//         // Act
//         var response = await _client.PostAsJsonAsync("/api/users", command);

//         // Assert
//         response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
//         var content = await response.Content.ReadAsStringAsync();
//         content.Should().Contain("ValidationFailed");
//         content.Should().Contain("Email");
//     }

//     [Fact]
//     public async Task CreateUser_WithEmptyName_ReturnsBadRequest()
//     {
//         // Arrange
//         var command = new CreateUserCommand("test@example.com", "");

//         // Act
//         var response = await _client.PostAsJsonAsync("/api/users", command);

//         // Assert
//         response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
//         var content = await response.Content.ReadAsStringAsync();
//         content.Should().Contain("ValidationFailed");
//         content.Should().Contain("Name");
//     }

//     [Fact]
//     public async Task CreateUser_WithLongEmail_ReturnsBadRequest()
//     {
//         // Arrange
//         var longEmail = new string('a', 250) + "@test.com";
//         var command = new CreateUserCommand(longEmail, "Test User");

//         // Act
//         var response = await _client.PostAsJsonAsync("/api/users", command);

//         // Assert
//         response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
//     }

//     [Fact]
//     public async Task GetUserById_ReturnsOk()
//     {
//         // Arrange
//         var userId = Guid.NewGuid();

//         // Act
//         var response = await _client.GetAsync($"/api/users/{userId}");

//         // Assert
//         response.StatusCode.Should().Be(HttpStatusCode.OK);
//     }
// }
