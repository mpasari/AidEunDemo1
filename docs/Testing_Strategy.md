# Enterprise AI Assistant Testing Strategy

## Overview
This document outlines the comprehensive testing strategy for the Enterprise AI Assistant system, covering unit testing, integration testing, performance testing, and testing best practices.

## Testing Pyramid

```
                    /\
                   /  \
                  / E2E \
                 /________\
                /          \
               / Integration \
              /______________\
             /                \
            /     Unit Tests   \
           /____________________\
```

- **Unit Tests**: 70% - Fast, isolated, test individual components
- **Integration Tests**: 20% - Test component interactions
- **End-to-End Tests**: 10% - Test complete user workflows

---

## 1. Unit Testing

### Framework and Tools
- **Framework**: xUnit 2.6+
- **Mocking**: Moq 4.20+
- **Assertions**: FluentAssertions 6.12+
- **Coverage**: Coverlet.Collector

### Test Structure

```csharp
[Fact]
public void MethodName_Scenario_ExpectedBehavior()
{
    // Arrange
    var dependencies = CreateMockDependencies();
    var service = new Service(dependencies);
    var input = CreateTestInput();

    // Act
    var result = service.Method(input);

    // Assert
    result.Should().NotBeNull();
    result.Property.Should().Be(expectedValue);
}
```

### Test Categories

#### 1.1 Service Layer Tests
```csharp
public class IntentServiceTests
{
    [Fact]
    public async Task ClassifyIntent_WithWebSearchInput_ShouldReturnWebSearchIntent()
    {
        // Arrange
        var mockCache = new Mock<ICacheService>();
        var mockLogger = new Mock<ILogger<IntentService>>();
        var service = new IntentService(mockCache.Object, mockLogger.Object);
        
        var request = new IntentClassificationRequest
        {
            UserInput = "Search for latest AI news",
            UserId = "test-user",
            TenantId = "test-tenant"
        };

        // Act
        var result = await service.ClassifyIntentAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Intent.Should().Be("WebSearch");
        result.Confidence.Should().BeGreaterThan(0.8);
    }

    [Theory]
    [InlineData("Search for weather", "WebSearch")]
    [InlineData("Analyze this document", "DocumentAnalysis")]
    [InlineData("Call the API", "ToolCalling")]
    public async Task ClassifyIntent_WithVariousInputs_ShouldReturnCorrectIntent(string input, string expectedIntent)
    {
        // Arrange
        var service = CreateIntentService();
        var request = new IntentClassificationRequest
        {
            UserInput = input,
            UserId = "test-user",
            TenantId = "test-tenant"
        };

        // Act
        var result = await service.ClassifyIntentAsync(request);

        // Assert
        result.Intent.Should().Be(expectedIntent);
    }

    [Fact]
    public async Task ClassifyIntent_WithCachedResult_ShouldReturnFromCache()
    {
        // Arrange
        var mockCache = new Mock<ICacheService>();
        var cachedResult = new IntentResult { Intent = "WebSearch", Confidence = 0.9 };
        mockCache.Setup(x => x.GetAsync<IntentResult>(It.IsAny<string>()))
                .ReturnsAsync(cachedResult);

        var service = new IntentService(mockCache.Object, Mock.Of<ILogger<IntentService>>());
        var request = new IntentClassificationRequest
        {
            UserInput = "Search for news",
            UserId = "test-user",
            TenantId = "test-tenant"
        };

        // Act
        var result = await service.ClassifyIntentAsync(request);

        // Assert
        result.Should().BeEquivalentTo(cachedResult);
        mockCache.Verify(x => x.GetAsync<IntentResult>(It.IsAny<string>()), Times.Once);
    }
}
```

