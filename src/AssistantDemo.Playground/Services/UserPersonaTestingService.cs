using Microsoft.Extensions.Logging;
using AssistantDemo.AI.Interfaces;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.AI.Models;
using System.Text.Json;

namespace AssistantDemo.Playground.Services;

/// <summary>
/// Service for testing the AI assistant with realistic user personas and scenarios
/// </summary>
public class UserPersonaTestingService : IUserPersonaTestingService
{
    private readonly ILogger<UserPersonaTestingService> _logger;
    private readonly ISemanticKernelOrchestrator _aiOrchestrator;
    private readonly IConversationService _conversationService;
    private readonly IToolService _toolService;
    private readonly IKnowledgeService _knowledgeService;

    public UserPersonaTestingService(
        ILogger<UserPersonaTestingService> logger,
        ISemanticKernelOrchestrator aiOrchestrator,
        IConversationService conversationService,
        IToolService toolService,
        IKnowledgeService knowledgeService)
    {
        _logger = logger;
        _aiOrchestrator = aiOrchestrator;
        _conversationService = conversationService;
        _toolService = toolService;
        _knowledgeService = knowledgeService;
    }

    /// <summary>
    /// Get all available user personas for testing
    /// </summary>
    public async Task<List<UserPersona>> GetAvailablePersonasAsync()
    {
        return new List<UserPersona>
        {
            // Healthcare Industry
            new UserPersona
            {
                Id = "healthcare-physician",
                Name = "Dr. Sarah Chen",
                Role = "Physician",
                Industry = "Healthcare",
                Organization = "Metro General Hospital",
                Experience = "15 years",
                TechnicalLevel = "Intermediate",
                CommonTasks = new List<string>
                {
                    "Patient diagnosis assistance",
                    "Medical research queries",
                    "Treatment plan recommendations",
                    "Medical literature search",
                    "Clinical decision support"
                },
                Goals = "Improve patient care quality and stay updated with latest medical research",
                PainPoints = new List<string>
                {
                    "Limited time for research",
                    "Information overload",
                    "Need for evidence-based decisions",
                    "Complex case analysis"
                }
            },

            // Financial Services
            new UserPersona
            {
                Id = "finance-analyst",
                Name = "Michael Rodriguez",
                Role = "Financial Analyst",
                Industry = "Financial Services",
                Organization = "Global Capital Partners",
                Experience = "8 years",
                TechnicalLevel = "Advanced",
                CommonTasks = new List<string>
                {
                    "Market analysis",
                    "Risk assessment",
                    "Financial modeling",
                    "Regulatory compliance",
                    "Investment research"
                },
                Goals = "Make data-driven investment decisions and ensure regulatory compliance",
                PainPoints = new List<string>
                {
                    "Complex data analysis",
                    "Regulatory changes",
                    "Market volatility",
                    "Time-sensitive decisions"
                }
            },

            // Technology/Software Development
            new UserPersona
            {
                Id = "tech-developer",
                Name = "Alex Thompson",
                Role = "Senior Software Developer",
                Industry = "Technology",
                Organization = "InnovateTech Solutions",
                Experience = "12 years",
                TechnicalLevel = "Expert",
                CommonTasks = new List<string>
                {
                    "Code review and optimization",
                    "System architecture design",
                    "API integration",
                    "Performance optimization",
                    "Technical documentation"
                },
                Goals = "Build scalable, maintainable software and mentor junior developers",
                PainPoints = new List<string>
                {
                    "Legacy code maintenance",
                    "Performance bottlenecks",
                    "Integration complexity",
                    "Documentation gaps"
                }
            },

            // Legal Services
            new UserPersona
            {
                Id = "legal-attorney",
                Name = "Jennifer Williams",
                Role = "Corporate Attorney",
                Industry = "Legal Services",
                Organization = "Lawson & Associates",
                Experience = "10 years",
                TechnicalLevel = "Intermediate",
                CommonTasks = new List<string>
                {
                    "Contract review",
                    "Legal research",
                    "Regulatory compliance",
                    "Case analysis",
                    "Document preparation"
                },
                Goals = "Provide accurate legal advice and ensure client compliance",
                PainPoints = new List<string>
                {
                    "Complex regulations",
                    "Time-consuming research",
                    "Document review",
                    "Compliance tracking"
                }
            },

            // Manufacturing/Operations
            new UserPersona
            {
                Id = "manufacturing-manager",
                Name = "Robert Kim",
                Role = "Operations Manager",
                Industry = "Manufacturing",
                Organization = "Precision Manufacturing Co.",
                Experience = "20 years",
                TechnicalLevel = "Intermediate",
                CommonTasks = new List<string>
                {
                    "Production planning",
                    "Quality control",
                    "Supply chain management",
                    "Process optimization",
                    "Team management"
                },
                Goals = "Improve operational efficiency and product quality",
                PainPoints = new List<string>
                {
                    "Supply chain disruptions",
                    "Quality issues",
                    "Production delays",
                    "Resource optimization"
                }
            },

            // Education
            new UserPersona
            {
                Id = "education-professor",
                Name = "Dr. Emily Davis",
                Role = "University Professor",
                Industry = "Education",
                Organization = "State University",
                Experience = "18 years",
                TechnicalLevel = "Intermediate",
                CommonTasks = new List<string>
                {
                    "Research and publication",
                    "Curriculum development",
                    "Student assessment",
                    "Academic writing",
                    "Grant applications"
                },
                Goals = "Advance research knowledge and improve student learning outcomes",
                PainPoints = new List<string>
                {
                    "Research time constraints",
                    "Grant funding",
                    "Student engagement",
                    "Publication pressure"
                }
            }
        };
    }

