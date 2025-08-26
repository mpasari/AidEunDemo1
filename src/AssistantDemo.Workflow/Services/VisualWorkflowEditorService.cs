using AssistantDemo.Core.Entities;

namespace AssistantDemo.Workflow.Services;

public interface IVisualWorkflowEditorService
{
    Task<Workflow> CreateWorkflowAsync(CreateWorkflowRequest request, string tenantCode, Guid userId);
    Task<Workflow> UpdateWorkflowAsync(Guid workflowId, UpdateWorkflowRequest request, string tenantCode, Guid userId);
    Task<Workflow> CloneWorkflowAsync(Guid workflowId, string tenantCode, Guid userId);
    Task<WorkflowValidationResult> ValidateWorkflowAsync(Guid workflowId, string tenantCode);
    Task<WorkflowPreview> PreviewWorkflowAsync(Guid workflowId, Dictionary<string, object> inputs, string tenantCode);
    Task<List<WorkflowTemplate>> GetWorkflowTemplatesAsync(string tenantCode);
    Task<Workflow> CreateFromTemplateAsync(Guid templateId, string tenantCode, Guid userId);
    Task<WorkflowExport> ExportWorkflowAsync(Guid workflowId, string format, string tenantCode);
    Task<Workflow> ImportWorkflowAsync(WorkflowImportRequest request, string tenantCode, Guid userId);
}

public class VisualWorkflowEditorService : IVisualWorkflowEditorService
{
    private readonly Dictionary<Guid, Workflow> _workflows = new();
    private readonly Dictionary<Guid, WorkflowTemplate> _templates = new();

    public async Task<Workflow> CreateWorkflowAsync(CreateWorkflowRequest request, string tenantCode, Guid userId)
    {
        var workflow = new Workflow
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            WorkflowType = request.WorkflowType,
            Definition = request.Definition,
            IsActive = true,
            IsPublished = false,
            Version = 1,
            CreatedAt = DateTime.UtcNow,
            CreatedByUser = new User { Id = userId },
            Tenant = new Tenant { Id = Guid.NewGuid() }
        };

        // Parse and validate the workflow definition
        var validationResult = await ValidateWorkflowDefinitionAsync(request.Definition);
        if (!validationResult.IsValid)
        {
            throw new ArgumentException($"Invalid workflow definition: {string.Join(", ", validationResult.Errors.Select(e => e.Message))}");
        }

