using AssistantDemo.Core.Entities;
using AssistantDemo.Prompts.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace AssistantDemo.Prompts.Services;

public class PromptService : IPromptService
{
    private readonly Dictionary<Guid, SystemPrompt> _prompts = new();
    private readonly Dictionary<Guid, PromptTemplate> _templates = new();
    private readonly Dictionary<Guid, PromptTest> _tests = new();
    private readonly Dictionary<Guid, PromptExecution> _executions = new();
    private readonly Dictionary<Guid, PromptPerformance> _performanceMetrics = new();

    public async Task<SystemPrompt> CreatePromptAsync(CreatePromptRequest request, string tenantCode, Guid userId)
    {
        var prompt = new SystemPrompt
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            Content = request.Content,
            Status = PromptStatus.Draft,
            IsPublic = request.IsPublic,
            IsTemplate = request.IsTemplate,
            ParentPromptId = request.ParentPromptId,
            SupportedUseCases = request.SupportedUseCases,
            SupportedLLMProviders = request.SupportedLLMProviders,
            Metadata = request.Metadata,
            CreatedAt = DateTime.UtcNow,
            CreatedByUser = new User { Id = userId },
            Tenant = new Tenant { Id = Guid.NewGuid() }
        };

        // Create initial version
        var version = new SystemPromptVersion
        {
            Id = Guid.NewGuid(),
            SystemPromptId = prompt.Id,
            VersionNumber = 1,
            Name = request.Name,
            Description = request.Description,
            Content = request.Content,
            ContentHash = ComputeContentHash(request.Content),
            Variables = request.Variables,
            Examples = request.Examples,
            Constraints = request.Constraints,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            TokenCount = EstimateTokenCount(request.Content)
        };

        prompt.CurrentVersion = version;
        prompt.Versions.Add(version);

        // Add tags
        foreach (var tagName in request.Tags)
        {
            prompt.Tags.Add(new SystemPromptTag
            {
                Name = tagName,
                Color = GetRandomColor(),
                Description = $"Tag for {tagName}"
            });
        }