    /// <summary>
    /// Get conversation scenarios for a specific persona
    /// </summary>
    public async Task<List<ConversationScenario>> GetConversationScenariosAsync(string personaId)
    {
        var scenarios = new Dictionary<string, List<ConversationScenario>>
        {
            ["healthcare-physician"] = new List<ConversationScenario>
            {
                new ConversationScenario
                {
                    Id = "patient-diagnosis",
                    Title = "Patient Diagnosis Assistance",
                    Description = "Help with complex patient case analysis and treatment planning",
                    Messages = new List<ConversationMessage>
                    {
                        new ConversationMessage { Role = "user", Content = "I have a 45-year-old patient with persistent chest pain, elevated troponin levels, but normal ECG. The patient has a family history of heart disease. Can you help me analyze this case?" },
                        new ConversationMessage { Role = "assistant", Content = "This is an interesting case that requires careful consideration. Let me help you analyze the clinical presentation and suggest next steps." },
                        new ConversationMessage { Role = "user", Content = "What additional tests would you recommend?" },
                        new ConversationMessage { Role = "assistant", Content = "Based on the presentation, I recommend several diagnostic tests to rule out acute coronary syndrome..." },
                        new ConversationMessage { Role = "user", Content = "Can you search for recent guidelines on chest pain evaluation?" },
                        new ConversationMessage { Role = "assistant", Content = "I'll search for the latest clinical guidelines on chest pain evaluation to provide you with evidence-based recommendations." }
                    },
                    ExpectedTools = new List<string> { "web_search_tool", "document_search_tool", "medical_guidelines_tool" },
                    LearningObjectives = new List<string> { "Clinical decision making", "Evidence-based medicine", "Guideline interpretation" }
                },
                new ConversationScenario
                {
                    Id = "treatment-planning",
                    Title = "Treatment Plan Development",
                    Description = "Create comprehensive treatment plans for chronic conditions",
                    Messages = new List<ConversationMessage>
                    {
                        new ConversationMessage { Role = "user", Content = "I need to develop a treatment plan for a patient with newly diagnosed type 2 diabetes. The patient is 52 years old, BMI 32, and has hypertension." },
                        new ConversationMessage { Role = "assistant", Content = "I'll help you create a comprehensive treatment plan. Let me first search for current diabetes management guidelines." },
                        new ConversationMessage { Role = "user", Content = "What about lifestyle modifications?" },
                        new ConversationMessage { Role = "assistant", Content = "Lifestyle modifications are crucial. Let me provide specific recommendations for diet, exercise, and weight management." }
                    },
                    ExpectedTools = new List<string> { "document_search_tool", "treatment_guidelines_tool" },
                    LearningObjectives = new List<string> { "Treatment planning", "Lifestyle medicine", "Patient education" }
                }
            },

            ["finance-analyst"] = new List<ConversationScenario>
            {
                new ConversationScenario
                {
                    Id = "market-analysis",
                    Title = "Market Analysis and Research",
                    Description = "Comprehensive market analysis for investment decisions",
                    Messages = new List<ConversationMessage>
                    {
                        new ConversationMessage { Role = "user", Content = "I need to analyze the renewable energy sector for potential investment opportunities. Can you help me gather market data and identify key trends?" },
                        new ConversationMessage { Role = "assistant", Content = "I'll help you analyze the renewable energy sector. Let me search for current market data, trends, and investment opportunities." },
                        new ConversationMessage { Role = "user", Content = "What are the key risks in this sector?" },
                        new ConversationMessage { Role = "assistant", Content = "Let me research the specific risks associated with renewable energy investments, including regulatory, technological, and market risks." },
                        new ConversationMessage { Role = "user", Content = "Can you create a risk assessment report?" },
                        new ConversationMessage { Role = "assistant", Content = "I'll compile the research into a comprehensive risk assessment report for your review." }
                    },
                    ExpectedTools = new List<string> { "web_search_tool", "financial_data_tool", "risk_assessment_tool", "report_generator_tool" },
                    LearningObjectives = new List<string> { "Market analysis", "Risk assessment", "Investment research" }
                },
                new ConversationScenario
                {
                    Id = "regulatory-compliance",
                    Title = "Regulatory Compliance Analysis",
                    Description = "Navigate complex financial regulations and compliance requirements",
                    Messages = new List<ConversationMessage>
                    {
                        new ConversationMessage { Role = "user", Content = "I need to understand the new SEC regulations on ESG reporting. Can you help me analyze the requirements and their impact on our portfolio?" },
                        new ConversationMessage { Role = "assistant", Content = "I'll help you understand the new SEC ESG reporting requirements. Let me search for the latest regulatory updates and analyze their implications." },
                        new ConversationMessage { Role = "user", Content = "What are the key compliance deadlines?" },
                        new ConversationMessage { Role = "assistant", Content = "Let me identify the key compliance deadlines and create a timeline for implementation." }
                    },
                    ExpectedTools = new List<string> { "regulatory_search_tool", "compliance_analyzer_tool", "timeline_generator_tool" },
                    LearningObjectives = new List<string> { "Regulatory compliance", "ESG reporting", "Compliance planning" }
                }
            },

            ["tech-developer"] = new List<ConversationScenario>
            {
                new ConversationScenario
                {
                    Id = "code-optimization",
                    Title = "Code Review and Optimization",
                    Description = "Code review and performance optimization assistance",
                    Messages = new List<ConversationMessage>
                    {
                        new ConversationMessage { Role = "user", Content = "I have a performance issue with my database queries. The application is slow when processing large datasets. Can you help me optimize the code?" },
                        new ConversationMessage { Role = "assistant", Content = "I'll help you optimize your database queries. Let me analyze the code and identify performance bottlenecks." },
                        new ConversationMessage { Role = "user", Content = "What specific optimizations would you recommend?" },
                        new ConversationMessage { Role = "assistant", Content = "Based on the analysis, I recommend several optimizations including query restructuring, indexing strategies, and caching approaches." },
                        new ConversationMessage { Role = "user", Content = "Can you help me implement these changes?" },
                        new ConversationMessage { Role = "assistant", Content = "I'll help you implement the optimizations step by step, ensuring we maintain code quality and test the improvements." }
                    },
                    ExpectedTools = new List<string> { "code_analyzer_tool", "performance_monitor_tool", "database_optimizer_tool" },
                    LearningObjectives = new List<string> { "Performance optimization", "Database optimization", "Code quality" }
                },
                new ConversationScenario
                {
                    Id = "system-architecture",
                    Title = "System Architecture Design",
                    Description = "Design scalable and maintainable system architectures",
                    Messages = new List<ConversationMessage>
                    {
                        new ConversationMessage { Role = "user", Content = "I need to design a microservices architecture for an e-commerce platform. Can you help me plan the system design?" },
                        new ConversationMessage { Role = "assistant", Content = "I'll help you design a robust microservices architecture. Let me create a comprehensive system design plan." },
                        new ConversationMessage { Role = "user", Content = "What about data consistency across services?" },
                        new ConversationMessage { Role = "assistant", Content = "Data consistency is crucial in microservices. Let me design a strategy using event sourcing and CQRS patterns." }
                    },
                    ExpectedTools = new List<string> { "architecture_designer_tool", "pattern_library_tool", "diagram_generator_tool" },
                    LearningObjectives = new List<string> { "System architecture", "Microservices design", "Data consistency" }
                }
            }
        };

        return scenarios.GetValueOrDefault(personaId, new List<ConversationScenario>());
    }