        _workflows[workflow.Id] = workflow;
        return await Task.FromResult(workflow);
    }

    public async Task<Workflow> UpdateWorkflowAsync(Guid workflowId, UpdateWorkflowRequest request, string tenantCode, Guid userId)
    {
        if (!_workflows.TryGetValue(workflowId, out var workflow))
            throw new ArgumentException($"Workflow with ID {workflowId} not found");

        if (request.Name != null) workflow.Name = request.Name;
        if (request.Description != null) workflow.Description = request.Description;
        if (request.Definition != null)
        {
            // Validate the new definition
            var validationResult = await ValidateWorkflowDefinitionAsync(request.Definition);
            if (!validationResult.IsValid)
            {
                throw new ArgumentException($"Invalid workflow definition: {string.Join(", ", validationResult.Errors.Select(e => e.Message))}");
            }

            workflow.Definition = request.Definition;
            workflow.Version++;
        }

        workflow.UpdatedAt = DateTime.UtcNow;
        workflow.UpdatedByUser = new User { Id = userId };

        return await Task.FromResult(workflow);
    }

    public async Task<Workflow> CloneWorkflowAsync(Guid workflowId, string tenantCode, Guid userId)
    {
        if (!_workflows.TryGetValue(workflowId, out var originalWorkflow))
            throw new ArgumentException($"Workflow with ID {workflowId} not found");

        var clonedWorkflow = new Workflow
        {
            Id = Guid.NewGuid(),
            Name = $"{originalWorkflow.Name} (Copy)",
            Description = originalWorkflow.Description,
            WorkflowType = originalWorkflow.WorkflowType,
            Definition = originalWorkflow.Definition,
            IsActive = false,
            IsPublished = false,
            Version = 1,
            CreatedAt = DateTime.UtcNow,
            CreatedByUser = new User { Id = userId },
            Tenant = new Tenant { Id = Guid.NewGuid() }
        };

        _workflows[clonedWorkflow.Id] = clonedWorkflow;
        return await Task.FromResult(clonedWorkflow);
    }

    public async Task<WorkflowValidationResult> ValidateWorkflowAsync(Guid workflowId, string tenantCode)
    {
        if (!_workflows.TryGetValue(workflowId, out var workflow))
            throw new ArgumentException($"Workflow with ID {workflowId} not found");

        return await ValidateWorkflowDefinitionAsync(workflow.Definition);
    }

    public async Task<WorkflowPreview> PreviewWorkflowAsync(Guid workflowId, Dictionary<string, object> inputs, string tenantCode)
    {
        if (!_workflows.TryGetValue(workflowId, out var workflow))
            throw new ArgumentException($"Workflow with ID {workflowId} not found");

        var preview = new WorkflowPreview
        {
            WorkflowId = workflowId,
            WorkflowName = workflow.Name,
            PreviewDate = DateTime.UtcNow,
            Inputs = inputs,
            EstimatedSteps = EstimateWorkflowSteps(workflow.Definition),
            EstimatedDuration = EstimateWorkflowDuration(workflow.Definition),
            EstimatedCost = EstimateWorkflowCost(workflow.Definition),
            ValidationWarnings = await ValidateWorkflowInputsAsync(workflow.Definition, inputs)
        };

        return await Task.FromResult(preview);
    }

    public async Task<List<WorkflowTemplate>> GetWorkflowTemplatesAsync(string tenantCode)
    {
        var templates = _templates.Values
            .Where(t => t.TenantCode == tenantCode || t.IsPublic)
            .ToList();

        return await Task.FromResult(templates);
    }

    public async Task<Workflow> CreateFromTemplateAsync(Guid templateId, string tenantCode, Guid userId)
    {
        if (!_templates.TryGetValue(templateId, out var template))
            throw new ArgumentException($"Template with ID {templateId} not found");

        var request = new CreateWorkflowRequest
        {
            Name = $"{template.Name} (From Template)",
            Description = template.Description,
            WorkflowType = template.WorkflowType,
            Definition = template.Definition
        };

        return await CreateWorkflowAsync(request, tenantCode, userId);
    }

    public async Task<WorkflowExport> ExportWorkflowAsync(Guid workflowId, string format, string tenantCode)
    {
        if (!_workflows.TryGetValue(workflowId, out var workflow))
            throw new ArgumentException($"Workflow with ID {workflowId} not found");

        var export = new WorkflowExport
        {
            WorkflowId = workflowId,
            WorkflowName = workflow.Name,
            ExportDate = DateTime.UtcNow,
            Format = format,
            Content = SerializeWorkflow(workflow, format),
            Metadata = new Dictionary<string, object>
            {
                ["version"] = workflow.Version,
                ["workflow_type"] = workflow.WorkflowType.ToString(),
                ["created_at"] = workflow.CreatedAt,
                ["exported_by"] = "system"
            }
        };

        return await Task.FromResult(export);
    }

    public async Task<Workflow> ImportWorkflowAsync(WorkflowImportRequest request, string tenantCode, Guid userId)
    {
        var workflow = DeserializeWorkflow(request.Content, request.Format);
        
        // Validate the imported workflow
        var validationResult = await ValidateWorkflowDefinitionAsync(workflow.Definition);
        if (!validationResult.IsValid)
        {
            throw new ArgumentException($"Invalid imported workflow: {string.Join(", ", validationResult.Errors.Select(e => e.Message))}");
        }

        workflow.Id = Guid.NewGuid();
        workflow.Name = request.Name ?? workflow.Name;
        workflow.Description = request.Description ?? workflow.Description;
        workflow.IsActive = false;
        workflow.IsPublished = false;
        workflow.Version = 1;
        workflow.CreatedAt = DateTime.UtcNow;
        workflow.CreatedByUser = new User { Id = userId };
        workflow.Tenant = new Tenant { Id = Guid.NewGuid() };

        _workflows[workflow.Id] = workflow;
        return await Task.FromResult(workflow);
    }

    #region Private Helper Methods

    private async Task<WorkflowValidationResult> ValidateWorkflowDefinitionAsync(string definition)
    {
        var result = new WorkflowValidationResult
        {
            IsValid = true,
            ValidatedAt = DateTime.UtcNow,
            Errors = new List<WorkflowValidationError>(),
            Warnings = new List<WorkflowValidationWarning>()
        };

        try
        {
            // Basic JSON validation
            if (string.IsNullOrWhiteSpace(definition))
            {
                result.Errors.Add(new WorkflowValidationError
                {
                    Code = "EMPTY_DEFINITION",
                    Message = "Workflow definition cannot be empty",
                    Severity = "error"
                });
                result.IsValid = false;
            }

            // Parse JSON to check structure
            var workflowData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(definition);
            
            if (workflowData == null)
            {
                result.Errors.Add(new WorkflowValidationError
                {
                    Code = "INVALID_JSON",
                    Message = "Workflow definition is not valid JSON",
                    Severity = "error"
                });
                result.IsValid = false;
                return result;
            }

            // Validate required fields
            if (!workflowData.ContainsKey("nodes") || !workflowData.ContainsKey("edges"))
            {
                result.Errors.Add(new WorkflowValidationError
                {
                    Code = "MISSING_REQUIRED_FIELDS",
                    Message = "Workflow definition must contain 'nodes' and 'edges'",
                    Severity = "error"
                });
                result.IsValid = false;
            }

            // Validate workflow structure
            if (workflowData.ContainsKey("nodes") && workflowData["nodes"] is System.Text.Json.JsonElement nodesElement)
            {
                var nodeCount = nodesElement.GetArrayLength();
                if (nodeCount == 0)
                {
                    result.Warnings.Add(new WorkflowValidationWarning
                    {
                        Code = "NO_NODES",
                        Message = "Workflow has no nodes defined",
                        Severity = "warning"
                    });
                }
                else if (nodeCount > 100)
                {
                    result.Warnings.Add(new WorkflowValidationWarning
                    {
                        Code = "TOO_MANY_NODES",
                        Message = $"Workflow has {nodeCount} nodes, which may impact performance",
                        Severity = "warning"
                    });
                }
            }

            // Check for circular dependencies
            if (HasCircularDependencies(workflowData))
            {
                result.Errors.Add(new WorkflowValidationError
                {
                    Code = "CIRCULAR_DEPENDENCY",
                    Message = "Workflow contains circular dependencies",
                    Severity = "error"
                });
                result.IsValid = false;
            }

            // Check for orphaned nodes
            if (HasOrphanedNodes(workflowData))
            {
                result.Warnings.Add(new WorkflowValidationWarning
                {
                    Code = "ORPHANED_NODES",
                    Message = "Workflow contains nodes that are not connected",
                    Severity = "warning"
                });
            }
        }
        catch (Exception ex)
        {
            result.Errors.Add(new WorkflowValidationError
            {
                Code = "VALIDATION_EXCEPTION",
                Message = $"Validation failed: {ex.Message}",
                Severity = "error"
            });
            result.IsValid = false;
        }

        return await Task.FromResult(result);
    }

    private bool HasCircularDependencies(Dictionary<string, object> workflowData)
    {
        // Simple circular dependency check
        // In a real implementation, this would use a proper graph algorithm
        return false; // Placeholder
    }

    private bool HasOrphanedNodes(Dictionary<string, object> workflowData)
    {
        // Simple orphaned node check
        // In a real implementation, this would analyze the graph structure
        return false; // Placeholder
    }

    private async Task<List<WorkflowValidationWarning>> ValidateWorkflowInputsAsync(string definition, Dictionary<string, object> inputs)
    {
        var warnings = new List<WorkflowValidationWarning>();

        try
        {
            var workflowData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(definition);
            if (workflowData != null && workflowData.ContainsKey("inputSchema"))
            {
                // Validate inputs against schema
                // This is a simplified implementation
                foreach (var input in inputs)
                {
                    if (string.IsNullOrWhiteSpace(input.Value?.ToString()))
                    {
                        warnings.Add(new WorkflowValidationWarning
                        {
                            Code = "EMPTY_INPUT",
                            Message = $"Input '{input.Key}' is empty",
                            Severity = "warning"
                        });
                    }
                }
            }
        }
        catch
        {
            // Ignore validation errors for preview
        }

        return await Task.FromResult(warnings);
    }

    private int EstimateWorkflowSteps(string definition)
    {
        try
        {
            var workflowData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(definition);
            if (workflowData?.ContainsKey("nodes") == true && workflowData["nodes"] is System.Text.Json.JsonElement nodesElement)
            {
                return nodesElement.GetArrayLength();
            }
        }
        catch
        {
            // Ignore parsing errors for estimation
        }
        return 5; // Default estimate
    }

    private TimeSpan EstimateWorkflowDuration(string definition)
    {
        var steps = EstimateWorkflowSteps(definition);
        // Assume 2 seconds per step on average
        return TimeSpan.FromSeconds(steps * 2);
    }

    private double EstimateWorkflowCost(string definition)
    {
        var steps = EstimateWorkflowSteps(definition);
        // Assume $0.001 per step on average
        return steps * 0.001;
    }

    private string SerializeWorkflow(Workflow workflow, string format)
    {
        return format.ToLower() switch
        {
            "json" => workflow.Definition,
            "yaml" => ConvertJsonToYaml(workflow.Definition),
            "xml" => ConvertJsonToXml(workflow.Definition),
            _ => workflow.Definition
        };
    }

    private Workflow DeserializeWorkflow(string content, string format)
    {
        var jsonContent = format.ToLower() switch
        {
            "json" => content,
            "yaml" => ConvertYamlToJson(content),
            "xml" => ConvertXmlToJson(content),
            _ => content
        };

        return new Workflow
        {
            Definition = jsonContent,
            WorkflowType = WorkflowType.Custom
        };
    }

    private string ConvertJsonToYaml(string json)
    {
        // Simplified YAML conversion
        // In a real implementation, use a proper YAML library
        return json.Replace("{", "").Replace("}", "").Replace("\"", "");
    }

    private string ConvertJsonToXml(string json)
    {
        // Simplified XML conversion
        // In a real implementation, use a proper XML library
        return $"<workflow>{json}</workflow>";
    }

    private string ConvertYamlToJson(string yaml)
    {
        // Simplified YAML to JSON conversion
        // In a real implementation, use a proper YAML library
        return "{}";
    }

    private string ConvertXmlToJson(string xml)
    {
        // Simplified XML to JSON conversion
        // In a real implementation, use a proper XML library
        return "{}";
    }

    #endregion
}

