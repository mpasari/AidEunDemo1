using Microsoft.Extensions.Logging;
using AssistantDemo.Tools.Interfaces;
using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;
using Newtonsoft.Json;

namespace AssistantDemo.Tools.Services;

/// <summary>
/// Implementation of the Model Context Protocol (MCP) service
/// Provides integration with marketplace MCP tools and servers
/// </summary>
public class MCPService : IMCPService
{
    private readonly ILogger<MCPService> _logger;
    private readonly IRepository<MCPTool> _mcpToolRepository;
    private readonly IRepository<MCPServer> _mcpServerRepository;
    private readonly IRepository<MCPToolExecution> _executionRepository;
    private readonly Dictionary<Guid, MCPServer> _activeServers;
    private readonly Dictionary<string, object> _marketplaceTools;

    public MCPService(
        ILogger<MCPService> logger,
        IRepository<MCPTool> mcpToolRepository,
        IRepository<MCPServer> mcpServerRepository,
        IRepository<MCPToolExecution> executionRepository)
    {
        _logger = logger;
        _mcpToolRepository = mcpToolRepository;
        _mcpServerRepository = mcpServerRepository;
        _executionRepository = executionRepository;
        _activeServers = new Dictionary<Guid, MCPServer>();
        _marketplaceTools = InitializeMarketplaceTools();
    }

    #region MCP Tool Management

    public async Task<MCPTool> CreateToolAsync(CreateMCPToolRequest request, string tenantCode, Guid userId)
    {
        try
        {
            var mcpTool = new MCPTool
            {
                Name = request.Name,
                DisplayName = request.DisplayName,
                Description = request.Description,
                Type = request.Type,
                Configuration = request.Configuration,
                Functions = request.Functions,
                Resources = request.Resources,
                Tags = request.Tags,
                IsPublic = request.IsPublic,
                ParentToolId = request.ParentToolId,
                SupportedUseCases = request.SupportedUseCases,
                SupportedFormats = request.SupportedFormats,
                SupportedLanguages = request.SupportedLanguages,
                Version = request.Version,
                Author = request.Author,
                License = request.License,
                Metadata = request.Metadata,
                Status = MCPToolStatus.Active,
                Tenant = tenantCode,
                CreatedByUser = new User { Id = userId }
            };

            var createdTool = await _mcpToolRepository.AddAsync(mcpTool);
            await _mcpToolRepository.SaveChangesAsync();

            _logger.LogInformation("Created MCP tool: {ToolName} for tenant: {TenantCode}", request.Name, tenantCode);
            return createdTool;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating MCP tool: {ToolName} for tenant: {TenantCode}", request.Name, tenantCode);
            throw;
        }
    }

    public async Task<MCPTool?> GetToolAsync(Guid toolId, string tenantCode)
    {
        return await _mcpToolRepository.GetByIdAsync(toolId);
    }