    /// <summary>
    /// Run a complete conversation scenario with a persona
    /// </summary>
    public async Task<ConversationTestResult> RunConversationScenarioAsync(string personaId, string scenarioId, string tenantCode = "test")
    {
        try
        {
            _logger.LogInformation("Running conversation scenario {ScenarioId} for persona {PersonaId}", scenarioId, personaId);

            var personas = await GetAvailablePersonasAsync();
            var persona = personas.FirstOrDefault(p => p.Id == personaId);
            if (persona == null)
            {
                throw new ArgumentException($"Persona {personaId} not found");
            }

            var scenarios = await GetConversationScenariosAsync(personaId);
            var scenario = scenarios.FirstOrDefault(s => s.Id == scenarioId);
            if (scenario == null)
            {
                throw new ArgumentException($"Scenario {scenarioId} not found");
            }

            var testResult = new ConversationTestResult
            {
                PersonaId = personaId,
                ScenarioId = scenarioId,
                StartTime = DateTime.UtcNow,
                Messages = new List<ConversationMessage>(),
                ToolCalls = new List<ToolCallResult>(),
                Metrics = new ConversationMetrics()
            };

            var userId = Guid.NewGuid(); // Test user ID

            // Run through the conversation scenario
            foreach (var message in scenario.Messages)
            {
                if (message.Role == "user")
                {
                    // Process user message through AI orchestrator
                    var aiResponse = await _aiOrchestrator.ProcessUserInputAsync(
                        message.Content, 
                        tenantCode, 
                        userId);

                    testResult.Messages.Add(message);
                    testResult.Messages.Add(new ConversationMessage
                    {
                        Role = "assistant",
                        Content = aiResponse.Response,
                        Timestamp = DateTime.UtcNow
                    });

                    // Track tool usage if any
                    if (aiResponse.ExecutionResult?.StepResults != null)
                    {
                        foreach (var stepResult in aiResponse.ExecutionResult.StepResults)
                        {
                            testResult.ToolCalls.Add(new ToolCallResult
                            {
                                ToolName = stepResult.Name,
                                Success = stepResult.Status == ExecutionStatus.Completed,
                                ExecutionTime = stepResult.ExecutionTime,
                                Cost = stepResult.Cost
                            });
                        }
                    }

                    // Update metrics
                    testResult.Metrics.TotalMessages++;
                    testResult.Metrics.TotalTokens += EstimateTokenCount(message.Content);
                    testResult.Metrics.TotalCost += aiResponse.TotalCost;
                }
            }

            testResult.EndTime = DateTime.UtcNow;
            testResult.Duration = testResult.EndTime - testResult.StartTime;
            testResult.Success = true;

            _logger.LogInformation("Successfully completed conversation scenario {ScenarioId} in {Duration}ms", 
                scenarioId, testResult.Duration.TotalMilliseconds);

            return testResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error running conversation scenario {ScenarioId} for persona {PersonaId}", scenarioId, personaId);
            
            return new ConversationTestResult
            {
                PersonaId = personaId,
                ScenarioId = scenarioId,
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow,
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    /// <summary>
    /// Run all scenarios for all personas
    /// </summary>
    public async Task<List<ConversationTestResult>> RunAllScenariosAsync(string tenantCode = "test")
    {
        var results = new List<ConversationTestResult>();
        var personas = await GetAvailablePersonasAsync();

        foreach (var persona in personas)
        {
            var scenarios = await GetConversationScenariosAsync(persona.Id);
            foreach (var scenario in scenarios)
            {
                var result = await RunConversationScenarioAsync(persona.Id, scenario.Id, tenantCode);
                results.Add(result);
                
                // Add delay between scenarios to avoid rate limiting
                await Task.Delay(1000);
            }
        }

        return results;
    }

    /// <summary>
    /// Generate a test report for all scenarios
    /// </summary>
    public async Task<TestReport> GenerateTestReportAsync(List<ConversationTestResult> results)
    {
        var report = new TestReport
        {
            GeneratedAt = DateTime.UtcNow,
            TotalScenarios = results.Count,
            SuccessfulScenarios = results.Count(r => r.Success),
            FailedScenarios = results.Count(r => !r.Success),
            TotalDuration = results.Sum(r => r.Duration.TotalMilliseconds),
            AverageDuration = results.Average(r => r.Duration.TotalMilliseconds),
            TotalCost = results.Sum(r => r.Metrics.TotalCost),
            TotalTokens = results.Sum(r => r.Metrics.TotalTokens),
            ToolUsage = new Dictionary<string, int>(),
            PersonaPerformance = new Dictionary<string, PersonaPerformance>()
        };

        // Analyze tool usage
        foreach (var result in results)
        {
            foreach (var toolCall in result.ToolCalls)
            {
                if (report.ToolUsage.ContainsKey(toolCall.ToolName))
                {
                    report.ToolUsage[toolCall.ToolName]++;
                }
                else
                {
                    report.ToolUsage[toolCall.ToolName] = 1;
                }
            }
        }

        // Analyze persona performance
        var personaGroups = results.GroupBy(r => r.PersonaId);
        foreach (var group in personaGroups)
        {
            var personaResults = group.ToList();
            report.PersonaPerformance[group.Key] = new PersonaPerformance
            {
                PersonaId = group.Key,
                TotalScenarios = personaResults.Count,
                SuccessfulScenarios = personaResults.Count(r => r.Success),
                AverageDuration = personaResults.Average(r => r.Duration.TotalMilliseconds),
                TotalCost = personaResults.Sum(r => r.Metrics.TotalCost),
                TotalTokens = personaResults.Sum(r => r.Metrics.TotalTokens)
            };
        }

        return report;
    }

    private int EstimateTokenCount(string content)
    {
        if (string.IsNullOrEmpty(content))
            return 0;

        // Rough estimation: 1 token ≈ 4 characters for English text
        return content.Length / 4;
    }
}

#region Models

public class UserPersona
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string Organization { get; set; } = string.Empty;
    public string Experience { get; set; } = string.Empty;
    public string TechnicalLevel { get; set; } = string.Empty;
    public List<string> CommonTasks { get; set; } = new();
    public string Goals { get; set; } = string.Empty;
    public List<string> PainPoints { get; set; } = new();
}

public class ConversationScenario
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<ConversationMessage> Messages { get; set; } = new();
    public List<string> ExpectedTools { get; set; } = new();
    public List<string> LearningObjectives { get; set; } = new();
}

public class ConversationMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class ConversationTestResult
{
    public string PersonaId { get; set; } = string.Empty;
    public string ScenarioId { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public TimeSpan Duration { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public List<ConversationMessage> Messages { get; set; } = new();
    public List<ToolCallResult> ToolCalls { get; set; } = new();
    public ConversationMetrics Metrics { get; set; } = new();
}

public class ToolCallResult
{
    public string ToolName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public decimal Cost { get; set; }
}

public class ConversationMetrics
{
    public int TotalMessages { get; set; }
    public int TotalTokens { get; set; }
    public decimal TotalCost { get; set; }
}

public class TestReport
{
    public DateTime GeneratedAt { get; set; }
    public int TotalScenarios { get; set; }
    public int SuccessfulScenarios { get; set; }
    public int FailedScenarios { get; set; }
    public double TotalDuration { get; set; }
    public double AverageDuration { get; set; }
    public decimal TotalCost { get; set; }
    public int TotalTokens { get; set; }
    public Dictionary<string, int> ToolUsage { get; set; } = new();
    public Dictionary<string, PersonaPerformance> PersonaPerformance { get; set; } = new();
}

public class PersonaPerformance
{
    public string PersonaId { get; set; } = string.Empty;
    public int TotalScenarios { get; set; }
    public int SuccessfulScenarios { get; set; }
    public double AverageDuration { get; set; }
    public decimal TotalCost { get; set; }
    public int TotalTokens { get; set; }
}

#endregion