#### 1.2 Controller Tests
```csharp
public class AIControllerTests
{
    [Fact]
    public async Task ProcessInput_WithValidRequest_ShouldReturnSuccessResponse()
    {
        // Arrange
        var mockService = new Mock<IAIOrchestratorService>();
        var mockLogger = new Mock<ILogger<AIController>>();
        
        var expectedResponse = new ProcessInputResponse
        {
            ExecutionId = Guid.NewGuid().ToString(),
            Status = "InProgress"
        };
        
        mockService.Setup(x => x.ProcessInputAsync(It.IsAny<ProcessInputRequest>()))
                  .ReturnsAsync(expectedResponse);

        var controller = new AIController(mockService.Object, mockLogger.Object);
        var request = new ProcessInputRequest
        {
            UserInput = "What's the weather like?",
            UserId = "test-user",
            TenantId = "test-tenant"
        };

        // Act
        var result = await controller.ProcessInput(request);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ProcessInputResponse>().Subject;
        response.Should().BeEquivalentTo(expectedResponse);
    }

    [Fact]
    public async Task ProcessInput_WithInvalidRequest_ShouldReturnBadRequest()
    {
        // Arrange
        var controller = new AIController(Mock.Of<IAIOrchestratorService>(), Mock.Of<ILogger<AIController>>());
        controller.ModelState.AddModelError("UserInput", "UserInput is required");

        var request = new ProcessInputRequest();

        // Act
        var result = await controller.ProcessInput(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }
}
```

#### 1.3 Model Validation Tests
```csharp
public class ProcessInputRequestValidationTests
{
    [Fact]
    public void ProcessInputRequest_WithValidData_ShouldPassValidation()
    {
        // Arrange
        var request = new ProcessInputRequest
        {
            UserInput = "Test input",
            UserId = Guid.NewGuid().ToString(),
            TenantId = Guid.NewGuid().ToString()
        };

        var validationContext = new ValidationContext(request);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(request, validationContext, validationResults, true);

        // Assert
        isValid.Should().BeTrue();
        validationResults.Should().BeEmpty();
    }

    [Theory]
    [InlineData("", "UserInput")]
    [InlineData(null, "UserInput")]
    [InlineData("", "UserId")]
    [InlineData("", "TenantId")]
    public void ProcessInputRequest_WithInvalidData_ShouldFailValidation(string value, string propertyName)
    {
        // Arrange
        var request = new ProcessInputRequest();
        var property = typeof(ProcessInputRequest).GetProperty(propertyName);
        property?.SetValue(request, value);

        var validationContext = new ValidationContext(request);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(request, validationContext, validationResults, true);

        // Assert
        isValid.Should().BeFalse();
        validationResults.Should().ContainSingle();
        validationResults[0].MemberNames.Should().Contain(propertyName);
    }
}
```

---

## 2. Integration Testing

### Framework and Tools
- **Framework**: xUnit with WebApplicationFactory
- **Database**: SQL Server LocalDB or Testcontainers
- **Cache**: Redis Testcontainers
- **HTTP Client**: TestServer

### Test Structure

```csharp
public class AIServiceIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AIServiceIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace real services with test doubles
                services.AddScoped<IAuthService, MockAuthService>();
                services.AddScoped<IDatabaseService, TestDatabaseService>();
            });
        });
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task ProcessInput_CompleteWorkflow_ShouldSucceed()
    {
        // Arrange
        var request = new ProcessInputRequest
        {
            UserInput = "What's the weather like in New York?",
            UserId = "test-user",
            TenantId = "test-tenant"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/ai/process", request);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<ProcessInputResponse>();
        result.Should().NotBeNull();
        result.ExecutionId.Should().NotBeEmpty();
    }
}
```

### Database Integration Tests

```csharp
public class DatabaseIntegrationTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public DatabaseIntegrationTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreateUser_ShouldPersistToDatabase()
    {
        // Arrange
        var context = _fixture.CreateContext();
        var user = new User
        {
            Username = "testuser",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };

        // Act
        context.Users.Add(user);
        await context.SaveChangesAsync();

        // Assert
        var savedUser = await context.Users.FirstOrDefaultAsync(u => u.Username == "testuser");
        savedUser.Should().NotBeNull();
        savedUser.Email.Should().Be("test@example.com");
    }
}

public class TestDatabaseFixture : IDisposable
{
    private readonly SqlServerContainer _container;
    private readonly string _connectionString;

    public TestDatabaseFixture()
    {
        _container = new SqlServerBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword("YourStrong@Passw0rd")
            .WithEnvironment("ACCEPT_EULA", "Y")
            .Build();

        _container.StartAsync().Wait();
        _connectionString = _container.GetConnectionString();
    }

    public DbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(_connectionString)
            .Options;

        return new ApplicationDbContext(options);
    }

    public void Dispose()
    {
        _container?.DisposeAsync().AsTask().Wait();
    }
}
```