    public async Task<List<MCPTool>> GetToolsAsync(string tenantCode, Guid userId, MCPToolFilter filter)
    {
        var query = _mcpToolRepository.GetAll();

        // Apply filters
        if (!string.IsNullOrEmpty(filter.Name))
            query = query.Where(t => t.Name.Contains(filter.Name));

        if (filter.Type.HasValue)
            query = query.Where(t => t.Type == filter.Type.Value);

        if (filter.Tags?.Any() == true)
            query = query.Where(t => filter.Tags.Any(tag => t.Tags.Contains(tag)));

        if (filter.Status.HasValue)
            query = query.Where(t => t.Status == filter.Status.Value);

        if (filter.IsPublic.HasValue)
            query = query.Where(t => t.IsPublic == filter.IsPublic.Value);

        if (filter.CreatedFrom.HasValue)
            query = query.Where(t => t.CreatedAt >= filter.CreatedFrom.Value);

        if (filter.CreatedTo.HasValue)
            query = query.Where(t => t.CreatedAt <= filter.CreatedTo.Value);

        // Apply sorting
        query = filter.SortBy.ToLower() switch
        {
            "name" => filter.SortOrder == "desc" ? query.OrderByDescending(t => t.Name) : query.OrderBy(t => t.Name),
            "createdat" => filter.SortOrder == "desc" ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt),
            "updatedat" => filter.SortOrder == "desc" ? query.OrderByDescending(t => t.UpdatedAt) : query.OrderBy(t => t.UpdatedAt),
            _ => filter.SortOrder == "desc" ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt)
        };

        return await query.Skip(filter.Skip).Take(filter.Take).ToListAsync();
    }

    public async Task<MCPTool> UpdateToolAsync(Guid toolId, UpdateMCPToolRequest request, string tenantCode, Guid userId)
    {
        var tool = await _mcpToolRepository.GetByIdAsync(toolId);
        if (tool == null)
            throw new InvalidOperationException($"MCP tool {toolId} not found");

        // Update properties if provided
        if (!string.IsNullOrEmpty(request.Name))
            tool.Name = request.Name;

        if (!string.IsNullOrEmpty(request.DisplayName))
            tool.DisplayName = request.DisplayName;

        if (!string.IsNullOrEmpty(request.Description))
            tool.Description = request.Description;

        if (request.Configuration != null)
            tool.Configuration = request.Configuration;

        if (request.Functions != null)
            tool.Functions = request.Functions;

        if (request.Resources != null)
            tool.Resources = request.Resources;

        if (request.Tags != null)
            tool.Tags = request.Tags;

        if (request.IsPublic.HasValue)
            tool.IsPublic = request.IsPublic.Value;

        if (request.SupportedUseCases != null)
            tool.SupportedUseCases = request.SupportedUseCases;

        if (request.SupportedFormats != null)
            tool.SupportedFormats = request.SupportedFormats;

        if (request.SupportedLanguages != null)
            tool.SupportedLanguages = request.SupportedLanguages;

        if (!string.IsNullOrEmpty(request.Version))
            tool.Version = request.Version;

        if (!string.IsNullOrEmpty(request.Author))
            tool.Author = request.Author;

        if (!string.IsNullOrEmpty(request.License))
            tool.License = request.License;

        if (request.Metadata != null)
            tool.Metadata = request.Metadata;

        tool.UpdatedAt = DateTime.UtcNow;
        tool.UpdatedByUser = new User { Id = userId };

        await _mcpToolRepository.SaveChangesAsync();

        _logger.LogInformation("Updated MCP tool: {ToolId} for tenant: {TenantCode}", toolId, tenantCode);
        return tool;
    }

    public async Task<bool> DeleteToolAsync(Guid toolId, string tenantCode, Guid userId)
    {
        var tool = await _mcpToolRepository.GetByIdAsync(toolId);
        if (tool == null)
            return false;

        tool.IsDeleted = true;
        tool.DeletedAt = DateTime.UtcNow;
        tool.DeletedByUser = new User { Id = userId };

        await _mcpToolRepository.SaveChangesAsync();

        _logger.LogInformation("Deleted MCP tool: {ToolId} for tenant: {TenantCode}", toolId, tenantCode);
        return true;
    }

    #endregion

    #region MCP Server Management

    public async Task<MCPServer> CreateServerAsync(CreateMCPServerRequest request, string tenantCode, Guid userId)
    {
        try
        {
            var mcpServer = new MCPServer
            {
                Name = request.Name,
                Description = request.Description,
                Configuration = request.Configuration,
                Tags = request.Tags,
                Metadata = request.Metadata,
                Status = MCPServerStatus.Stopped,
                Tenant = tenantCode,
                CreatedByUser = new User { Id = userId }
            };

            var createdServer = await _mcpServerRepository.AddAsync(mcpServer);
            await _mcpServerRepository.SaveChangesAsync();

            _logger.LogInformation("Created MCP server: {ServerName} for tenant: {TenantCode}", request.Name, tenantCode);
            return createdServer;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating MCP server: {ServerName} for tenant: {TenantCode}", request.Name, tenantCode);
            throw;
        }
    }

    public async Task<MCPServer?> GetServerAsync(Guid serverId, string tenantCode)
    {
        return await _mcpServerRepository.GetByIdAsync(serverId);
    }

    public async Task<List<MCPServer>> GetServersAsync(string tenantCode, Guid userId)
    {
        return await _mcpServerRepository.GetAll()
            .Where(s => s.Tenant == tenantCode && !s.IsDeleted)
            .ToListAsync();
    }

    public async Task<MCPServer> UpdateServerAsync(Guid serverId, UpdateMCPServerRequest request, string tenantCode, Guid userId)
    {
        var server = await _mcpServerRepository.GetByIdAsync(serverId);
        if (server == null)
            throw new InvalidOperationException($"MCP server {serverId} not found");

        // Update properties if provided
        if (!string.IsNullOrEmpty(request.Name))
            server.Name = request.Name;

        if (!string.IsNullOrEmpty(request.Description))
            server.Description = request.Description;

        if (request.Configuration != null)
            server.Configuration = request.Configuration;

        if (request.Tags != null)
            server.Tags = request.Tags;

        if (request.Metadata != null)
            server.Metadata = request.Metadata;

        server.UpdatedAt = DateTime.UtcNow;
        server.UpdatedByUser = new User { Id = userId };

        await _mcpServerRepository.SaveChangesAsync();

        _logger.LogInformation("Updated MCP server: {ServerId} for tenant: {TenantCode}", serverId, tenantCode);
        return server;
    }

    public async Task<bool> DeleteServerAsync(Guid serverId, string tenantCode, Guid userId)
    {
        var server = await _mcpServerRepository.GetByIdAsync(serverId);
        if (server == null)
            return false;

        // Stop server if running
        if (server.Status == MCPServerStatus.Running)
            await StopServerAsync(serverId, tenantCode, userId);

        server.IsDeleted = true;
        server.DeletedAt = DateTime.UtcNow;
        server.DeletedByUser = new User { Id = userId };

        await _mcpServerRepository.SaveChangesAsync();

        _logger.LogInformation("Deleted MCP server: {ServerId} for tenant: {TenantCode}", serverId, tenantCode);
        return true;
    }

    public async Task<bool> StartServerAsync(Guid serverId, string tenantCode, Guid userId)
    {
        var server = await _mcpServerRepository.GetByIdAsync(serverId);
        if (server == null)
            return false;

        try
        {
            // Simulate server startup
            await Task.Delay(1000); // Simulate startup time

            server.Status = MCPServerStatus.Running;
            server.StartedAt = DateTime.UtcNow;
            server.UpdatedAt = DateTime.UtcNow;
            server.UpdatedByUser = new User { Id = userId };

            _activeServers[serverId] = server;
            await _mcpServerRepository.SaveChangesAsync();

            _logger.LogInformation("Started MCP server: {ServerId} for tenant: {TenantCode}", serverId, tenantCode);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting MCP server: {ServerId} for tenant: {TenantCode}", serverId, tenantCode);
            return false;
        }
    }

    public async Task<bool> StopServerAsync(Guid serverId, string tenantCode, Guid userId)
    {
        var server = await _mcpServerRepository.GetByIdAsync(serverId);
        if (server == null)
            return false;

        try
        {
            // Simulate server shutdown
            await Task.Delay(500); // Simulate shutdown time

            server.Status = MCPServerStatus.Stopped;
            server.StoppedAt = DateTime.UtcNow;
            server.UpdatedAt = DateTime.UtcNow;
            server.UpdatedByUser = new User { Id = userId };

            _activeServers.Remove(serverId);
            await _mcpServerRepository.SaveChangesAsync();

            _logger.LogInformation("Stopped MCP server: {ServerId} for tenant: {TenantCode}", serverId, tenantCode);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping MCP server: {ServerId} for tenant: {TenantCode}", serverId, tenantCode);
            return false;
        }
    }

    #endregion

    #region Tool Execution

    public async Task<MCPToolExecution> ExecuteToolAsync(Guid toolId, string functionName, Dictionary<string, object> parameters, string tenantCode, Guid userId)
    {
        var tool = await _mcpToolRepository.GetByIdAsync(toolId);
        if (tool == null)
            throw new InvalidOperationException($"MCP tool {toolId} not found");

        var execution = new MCPToolExecution
        {
            ToolId = toolId,
            FunctionName = functionName,
            Parameters = JsonConvert.SerializeObject(parameters),
            Status = MCPToolExecutionStatus.Running,
            StartedAt = DateTime.UtcNow,
            Tenant = tenantCode,
            CreatedByUser = new User { Id = userId }
        };

        var createdExecution = await _executionRepository.AddAsync(execution);
        await _executionRepository.SaveChangesAsync();

        try
        {
            // Execute the tool function
            var result = await ExecuteToolFunctionAsync(tool, functionName, parameters);
            
            execution.Status = MCPToolExecutionStatus.Completed;
            execution.CompletedAt = DateTime.UtcNow;
            execution.Result = JsonConvert.SerializeObject(result);
            execution.ExecutionTime = execution.CompletedAt.Value - execution.StartedAt;

            await _executionRepository.SaveChangesAsync();

            _logger.LogInformation("Executed MCP tool: {ToolId}, function: {FunctionName} for tenant: {TenantCode}", 
                toolId, functionName, tenantCode);

            return execution;
        }
        catch (Exception ex)
        {
            execution.Status = MCPToolExecutionStatus.Failed;
            execution.CompletedAt = DateTime.UtcNow;
            execution.Error = ex.Message;
            execution.ExecutionTime = execution.CompletedAt.Value - execution.StartedAt;

            await _executionRepository.SaveChangesAsync();

            _logger.LogError(ex, "Error executing MCP tool: {ToolId}, function: {FunctionName} for tenant: {TenantCode}", 
                toolId, functionName, tenantCode);
            throw;
        }
    }

    public async Task<MCPToolExecution?> GetExecutionAsync(Guid executionId, string tenantCode)
    {
        return await _executionRepository.GetByIdAsync(executionId);
    }

    public async Task<List<MCPToolExecution>> GetExecutionHistoryAsync(Guid toolId, string tenantCode, Guid userId, int limit = 100)
    {
        return await _executionRepository.GetAll()
            .Where(e => e.ToolId == toolId && e.Tenant == tenantCode && !e.IsDeleted)
            .OrderByDescending(e => e.StartedAt)
            .Take(limit)
            .ToListAsync();
    }

    #endregion

    #region Tool Functions and Resources

    public async Task<List<MCPToolFunction>> GetToolFunctionsAsync(Guid toolId, string tenantCode)
    {
        var tool = await _mcpToolRepository.GetByIdAsync(toolId);
        return tool?.Functions ?? new List<MCPToolFunction>();
    }

    public async Task<MCPToolFunction?> GetToolFunctionAsync(Guid toolId, string functionName, string tenantCode)
    {
        var tool = await _mcpToolRepository.GetByIdAsync(toolId);
        return tool?.Functions?.FirstOrDefault(f => f.Name == functionName);
    }

    #endregion

    #region Permissions and Security

    public async Task<MCPToolPermission> GetToolPermissionAsync(Guid toolId, Guid userId, string tenantCode)
    {
        // In a real implementation, this would check actual permissions
        // For now, return a default permission
        return new MCPToolPermission
        {
            ToolId = toolId,
            UserId = userId,
            Permissions = new List<string> { "read", "execute" },
            Tenant = tenantCode,
            CreatedAt = DateTime.UtcNow
        };
    }

    public async Task<bool> GrantToolPermissionAsync(Guid toolId, Guid userId, List<string> permissions, string tenantCode, Guid grantedBy)
    {
        // In a real implementation, this would update actual permissions
        _logger.LogInformation("Granted permissions {Permissions} for user {UserId} on tool {ToolId}", 
            string.Join(", ", permissions), userId, toolId);
        return true;
    }

    public async Task<bool> RevokeToolPermissionAsync(Guid toolId, Guid userId, string tenantCode, Guid revokedBy)
    {
        // In a real implementation, this would update actual permissions
        _logger.LogInformation("Revoked permissions for user {UserId} on tool {ToolId}", userId, toolId);
        return true;
    }

    #endregion

    #region MCP Communication

    public async Task<MCPMessage> SendMessageAsync(Guid toolId, MCPMessage message, string tenantCode)
    {
        var tool = await _mcpToolRepository.GetByIdAsync(toolId);
        if (tool == null)
            throw new InvalidOperationException($"MCP tool {toolId} not found");

        // Process the message and generate a response
        var response = await ProcessMCPMessageAsync(tool, message);
        
        _logger.LogInformation("Sent MCP message to tool: {ToolId} for tenant: {TenantCode}", toolId, tenantCode);
        return response;
    }

    public async Task<MCPToolResult> ProcessToolCallAsync(MCPToolCall toolCall, string tenantCode, Guid userId)
    {
        try
        {
            var tool = await _mcpToolRepository.GetByIdAsync(toolCall.ToolId);
            if (tool == null)
                throw new InvalidOperationException($"MCP tool {toolCall.ToolId} not found");

            // Process the tool call
            var result = await ExecuteToolFunctionAsync(tool, toolCall.FunctionName, toolCall.Parameters);

            return new MCPToolResult
            {
                ToolId = toolCall.ToolId,
                FunctionName = toolCall.FunctionName,
                Result = result,
                Status = "success",
                ExecutionTime = TimeSpan.FromMilliseconds(100), // Simulated
                Tenant = tenantCode,
                CreatedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing tool call for tool: {ToolId}", toolCall.ToolId);
            
            return new MCPToolResult
            {
                ToolId = toolCall.ToolId,
                FunctionName = toolCall.FunctionName,
                Result = null,
                Status = "error",
                Error = ex.Message,
                ExecutionTime = TimeSpan.Zero,
                Tenant = tenantCode,
                CreatedAt = DateTime.UtcNow
            };
        }
    }

    #endregion

    #region Tool Discovery and Health

    public async Task<List<MCPTool>> DiscoverToolsAsync(string tenantCode, Guid userId)
    {
        // Return marketplace tools that are available
        var marketplaceTools = new List<MCPTool>();
        
        foreach (var tool in _marketplaceTools.Values.OfType<MCPTool>())
        {
            if (tool.IsPublic || tool.Tenant == tenantCode)
            {
                marketplaceTools.Add(tool);
            }
        }

        return marketplaceTools;
    }

    public async Task<bool> TestToolConnectionAsync(Guid toolId, string tenantCode)
    {
        var tool = await _mcpToolRepository.GetByIdAsync(toolId);
        if (tool == null)
            return false;

        try
        {
            // Simulate connection test
            await Task.Delay(500);
            
            // In a real implementation, this would actually test the connection
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing connection for tool: {ToolId}", toolId);
            return false;
        }
    }

    public async Task<MCPToolPerformance> GetToolPerformanceAsync(Guid toolId, string metricName, DateTime from, DateTime to, string tenantCode)
    {
        var executions = await _executionRepository.GetAll()
            .Where(e => e.ToolId == toolId && 
                       e.Tenant == tenantCode && 
                       e.StartedAt >= from && 
                       e.StartedAt <= to &&
                       !e.IsDeleted)
            .ToListAsync();

        var performance = new MCPToolPerformance
        {
            ToolId = toolId,
            MetricName = metricName,
            PeriodStart = from,
            PeriodEnd = to,
            TotalExecutions = executions.Count,
            SuccessfulExecutions = executions.Count(e => e.Status == MCPToolExecutionStatus.Completed),
            FailedExecutions = executions.Count(e => e.Status == MCPToolExecutionStatus.Failed),
            AverageExecutionTime = executions.Any() ? executions.Average(e => e.ExecutionTime?.TotalMilliseconds ?? 0) : 0,
            TotalExecutionTime = executions.Sum(e => e.ExecutionTime?.TotalMilliseconds ?? 0),
            SuccessRate = executions.Any() ? (double)executions.Count(e => e.Status == MCPToolExecutionStatus.Completed) / executions.Count : 0,
            Tenant = tenantCode,
            CreatedAt = DateTime.UtcNow
        };

        return performance;
    }

    #endregion

    #region Helper Methods

    private async Task<object> ExecuteToolFunctionAsync(MCPTool tool, string functionName, Dictionary<string, object> parameters)
    {
        // Simulate tool execution based on tool type
        await Task.Delay(100); // Simulate execution time

        return tool.Type switch
        {
            MCPToolType.DataProcessor => ProcessDataFunction(functionName, parameters),
            MCPToolType.Communication => ProcessCommunicationFunction(functionName, parameters),
            MCPToolType.Analytics => ProcessAnalyticsFunction(functionName, parameters),
            MCPToolType.Integration => ProcessIntegrationFunction(functionName, parameters),
            _ => ProcessGenericFunction(functionName, parameters)
        };
    }

    private object ProcessDataFunction(string functionName, Dictionary<string, object> parameters)
    {
        return functionName switch
        {
            "process_csv" => new { processed_rows = 1000, output_format = "json" },
            "validate_data" => new { valid_records = 950, invalid_records = 50, validation_errors = new[] { "Missing required field", "Invalid format" } },
            "transform_data" => new { transformation_applied = true, output_schema = "new_schema_v2" },
            _ => new { message = "Data processing function executed", function = functionName }
        };
    }

    private object ProcessCommunicationFunction(string functionName, Dictionary<string, object> parameters)
    {
        return functionName switch
        {
            "send_notification" => new { sent = true, recipients = 5, delivery_status = "delivered" },
            "schedule_meeting" => new { scheduled = true, meeting_id = Guid.NewGuid().ToString(), participants = 8 },
            "send_email" => new { sent = true, message_id = Guid.NewGuid().ToString(), status = "queued" },
            _ => new { message = "Communication function executed", function = functionName }
        };
    }

    private object ProcessAnalyticsFunction(string functionName, Dictionary<string, object> parameters)
    {
        return functionName switch
        {
            "generate_report" => new { report_id = Guid.NewGuid().ToString(), format = "pdf", pages = 15 },
            "analyze_trends" => new { trends_found = 3, confidence_score = 0.87, insights = new[] { "Growth trend detected", "Seasonal pattern identified" } },
            "calculate_metrics" => new { kpi_score = 85.7, benchmark = 80.0, status = "above_target" },
            _ => new { message = "Analytics function executed", function = functionName }
        };
    }

    private object ProcessIntegrationFunction(string functionName, Dictionary<string, object> parameters)
    {
        return functionName switch
        {
            "sync_data" => new { synced_records = 2500, sync_status = "completed", last_sync = DateTime.UtcNow },
            "webhook_call" => new { webhook_sent = true, response_code = 200, response_time = 150 },
            "api_integration" => new { api_calls = 10, success_rate = 1.0, average_response_time = 200 },
            _ => new { message = "Integration function executed", function = functionName }
        };
    }

    private object ProcessGenericFunction(string functionName, Dictionary<string, object> parameters)
    {
        return new { message = "Generic function executed", function = functionName, parameters = parameters };
    }

    private async Task<MCPMessage> ProcessMCPMessageAsync(MCPTool tool, MCPMessage message)
    {
        // Simulate message processing
        await Task.Delay(100);

        return new MCPMessage
        {
            Id = Guid.NewGuid().ToString(),
            Type = "response",
            Content = $"Processed message for tool {tool.Name}: {message.Content}",
            Timestamp = DateTime.UtcNow,
            Metadata = new Dictionary<string, object>
            {
                ["tool_name"] = tool.Name,
                ["processing_time"] = 100
            }
        };
    }

    private Dictionary<string, object> InitializeMarketplaceTools()
    {
        var tools = new Dictionary<string, object>();

        // Data Processing Tools
        tools["csv_processor"] = new MCPTool
        {
            Id = Guid.NewGuid(),
            Name = "csv_processor",
            DisplayName = "CSV Data Processor",
            Description = "Advanced CSV processing with validation and transformation capabilities",
            Type = MCPToolType.DataProcessor,
            Functions = new List<MCPToolFunction>
            {
                new MCPToolFunction { Name = "process_csv", Description = "Process CSV files", Parameters = new List<MCPToolParameter>() },
                new MCPToolFunction { Name = "validate_data", Description = "Validate data integrity", Parameters = new List<MCPToolParameter>() },
                new MCPToolFunction { Name = "transform_data", Description = "Transform data format", Parameters = new List<MCPToolParameter>() }
            },
            Tags = new List<string> { "data", "csv", "processing", "validation" },
            IsPublic = true,
            SupportedUseCases = new List<string> { "data_import", "data_cleaning", "data_transformation" },
            SupportedFormats = new List<string> { "csv", "json", "xml" },
            Version = "1.2.0",
            Author = "DataTools Inc.",
            License = "MIT",
            Status = MCPToolStatus.Active
        };

        // Communication Tools
        tools["notification_service"] = new MCPTool
        {
            Id = Guid.NewGuid(),
            Name = "notification_service",
            DisplayName = "Notification Service",
            Description = "Multi-channel notification delivery service",
            Type = MCPToolType.Communication,
            Functions = new List<MCPToolFunction>
            {
                new MCPToolFunction { Name = "send_notification", Description = "Send notifications", Parameters = new List<MCPToolParameter>() },
                new MCPToolFunction { Name = "schedule_meeting", Description = "Schedule meetings", Parameters = new List<MCPToolParameter>() },
                new MCPToolFunction { Name = "send_email", Description = "Send emails", Parameters = new List<MCPToolParameter>() }
            },
            Tags = new List<string> { "communication", "notifications", "email", "meetings" },
            IsPublic = true,
            SupportedUseCases = new List<string> { "user_notifications", "meeting_scheduling", "email_campaigns" },
            SupportedFormats = new List<string> { "email", "sms", "push", "webhook" },
            Version = "2.1.0",
            Author = "CommTools Ltd.",
            License = "Apache 2.0",
            Status = MCPToolStatus.Active
        };

        // Analytics Tools
        tools["business_intelligence"] = new MCPTool
        {
            Id = Guid.NewGuid(),
            Name = "business_intelligence",
            DisplayName = "Business Intelligence Suite",
            Description = "Comprehensive business analytics and reporting",
            Type = MCPToolType.Analytics,
            Functions = new List<MCPToolFunction>
            {
                new MCPToolFunction { Name = "generate_report", Description = "Generate reports", Parameters = new List<MCPToolParameter>() },
                new MCPToolFunction { Name = "analyze_trends", Description = "Analyze trends", Parameters = new List<MCPToolParameter>() },
                new MCPToolFunction { Name = "calculate_metrics", Description = "Calculate KPIs", Parameters = new List<MCPToolParameter>() }
            },
            Tags = new List<string> { "analytics", "bi", "reporting", "kpi" },
            IsPublic = true,
            SupportedUseCases = new List<string> { "performance_monitoring", "trend_analysis", "reporting" },
            SupportedFormats = new List<string> { "pdf", "excel", "dashboard", "api" },
            Version = "3.0.1",
            Author = "Analytics Corp.",
            License = "Commercial",
            Status = MCPToolStatus.Active
        };

        // Integration Tools
        tools["api_integrator"] = new MCPTool
        {
            Id = Guid.NewGuid(),
            Name = "api_integrator",
            DisplayName = "API Integration Hub",
            Description = "Connect and integrate with external APIs and services",
            Type = MCPToolType.Integration,
            Functions = new List<MCPToolFunction>
            {
                new MCPToolFunction { Name = "sync_data", Description = "Sync data", Parameters = new List<MCPToolParameter>() },
                new MCPToolFunction { Name = "webhook_call", Description = "Call webhooks", Parameters = new List<MCPToolParameter>() },
                new MCPToolFunction { Name = "api_integration", Description = "Integrate APIs", Parameters = new List<MCPToolParameter>() }
            },
            Tags = new List<string> { "integration", "api", "webhook", "sync" },
            IsPublic = true,
            SupportedUseCases = new List<string> { "data_synchronization", "webhook_management", "api_integration" },
            SupportedFormats = new List<string> { "rest", "graphql", "soap", "webhook" },
            Version = "1.5.2",
            Author = "IntegrationWorks",
            License = "GPL v3",
            Status = MCPToolStatus.Active
        };

        return tools;
    }

    #endregion
}