        _prompts[prompt.Id] = prompt;
        return await Task.FromResult(prompt);
    }

    public async Task<SystemPrompt?> GetPromptAsync(Guid promptId, string tenantCode)
    {
        return await Task.FromResult(_prompts.GetValueOrDefault(promptId));
    }

    public async Task<List<SystemPrompt>> GetPromptsAsync(string tenantCode, Guid userId, PromptFilter filter)
    {
        var query = _prompts.Values.AsQueryable();

        if (!string.IsNullOrEmpty(filter.Name))
            query = query.Where(p => p.Name.Contains(filter.Name, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(filter.Category))
            query = query.Where(p => p.Category == filter.Category);

        if (filter.Tags?.Any() == true)
            query = query.Where(p => p.Tags.Any(t => filter.Tags!.Contains(t.Name)));

        if (filter.Status.HasValue)
            query = query.Where(p => p.Status == filter.Status.Value);

        if (filter.IsTemplate.HasValue)
            query = query.Where(p => p.IsTemplate == filter.IsTemplate.Value);

        if (filter.IsPublic.HasValue)
            query = query.Where(p => p.IsPublic == filter.IsPublic.Value);

        if (filter.SupportedUseCases?.Any() == true)
            query = query.Where(p => p.SupportedUseCases.Any(uc => filter.SupportedUseCases!.Contains(uc)));

        if (filter.SupportedLLMProviders?.Any() == true)
            query = query.Where(p => p.SupportedLLMProviders.Any(llm => filter.SupportedLLMProviders!.Contains(llm)));

        if (filter.CreatedFrom.HasValue)
            query = query.Where(p => p.CreatedAt >= filter.CreatedFrom.Value);

        if (filter.CreatedTo.HasValue)
            query = query.Where(p => p.CreatedAt <= filter.CreatedTo.Value);

        // Apply sorting
        query = filter.SortBy.ToLower() switch
        {
            "name" => filter.SortOrder == "asc" ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
            "createdat" => filter.SortOrder == "asc" ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt),
            "usagecount" => filter.SortOrder == "asc" ? query.OrderBy(p => p.UsageCount) : query.OrderByDescending(p => p.UsageCount),
            "effectiveness" => filter.SortOrder == "asc" ? query.OrderBy(p => p.AverageEffectivenessScore) : query.OrderByDescending(p => p.AverageEffectivenessScore),
            _ => filter.SortOrder == "asc" ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt)
        };

        // Apply pagination
        query = query.Skip(filter.Skip).Take(filter.Take);

        return await Task.FromResult(query.ToList());
    }

    public async Task<SystemPrompt> UpdatePromptAsync(Guid promptId, UpdatePromptRequest request, string tenantCode, Guid userId)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        if (request.Name != null) prompt.Name = request.Name;
        if (request.Description != null) prompt.Description = request.Description;
        if (request.Category != null) prompt.Category = request.Category;
        if (request.Content != null) prompt.Content = request.Content;
        if (request.IsPublic.HasValue) prompt.IsPublic = request.IsPublic.Value;
        if (request.SupportedUseCases != null) prompt.SupportedUseCases = request.SupportedUseCases;
        if (request.SupportedLLMProviders != null) prompt.SupportedLLMProviders = request.SupportedLLMProviders;
        if (request.Metadata != null) prompt.Metadata = request.Metadata;

        prompt.UpdatedAt = DateTime.UtcNow;
        prompt.UpdatedByUser = new User { Id = userId };

        return await Task.FromResult(prompt);
    }

    public async Task<bool> DeletePromptAsync(Guid promptId, string tenantCode, Guid userId)
    {
        if (_prompts.Remove(promptId))
        {
            // Clean up related data
            _tests.RemoveAll(t => t.Value.PromptVersionId == promptId);
            _executions.RemoveAll(e => e.Value.PromptVersionId == promptId);
            _performanceMetrics.RemoveAll(p => p.Value.PromptVersionId == promptId);
            return await Task.FromResult(true);
        }
        return await Task.FromResult(false);
    }

    public async Task<SystemPromptVersion> CreateVersionAsync(Guid promptId, CreatePromptVersionRequest request, string tenantCode, Guid userId)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        var newVersionNumber = prompt.Versions.Count + 1;
        var version = new SystemPromptVersion
        {
            Id = Guid.NewGuid(),
            SystemPromptId = promptId,
            VersionNumber = newVersionNumber,
            Name = request.Name,
            Description = request.Description,
            Content = request.Content,
            ContentHash = ComputeContentHash(request.Content),
            Variables = request.Variables,
            Examples = request.Examples,
            Constraints = request.Constraints,
            ChangeLog = request.ChangeLog,
            Metadata = request.Metadata,
            CreatedAt = DateTime.UtcNow,
            IsActive = false,
            TokenCount = EstimateTokenCount(request.Content)
        };

        prompt.Versions.Add(version);
        return await Task.FromResult(version);
    }

    public async Task<SystemPromptVersion?> GetVersionAsync(Guid promptId, int versionNumber, string tenantCode)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            return await Task.FromResult<SystemPromptVersion?>(null);

        return await Task.FromResult(prompt.Versions.FirstOrDefault(v => v.VersionNumber == versionNumber));
    }

    public async Task<SystemPromptVersion> PublishVersionAsync(Guid promptId, int versionNumber, string tenantCode, Guid userId)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        var version = prompt.Versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
        if (version == null)
            throw new ArgumentException($"Version {versionNumber} not found for prompt {promptId}");

        // Deactivate all other versions
        foreach (var v in prompt.Versions)
        {
            v.IsActive = false;
        }

        // Activate the new version
        version.IsActive = true;
        version.IsPublished = true;
        version.PublishedAt = DateTime.UtcNow;

        // Update current version
        prompt.CurrentVersion = version;
        prompt.Status = PromptStatus.Active;
        prompt.UpdatedAt = DateTime.UtcNow;
        prompt.UpdatedByUser = new User { Id = userId };

        return await Task.FromResult(version);
    }

    public async Task<PromptValidationResult> ValidatePromptAsync(Guid promptId, int versionNumber, string tenantCode)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        var version = prompt.Versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
        if (version == null)
            throw new ArgumentException($"Version {versionNumber} not found for prompt {promptId}");

        var validationResult = new PromptValidationResult
        {
            IsValid = true,
            ValidatedAt = DateTime.UtcNow,
            ValidatedBy = Guid.NewGuid(), // In real implementation, this would be the current user
            ValidationMetrics = new Dictionary<string, object>()
        };

        var errors = new List<PromptValidationError>();
        var warnings = new List<PromptValidationWarning>();

        // Validate content length
        if (string.IsNullOrWhiteSpace(version.Content))
        {
            errors.Add(new PromptValidationError
            {
                Code = "CONTENT_EMPTY",
                Message = "Prompt content cannot be empty",
                Field = "Content",
                Severity = "error"
            });
            validationResult.IsValid = false;
        }

        // Validate token count
        if (version.TokenCount > 4000) // Assuming 4K token limit
        {
            warnings.Add(new PromptValidationWarning
            {
                Code = "TOKEN_COUNT_HIGH",
                Message = $"Prompt has {version.TokenCount} tokens, which may be expensive to process",
                Field = "Content",
                Severity = "warning"
            });
        }

        // Validate variables
        foreach (var variable in version.Variables)
        {
            if (variable.Required && string.IsNullOrWhiteSpace(variable.Name))
            {
                errors.Add(new PromptValidationError
                {
                    Code = "VARIABLE_NAME_EMPTY",
                    Message = "Required variable must have a name",
                    Field = "Variables",
                    Severity = "error"
                });
                validationResult.IsValid = false;
            }
        }

        // Validate examples
        foreach (var example in version.Examples)
        {
            if (string.IsNullOrWhiteSpace(example.ExpectedOutput))
            {
                warnings.Add(new PromptValidationWarning
                {
                    Code = "EXAMPLE_OUTPUT_EMPTY",
                    Message = "Example should have expected output for better validation",
                    Field = "Examples",
                    Severity = "warning"
                });
            }
        }

        validationResult.Errors = errors;
        validationResult.Warnings = warnings;
        version.ValidationResult = validationResult;

        return await Task.FromResult(validationResult);
    }

    public async Task<PromptTest> CreateTestAsync(Guid promptId, int versionNumber, CreatePromptTestRequest request, string tenantCode, Guid userId)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        var version = prompt.Versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
        if (version == null)
            throw new ArgumentException($"Version {versionNumber} not found for prompt {promptId}");

        var test = new PromptTest
        {
            Id = Guid.NewGuid(),
            PromptVersionId = version.Id,
            Name = request.Name,
            Description = request.Description,
            TestInputs = request.TestInputs,
            ExpectedOutput = request.ExpectedOutput,
            TestMetrics = request.TestMetrics,
            Status = TestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _tests[test.Id] = test;
        return await Task.FromResult(test);
    }

    public async Task<PromptTestResult> ExecuteTestAsync(Guid testId, string tenantCode, Guid userId)
    {
        if (!_tests.TryGetValue(testId, out var test))
            throw new ArgumentException($"Test with ID {testId} not found");

        var startTime = DateTime.UtcNow;
        test.Status = TestStatus.Running;

        try
        {
            // Simulate test execution
            await Task.Delay(1000); // Simulate processing time

            var result = new PromptTestResult
            {
                Id = Guid.NewGuid(),
                PromptTestId = testId,
                TestName = test.Name,
                Status = TestResultStatus.Passed,
                Inputs = test.TestInputs,
                Output = "Simulated test output",
                QualityScore = 0.95,
                QualityNotes = "Test passed successfully",
                ExecutedAt = DateTime.UtcNow,
                ExecutionTime = DateTime.UtcNow - startTime,
                Cost = 0.001,
                Metrics = new Dictionary<string, object>
                {
                    ["accuracy"] = 0.95,
                    ["response_time"] = 1.0,
                    ["token_count"] = 150
                }
            };

            test.Status = TestStatus.Completed;
            test.ActualOutput = result.Output;
            test.QualityScore = result.QualityScore;
            test.ExecutedAt = DateTime.UtcNow;
            test.ExecutionTime = result.ExecutionTime;
            test.Cost = result.Cost;

            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            test.Status = TestStatus.Failed;
            var result = new PromptTestResult
            {
                Id = Guid.NewGuid(),
                PromptTestId = testId,
                TestName = test.Name,
                Status = TestResultStatus.Error,
                Inputs = test.TestInputs,
                ErrorMessage = ex.Message,
                ExecutedAt = DateTime.UtcNow,
                ExecutionTime = DateTime.UtcNow - startTime,
                Cost = 0.0
            };
            return await Task.FromResult(result);
        }
    }

    public async Task<PromptAITest> ExecuteAITestAsync(Guid promptId, int versionNumber, ExecuteAITestRequest request, string tenantCode, Guid userId)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        var version = prompt.Versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
        if (version == null)
            throw new ArgumentException($"Version {versionNumber} not found for prompt {promptId}");

        var aiTest = new PromptAITest
        {
            Id = Guid.NewGuid(),
            PromptVersionId = version.Id,
            TestType = request.TestType,
            TestDescription = request.TestDescription,
            TestParameters = request.TestParameters,
            Status = TestStatus.Running,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            // Simulate AI test execution
            await Task.Delay(2000); // Simulate AI processing time

            aiTest.Status = TestStatus.Completed;
            aiTest.CompletedAt = DateTime.UtcNow;
            aiTest.Score = 0.92;
            aiTest.TestResult = "AI test completed successfully";
            aiTest.Analysis = "The prompt shows good clarity and structure with minor areas for improvement";
            aiTest.Issues = new List<string> { "Consider adding more specific examples", "Variable naming could be more descriptive" };
            aiTest.Recommendations = new List<string> { "Add 2-3 concrete examples", "Use more descriptive variable names", "Consider adding safety constraints" };

            return await Task.FromResult(aiTest);
        }
        catch (Exception ex)
        {
            aiTest.Status = TestStatus.Failed;
            aiTest.TestResult = $"AI test failed: {ex.Message}";
            return await Task.FromResult(aiTest);
        }
    }

    public async Task<PromptFeedback> SubmitFeedbackAsync(Guid promptId, int versionNumber, SubmitFeedbackRequest request, string tenantCode, Guid userId)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        var version = prompt.Versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
        if (version == null)
            throw new ArgumentException($"Version {versionNumber} not found for prompt {promptId}");

        var feedback = new PromptFeedback
        {
            Id = Guid.NewGuid(),
            PromptVersionId = version.Id,
            UserId = userId,
            TenantCode = tenantCode,
            Type = request.Type,
            Rating = request.Rating,
            Comment = request.Comment,
            Context = request.Context,
            Metadata = request.Metadata,
            CreatedAt = DateTime.UtcNow
        };

        version.Feedback.Add(feedback);

        // Update prompt effectiveness score
        UpdatePromptEffectivenessScore(prompt, version);

        return await Task.FromResult(feedback);
    }

    public async Task<PromptTemplate> CreateTemplateAsync(CreatePromptTemplateRequest request, string tenantCode, Guid userId)
    {
        var template = new PromptTemplate
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            TenantCode = tenantCode,
            TemplateContent = request.TemplateContent,
            Variables = request.Variables,
            Examples = request.Examples,
            Tags = request.Tags.Select(t => new PromptTemplateTag
            {
                Name = t,
                Color = GetRandomColor(),
                Description = $"Template tag for {t}"
            }).ToList(),
            Metadata = request.Metadata,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedByUser = new User { Id = userId },
            Tenant = new Tenant { Id = Guid.NewGuid() }
        };

        _templates[template.Id] = template;
        return await Task.FromResult(template);
    }

    public async Task<List<PromptTemplate>> GetTemplatesAsync(string tenantCode, Guid userId)
    {
        var templates = _templates.Values
            .Where(t => t.TenantCode == tenantCode || t.IsPublic)
            .ToList();

        return await Task.FromResult(templates);
    }

    public async Task<SystemPrompt> CloneFromTemplateAsync(Guid templateId, string tenantCode, Guid userId)
    {
        if (!_templates.TryGetValue(templateId, out var template))
            throw new ArgumentException($"Template with ID {templateId} not found");

        var request = new CreatePromptRequest
        {
            Name = $"{template.Name} (Clone)",
            Description = template.Description,
            Category = template.Category,
            Content = template.TemplateContent,
            Variables = template.Variables,
            Examples = template.Examples,
            Tags = template.Tags.Select(t => t.Name).ToList(),
            IsTemplate = false,
            Metadata = template.Metadata
        };

        return await CreatePromptAsync(request, tenantCode, userId);
    }

    public async Task<string> RenderPromptAsync(Guid promptId, int versionNumber, Dictionary<string, object> variables, string tenantCode)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        var version = prompt.Versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
        if (version == null)
            throw new ArgumentException($"Version {versionNumber} not found for prompt {promptId}");

        var renderedContent = version.Content;

        // Replace variables in the prompt
        foreach (var variable in version.Variables)
        {
            if (variables.TryGetValue(variable.Name, out var value))
            {
                renderedContent = renderedContent.Replace($"{{{variable.Name}}}", value?.ToString() ?? "");
            }
            else if (variable.Required)
            {
                throw new ArgumentException($"Required variable '{variable.Name}' not provided");
            }
            else if (variable.DefaultValue != null)
            {
                renderedContent = renderedContent.Replace($"{{{variable.Name}}}", variable.DefaultValue.ToString());
            }
        }

        return await Task.FromResult(renderedContent);
    }

    public async Task<PromptExecution> ExecutePromptAsync(Guid promptId, int versionNumber, Dictionary<string, object> variables, string tenantCode, Guid userId)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        var version = prompt.Versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
        if (version == null)
            throw new ArgumentException($"Version {versionNumber} not found for prompt {promptId}");

        var startTime = DateTime.UtcNow;
        var renderedPrompt = await RenderPromptAsync(promptId, versionNumber, variables, tenantCode);

        try
        {
            // Simulate prompt execution
            await Task.Delay(500); // Simulate processing time

            var execution = new PromptExecution
            {
                Id = Guid.NewGuid(),
                PromptVersionId = version.Id,
                TenantCode = tenantCode,
                ExecutedBy = userId,
                ExecutedAt = DateTime.UtcNow,
                InputVariables = variables,
                Output = "Simulated prompt execution output",
                ExecutionTime = DateTime.UtcNow - startTime,
                Cost = 0.002,
                IsSuccess = true,
                ExecutionMetrics = new Dictionary<string, object>
                {
                    ["token_count"] = EstimateTokenCount(renderedPrompt),
                    ["response_time"] = 0.5,
                    ["model_used"] = "gpt-4"
                }
            };

            _executions[execution.Id] = execution;

            // Update prompt usage statistics
            prompt.UsageCount++;
            prompt.LastUsed = DateTime.UtcNow;

            // Record performance metrics
            var performanceMetric = new PromptPerformance
            {
                Id = Guid.NewGuid(),
                PromptVersionId = version.Id,
                MetricName = "execution_time",
                Value = execution.ExecutionTime.TotalMilliseconds,
                Unit = "ms",
                MeasuredAt = DateTime.UtcNow,
                Context = "prompt_execution",
                Metadata = new Dictionary<string, object>
                {
                    ["success"] = execution.IsSuccess,
                    ["cost"] = execution.Cost
                }
            };

            _performanceMetrics[performanceMetric.Id] = performanceMetric;

            return await Task.FromResult(execution);
        }
        catch (Exception ex)
        {
            var execution = new PromptExecution
            {
                Id = Guid.NewGuid(),
                PromptVersionId = version.Id,
                TenantCode = tenantCode,
                ExecutedBy = userId,
                ExecutedAt = DateTime.UtcNow,
                InputVariables = variables,
                ErrorMessage = ex.Message,
                ExecutionTime = DateTime.UtcNow - startTime,
                Cost = 0.0,
                IsSuccess = false
            };

            _executions[execution.Id] = execution;
            return await Task.FromResult(execution);
        }
    }

    public async Task<List<PromptPerformance>> GetPromptPerformanceAsync(Guid promptId, int versionNumber, string tenantCode, DateTime from, DateTime to)
    {
        var metrics = _performanceMetrics.Values
            .Where(p => p.PromptVersionId == promptId && p.MeasuredAt >= from && p.MeasuredAt <= to)
            .OrderBy(p => p.MeasuredAt)
            .ToList();

        return await Task.FromResult(metrics);
    }

    #region Private Helper Methods

    private static string ComputeContentHash(string content)
    {
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(content));
        return Convert.ToBase64String(hashBytes);
    }

    private static int EstimateTokenCount(string content)
    {
        // Rough estimation: 1 token ≈ 4 characters for English text
        return (int)Math.Ceiling(content.Length / 4.0);
    }

    private static string GetRandomColor()
    {
        var colors = new[] { "#3B82F6", "#10B981", "#F59E0B", "#EF4444", "#8B5CF6", "#06B6D4" };
        return colors[Random.Shared.Next(colors.Length)];
    }

    private static void UpdatePromptEffectivenessScore(SystemPrompt prompt, SystemPromptVersion version)
    {
        if (version.Feedback.Any())
        {
            var averageRating = version.Feedback.Average(f => f.Rating);
            prompt.AverageEffectivenessScore = averageRating;
            prompt.FeedbackCount = version.Feedback.Count;
        }
    }

    #endregion
}