#region Data Models

public record CreateWorkflowRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public WorkflowType WorkflowType { get; init; }
    public string Definition { get; init; } = string.Empty; // JSON workflow definition
}

public record UpdateWorkflowRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Definition { get; init; }
}

public record WorkflowValidationResult
{
    public bool IsValid { get; init; }
    public List<WorkflowValidationError> Errors { get; init; } = new();
    public List<WorkflowValidationWarning> Warnings { get; init; } = new();
    public DateTime ValidatedAt { get; init; }
}

public record WorkflowValidationError
{
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string Severity { get; init; } = string.Empty; // error, warning, info
}

public record WorkflowValidationWarning
{
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string Severity { get; init; } = string.Empty; // error, warning, info
}

public record WorkflowPreview
{
    public Guid WorkflowId { get; init; }
    public string WorkflowName { get; init; } = string.Empty;
    public DateTime PreviewDate { get; init; }
    public Dictionary<string, object> Inputs { get; init; } = new();
    public int EstimatedSteps { get; init; }
    public TimeSpan EstimatedDuration { get; init; }
    public double EstimatedCost { get; init; }
    public List<WorkflowValidationWarning> ValidationWarnings { get; init; } = new();
}

public record WorkflowTemplate
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public WorkflowType WorkflowType { get; init; }
    public string Definition { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public bool IsPublic { get; init; }
    public List<string> Tags { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record WorkflowExport
{
    public Guid WorkflowId { get; init; }
    public string WorkflowName { get; init; } = string.Empty;
    public DateTime ExportDate { get; init; }
    public string Format { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record WorkflowImportRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string Format { get; init; } = string.Empty;
}

#endregion