---

## 3. Performance Testing

### Framework and Tools
- **Framework**: BenchmarkDotNet
- **Profiling**: dotnet-trace, dotnet-counters
- **Load Testing**: NBomber, Artillery

### Benchmark Tests

```csharp
[MemoryDiagnoser]
[SimpleJob]
public class AIServiceBenchmarks
{
    private IIntentService _intentService = null!;
    private ServiceProvider _serviceProvider = null!;

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddScoped<IIntentService, IntentService>();
        services.AddScoped<ICacheService, MemoryCacheService>();
        services.AddLogging(builder => builder.AddConsole());
        
        _serviceProvider = services.BuildServiceProvider();
        _intentService = _serviceProvider.GetRequiredService<IIntentService>();
    }

    [Benchmark]
    public async Task IntentClassification_WebSearch()
    {
        var request = new IntentClassificationRequest
        {
            UserInput = "Search for latest AI news",
            UserId = "benchmark-user",
            TenantId = "benchmark-tenant"
        };

        await _intentService.ClassifyIntentAsync(request);
    }

    [Benchmark]
    public async Task IntentClassification_WithCaching()
    {
        var request = new IntentClassificationRequest
        {
            UserInput = "Search for weather",
            UserId = "cache-test-user",
            TenantId = "cache-test-tenant"
        };

        // First call - populate cache
        await _intentService.ClassifyIntentAsync(request);
        
        // Second call - use cache
        await _intentService.ClassifyIntentAsync(request);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _serviceProvider?.Dispose();
    }
}
```

### Load Testing

```csharp
public class AIServiceLoadTests
{
    [Fact]
    public async Task ProcessInput_ConcurrentRequests_ShouldHandleLoad()
    {
        // Arrange
        var client = CreateTestClient();
        var requests = Enumerable.Range(0, 100).Select(i => new ProcessInputRequest
        {
            UserInput = $"Test request {i}",
            UserId = $"user-{i}",
            TenantId = "test-tenant"
        }).ToList();

        // Act
        var tasks = requests.Select(request => client.PostAsJsonAsync("/api/ai/process", request));
        var responses = await Task.WhenAll(tasks);

        // Assert
        responses.Should().AllSatisfy(r => r.Should().BeSuccessful());
        responses.Count(r => r.IsSuccessStatusCode).Should().Be(100);
    }
}
```

---

## 4. Security Testing

### Authentication Tests

```csharp
public class AuthenticationTests
{
    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ShouldReturnUnauthorized()
    {
        // Arrange
        var client = CreateTestClient();

        // Act
        var response = await client.GetAsync("/api/ai/providers");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithInvalidToken_ShouldReturnUnauthorized()
    {
        // Arrange
        var client = CreateTestClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid-token");

        // Act
        var response = await client.GetAsync("/api/ai/providers");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithValidToken_ShouldReturnSuccess()
    {
        // Arrange
        var client = CreateTestClient();
        var token = await GetValidToken(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync("/api/ai/providers");

        // Assert
        response.Should().BeSuccessful();
    }
}
```

### Authorization Tests

```csharp
public class AuthorizationTests
{
    [Fact]
    public async Task AdminEndpoint_WithUserRole_ShouldReturnForbidden()
    {
        // Arrange
        var client = CreateTestClient();
        var token = await GetTokenForRole(client, "NormalUser");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.PostAsync("/api/admin/prompts", new StringContent("{}"));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task AdminEndpoint_WithAdminRole_ShouldReturnSuccess()
    {
        // Arrange
        var client = CreateTestClient();
        var token = await GetTokenForRole(client, "SystemAdministrator");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.PostAsync("/api/admin/prompts", new StringContent("{}"));

        // Assert
        response.Should().BeSuccessful();
    }
}
```

