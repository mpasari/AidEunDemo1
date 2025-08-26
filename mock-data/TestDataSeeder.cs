using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Enums;
using AssistantDemo.AI.Models;
using AssistantDemo.AI.Interfaces;
using AssistantDemo.Workflow.Interfaces;
using AssistantDemo.Prompts.Interfaces;
using AssistantDemo.Knowledge.Interfaces;
using AssistantDemo.Tools.Interfaces;
using AssistantDemo.Auth.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.MockData;

public class TestDataSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TestDataSeeder> _logger;

    public TestDataSeeder(IServiceProvider serviceProvider, ILogger<TestDataSeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task SeedAllDataAsync()
    {
        _logger.LogInformation("Starting test data seeding...");

        try
        {
            await SeedUsersAndRolesAsync();
            await SeedTenantsAsync();
            await SeedSystemPromptsAsync();
            await SeedMCPToolsAsync();
            await SeedKnowledgeStoresAsync();
            await SeedWorkflowsAsync();
            await SeedConversationsAsync();
            await SeedEnvironmentsAsync();

            _logger.LogInformation("Test data seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during test data seeding");
            throw;
        }
    }

    private async Task SeedUsersAndRolesAsync()
    {
        _logger.LogInformation("Seeding users and roles...");

        var users = new List<User>
        {
            new User
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Username = "systemadmin",
                Email = "admin@assistantdemo.com",
                FirstName = "System",
                LastName = "Administrator",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Username = "tenantadmin1",
                Email = "tenant1@assistantdemo.com",
                FirstName = "Tenant",
                LastName = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Username = "normaluser1",
                Email = "user1@assistantdemo.com",
                FirstName = "Normal",
                LastName = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow
            }
        };

        var roles = new List<Role>
        {
            new Role
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "System Administrator",
                Description = "Full system access and control",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Name = "Tenant Administrator",
                Description = "Tenant-level administration",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                Name = "Normal User",
                Description = "Standard user access",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        _logger.LogInformation("Seeded {UserCount} users and {RoleCount} roles", users.Count, roles.Count);
    }

    private async Task SeedTenantsAsync()
    {
        _logger.LogInformation("Seeding tenants...");

        var tenants = new List<Tenant>
        {
            new Tenant
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Demo Corporation",
                Description = "Main demonstration tenant",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Settings = new Dictionary<string, object>
                {
                    ["maxUsers"] = 100,
                    ["maxStorageGB"] = 1000,
                    ["aiFeatures"] = true,
                    ["advancedAnalytics"] = true
                }
            },
            new Tenant
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Test Company",
                Description = "Testing and development tenant",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Settings = new Dictionary<string, object>
                {
                    ["maxUsers"] = 50,
                    ["maxStorageGB"] = 500,
                    ["aiFeatures"] = true,
                    ["advancedAnalytics"] = false
                }
            }
        };

        _logger.LogInformation("Seeded {TenantCount} tenants", tenants.Count);
    }

    private async Task SeedSystemPromptsAsync()
    {
        _logger.LogInformation("Seeding system prompts...");

        var prompts = new List<SystemPrompt>
        {
            new SystemPrompt
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Intent Classification v1.0",
                Description = "Primary prompt for classifying user intent",
                Content = @"You are an AI assistant that helps classify user intent. 
                Analyze the user's input and determine if they want to:
                1. Search the web
                2. Analyze documents
                3. Execute tools/APIs
                4. Get information from knowledge base
                5. A combination of the above
                
                Respond with the intent type and confidence level.",
                Version = "1.0.0",
                IsActive = true,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Parse("11111111-1111-1111-1111-111111111111")
            },
            new SystemPrompt
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Plan Generation v1.0",
                Description = "Prompt for generating execution plans",
                Content = @"You are an AI assistant that creates execution plans.
                Based on the user's intent and input, create a detailed plan with:
                1. Clear steps to achieve the goal
                2. Required tools and resources
                3. Expected outcomes
                4. Potential challenges and solutions
                
                Make the plan actionable and measurable.",
                Version = "1.0.0",
                IsActive = true,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Parse("11111111-1111-1111-1111-111111111111")
            },
            new SystemPrompt
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Response Evaluation v1.0",
                Description = "Prompt for evaluating response quality",
                Content = @"You are an AI assistant that evaluates response quality.
                Assess the response based on:
                1. Accuracy and relevance
                2. Completeness
                3. Clarity and readability
                4. Actionability
                
                Provide a score from 1-10 and specific feedback.",
                Version = "1.0.0",
                IsActive = true,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Parse("11111111-1111-1111-1111-111111111111")
            }
        };

        _logger.LogInformation("Seeded {PromptCount} system prompts", prompts.Count);
    }

    private async Task SeedMCPToolsAsync()
    {
        _logger.LogInformation("Seeding MCP tools...");

        var mcpTools = new List<MCPTool>
        {
            new MCPTool
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Weather Tool",
                Description = "Get current weather information for any location",
                ToolType = ToolType.MCP,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Configuration = new Dictionary<string, object>
                {
                    ["endpoint"] = "mcp://weather-tool",
                    ["functions"] = new[] { "getCurrentWeather", "getForecast" },
                    ["rateLimit"] = "100/hour"
                }
            },
            new MCPTool
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Database Query Tool",
                Description = "Execute SQL queries against configured databases",
                ToolType = ToolType.MCP,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Configuration = new Dictionary<string, object>
                {
                    ["endpoint"] = "mcp://database-tool",
                    ["functions"] = new[] { "executeQuery", "getSchema", "listTables" },
                    ["maxQueryTime"] = "30s"
                }
            },
            new MCPTool
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "File Processing Tool",
                Description = "Process and analyze various file formats",
                ToolType = ToolType.MCP,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Configuration = new Dictionary<string, object>
                {
                    ["endpoint"] = "mcp://file-tool",
                    ["functions"] = new[] { "extractText", "analyzeContent", "convertFormat" },
                    ["supportedFormats"] = new[] { "PDF", "DOCX", "TXT", "CSV" }
                }
            }
        };

        _logger.LogInformation("Seeded {ToolCount} MCP tools", mcpTools.Count);
    }

    private async Task SeedKnowledgeStoresAsync()
    {
        _logger.LogInformation("Seeding knowledge stores...");

        var knowledgeStores = new List<KnowledgeStore>
        {
            new KnowledgeStore
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Company Documentation",
                Description = "Internal company policies and procedures",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Settings = new Dictionary<string, object>
                {
                    ["vectorDimension"] = 1536,
                    ["similarityThreshold"] = 0.8,
                    ["maxResults"] = 10
                }
            },
            new KnowledgeStore
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Technical Knowledge Base",
                Description = "Technical documentation and guides",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Settings = new Dictionary<string, object>
                {
                    ["vectorDimension"] = 1536,
                    ["similarityThreshold"] = 0.85,
                    ["maxResults"] = 15
                }
            }
        };

        _logger.LogInformation("Seeded {StoreCount} knowledge stores", knowledgeStores.Count);
    }

    private async Task SeedWorkflowsAsync()
    {
        _logger.LogInformation("Seeding workflows...");

        var workflows = new List<Workflow>
        {
            new Workflow
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Document Analysis Workflow",
                Description = "Standard workflow for analyzing documents",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                WorkflowType = WorkflowType.Sequential,
                Steps = new List<WorkflowStep>
                {
                    new WorkflowStep
                    {
                        Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                        Name = "Upload Document",
                        Description = "User uploads document for analysis",
                        StepType = StepType.HumanInput,
                        Order = 1,
                        IsRequired = true
                    },
                    new WorkflowStep
                    {
                        Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                        Name = "Extract Text",
                        Description = "Extract text content from document",
                        StepType = StepType.ToolExecution,
                        Order = 2,
                        IsRequired = true,
                        ToolId = Guid.Parse("33333333-3333-3333-3333-333333333333")
                    },
                    new WorkflowStep
                    {
                        Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                        Name = "Analyze Content",
                        Description = "AI analysis of extracted content",
                        StepType = StepType.AIProcessing,
                        Order = 3,
                        IsRequired = true
                    }
                }
            }
        };

        _logger.LogInformation("Seeded {WorkflowCount} workflows", workflows.Count);
    }

    private async Task SeedConversationsAsync()
    {
        _logger.LogInformation("Seeding conversations...");

        var conversations = new List<Conversation>
        {
            new Conversation
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Title = "Weather Query Session",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                LastActivityAt = DateTime.UtcNow,
                Messages = new List<ConversationMessage>
                {
                    new ConversationMessage
                    {
                        Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                        Content = "What's the weather like in New York?",
                        MessageType = MessageType.User,
                        Timestamp = DateTime.UtcNow.AddMinutes(-5),
                        SenderId = Guid.Parse("33333333-3333-3333-3333-333333333333")
                    },
                    new ConversationMessage
                    {
                        Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                        Content = "Let me check the current weather in New York for you.",
                        MessageType = MessageType.Assistant,
                        Timestamp = DateTime.UtcNow.AddMinutes(-4),
                        SenderId = Guid.Empty
                    }
                }
            }
        };

        _logger.LogInformation("Seeded {ConversationCount} conversations", conversations.Count);
    }

    private async Task SeedEnvironmentsAsync()
    {
        _logger.LogInformation("Seeding environments...");

        var environments = new List<Environment>
        {
            new Environment
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Development",
                Description = "Development environment for testing",
                EnvironmentType = EnvironmentType.Development,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Settings = new Dictionary<string, object>
                {
                    ["logLevel"] = "Debug",
                    ["enableDebugMode"] = true,
                    ["mockExternalServices"] = true
                }
            },
            new Environment
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Staging",
                Description = "Staging environment for pre-production testing",
                EnvironmentType = EnvironmentType.Staging,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Settings = new Dictionary<string, object>
                {
                    ["logLevel"] = "Information",
                    ["enableDebugMode"] = false,
                    ["mockExternalServices"] = false
                }
            },
            new Environment
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Production",
                Description = "Production environment",
                EnvironmentType = EnvironmentType.Production,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Settings = new Dictionary<string, object>
                {
                    ["logLevel"] = "Warning",
                    ["enableDebugMode"] = false,
                    ["mockExternalServices"] = false
                }
            }
        };

        _logger.LogInformation("Seeded {EnvironmentCount} environments", environments.Count);
    }
}