---

## 5. API Testing

### Contract Testing

```csharp
public class APIContractTests
{
    [Fact]
    public void ProcessInputResponse_ShouldMatchSchema()
    {
        // Arrange
        var response = new ProcessInputResponse
        {
            ExecutionId = Guid.NewGuid().ToString(),
            Status = "InProgress",
            Intent = new IntentResult
            {
                Type = "ToolCalling",
                Confidence = 0.95
            }
        };

        // Act & Assert
        response.Should().MatchSchema<ProcessInputResponse>();
    }

    [Fact]
    public void APIEndpoints_ShouldHaveCorrectHttpMethods()
    {
        // Arrange
        var assembly = typeof(Program).Assembly;
        var controllers = assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(ControllerBase)));

        // Act & Assert
        foreach (var controller in controllers)
        {
            var methods = controller.GetMethods()
                .Where(m => m.GetCustomAttribute<HttpMethodAttribute>() != null);

            foreach (var method in methods)
            {
                var httpMethod = method.GetCustomAttribute<HttpMethodAttribute>();
                httpMethod.Should().NotBeNull();
            }
        }
    }
}
```

---

## 6. Test Data Management

### Test Data Factories

```csharp
public static class TestDataFactory
{
    public static ProcessInputRequest CreateProcessInputRequest(
        string userInput = "Test input",
        string userId = null,
        string tenantId = null)
    {
        return new ProcessInputRequest
        {
            UserInput = userInput,
            UserId = userId ?? Guid.NewGuid().ToString(),
            TenantId = tenantId ?? Guid.NewGuid().ToString(),
            Context = new Dictionary<string, object>
            {
                ["sessionId"] = Guid.NewGuid().ToString(),
                ["userRole"] = "NormalUser"
            }
        };
    }

    public static User CreateUser(
        string username = "testuser",
        string email = "test@example.com",
        string role = "NormalUser")
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            FirstName = "Test",
            LastName = "User",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static IntentResult CreateIntentResult(
        string intent = "WebSearch",
        double confidence = 0.9)
    {
        return new IntentResult
        {
            Intent = intent,
            Confidence = confidence,
            Entities = new List<string> { "test", "entity" },
            Timestamp = DateTime.UtcNow
        };
    }
}
```

### Test Data Cleanup

```csharp
public class TestDataCleanup : IAsyncDisposable
{
    private readonly List<object> _entitiesToCleanup = new();
    private readonly DbContext _context;

    public TestDataCleanup(DbContext context)
    {
        _context = context;
    }

    public void TrackForCleanup<T>(T entity) where T : class
    {
        _entitiesToCleanup.Add(entity);
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var entity in _entitiesToCleanup)
        {
            _context.Remove(entity);
        }
        
        await _context.SaveChangesAsync();
    }
}
```

---

## 7. Test Configuration

### Test Settings

```json
{
  "TestSettings": {
    "Database": {
      "ConnectionString": "Server=(localdb)\\mssqllocaldb;Database=AssistantDemo_Test;Trusted_Connection=true;MultipleActiveResultSets=true"
    },
    "Cache": {
      "ConnectionString": "localhost:6379"
    },
    "Logging": {
      "LogLevel": {
        "Default": "Warning",
        "AssistantDemo": "Information"
      }
    }
  }
}
```

### Test Environment Setup

```csharp
public class TestStartup
{
    public void ConfigureServices(IServiceCollection services)
    {
        // Add test-specific services
        services.AddScoped<IAuthService, MockAuthService>();
        services.AddScoped<IDatabaseService, TestDatabaseService>();
        services.AddScoped<ICacheService, TestCacheService>();
        
        // Add real services for integration testing
        services.AddScoped<IIntentService, IntentService>();
        services.AddScoped<IPlanService, PlanService>();
        services.AddScoped<IAIRouterService, AIRouterService>();
    }
}
```

---

## 8. Continuous Testing

### CI/CD Pipeline Integration

```yaml
# .github/workflows/test.yml
name: Test

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 9.0.x
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore
    
    - name: Run unit tests
      run: dotnet test tests/AssistantDemo.UnitTests --no-build --verbosity normal
    
    - name: Run integration tests
      run: dotnet test tests/AssistantDemo.IntegrationTests --no-build --verbosity normal
    
    - name: Run performance tests
      run: dotnet test tests/AssistantDemo.PerformanceTests --no-build --verbosity normal
    
    - name: Generate coverage report
      run: dotnet test --collect:"XPlat Code Coverage"
    
    - name: Upload coverage to Codecov
      uses: codecov/codecov-action@v3
      with:
        file: ./TestResults/**/coverage.cobertura.xml
```

### Test Reporting

```csharp
public class TestReporter
{
    public async Task GenerateReportAsync(string outputPath)
    {
        var report = new TestReport
        {
            GeneratedAt = DateTime.UtcNow,
            TotalTests = 0,
            PassedTests = 0,
            FailedTests = 0,
            SkippedTests = 0,
            Coverage = 0.0
        };

        // Generate HTML report
        var htmlReport = GenerateHtmlReport(report);
        await File.WriteAllTextAsync(Path.Combine(outputPath, "test-report.html"), htmlReport);

        // Generate JSON report
        var jsonReport = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(Path.Combine(outputPath, "test-report.json"), jsonReport);
    }
}
```

---

## 9. Testing Best Practices

### General Guidelines

1. **Test Naming**: Use descriptive names that explain the scenario and expected outcome
2. **Arrange-Act-Assert**: Follow the AAA pattern for test structure
3. **Single Responsibility**: Each test should verify one specific behavior
4. **Test Isolation**: Tests should not depend on each other
5. **Fast Execution**: Unit tests should run in milliseconds
6. **Deterministic**: Tests should produce the same results every time

### Mock Usage Guidelines

1. **Mock External Dependencies**: Database, external APIs, file system
2. **Don't Mock Everything**: Internal business logic should be tested with real implementations
3. **Verify Interactions**: Use `Verify()` to ensure mocks are called as expected
4. **Use Test Doubles Appropriately**: Stubs for data, mocks for behavior verification

### Performance Testing Guidelines

1. **Baseline Measurements**: Establish performance baselines before optimization
2. **Realistic Scenarios**: Test with realistic data volumes and user patterns
3. **Resource Monitoring**: Monitor CPU, memory, and I/O during tests
4. **Regression Detection**: Fail builds if performance degrades beyond thresholds

---

## 10. Test Maintenance

### Regular Tasks

1. **Update Test Data**: Keep test data current with schema changes
2. **Review Test Coverage**: Ensure new features have adequate test coverage
3. **Refactor Tests**: Remove duplication and improve test readability
4. **Update Dependencies**: Keep testing frameworks and tools updated

### Monitoring Test Health

```csharp
public class TestHealthMonitor
{
    public async Task<TestHealthReport> AnalyzeTestHealthAsync()
    {
        var report = new TestHealthReport
        {
            TotalTests = 0,
            FlakyTests = 0,
            SlowTests = 0,
            Coverage = 0.0,
            LastRun = DateTime.UtcNow
        };

        // Analyze test results and generate health report
        return report;
    }
}
```

---

## Support and Resources

- **Testing Documentation**: [https://docs.assistantdemo.com/testing](https://docs.assistantdemo.com/testing)
- **xUnit Documentation**: [https://xunit.net/](https://xunit.net/)
- **BenchmarkDotNet**: [https://benchmarkdotnet.org/](https://benchmarkdotnet.org/)
- **Testcontainers**: [https://testcontainers.com/](https://testcontainers.com/)
- **Community**: [https://community.assistantdemo.com](https://community.assistantdemo.com)
