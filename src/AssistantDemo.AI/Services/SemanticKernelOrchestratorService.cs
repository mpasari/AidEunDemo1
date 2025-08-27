using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using AssistantDemo.AI.Interfaces;
using AssistantDemo.AI.Models;
using AssistantDemo.Core.Entities;
using AssistantDemo.AI.Tools;
using Newtonsoft.Json;
using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.AI.Services;

/// <summary>
/// Enhanced AI orchestration service using Semantic Kernel for intelligent planning and execution
/// </summary>
public class SemanticKernelOrchestratorService : ISemanticKernelOrchestrator
{
    private readonly ILogger<SemanticKernelOrchestratorService> _logger;
    private readonly IOptions<SemanticKernelOptions> _semanticKernelOptions;
    private readonly IOptions<CachingOptions> _cachingOptions;
    private readonly IOptions<OrchestrationOptions> _orchestrationOptions;
    private readonly IMemoryCache _memoryCache;
    private readonly IExecutionAnalyticsRepository _analyticsRepository;
    private readonly Dictionary<string, Kernel> _kernels;
    private readonly Dictionary<string, Dictionary<string, object>> _registeredTools;
    private readonly Dictionary<Guid, ExecutionContext> _activeExecutions;
    private readonly Dictionary<Guid, ExecutionState> _executionStates;

    public SemanticKernelOrchestratorService(
        ILogger<SemanticKernelOrchestratorService> logger,
        IOptions<SemanticKernelOptions> semanticKernelOptions,
        IOptions<CachingOptions> cachingOptions,
        IOptions<OrchestrationOptions> orchestrationOptions,
        IMemoryCache memoryCache,
        IExecutionAnalyticsRepository analyticsRepository)
    {
        _logger = logger;
        _semanticKernelOptions = semanticKernelOptions;
        _cachingOptions = cachingOptions;
        _orchestrationOptions = orchestrationOptions;
        _memoryCache = memoryCache;
        _analyticsRepository = analyticsRepository;
        _kernels = new Dictionary<string, Kernel>();
        _registeredTools = new Dictionary<string, Dictionary<string, object>>();
        _activeExecutions = new Dictionary<Guid, ExecutionContext>();
        _executionStates = new Dictionary<Guid, ExecutionState>();
    }

    public async Task<AIResponse> ProcessUserInputAsync(string userInput, string tenantCode, Guid userId)
    {
        var startTime = DateTime.UtcNow;
        var context = await BuildConversationContextAsync(tenantCode, userId);
        
        return await ProcessUserInputWithSemanticKernelAsync(userInput, tenantCode, userId, context);
    }

    public async Task<AIResponse> ProcessUserInputWithSemanticKernelAsync(string userInput, string tenantCode, Guid userId, ConversationContext? context = null)
    {
        var startTime = DateTime.UtcNow;
        
        try
        {
            _logger.LogInformation("Processing user input with Semantic Kernel: {UserInput} for tenant: {TenantCode}", userInput, tenantCode);

            // Build or use provided conversation context
            var conversationContext = context ?? await BuildConversationContextAsync(tenantCode, userId);
            
            // Get or create Semantic Kernel instance
            var kernel = await GetOrCreateKernelAsync(tenantCode, null, "reasoning");
            
            // Classify intent using Semantic Kernel
            var intent = await ClassifyIntentWithSemanticKernelAsync(userInput, tenantCode, userId, conversationContext);
            
            // Generate intelligent plan
            var plan = await GenerateIntelligentPlanAsync(userInput, intent, tenantCode, userId, conversationContext);
            
            // Execute plan with Semantic Kernel
            var executionResult = await ExecutePlanWithSemanticKernelAsync(plan, tenantCode, userId);
            
            // Update conversation context
            var updatedContext = await UpdateConversationContextAsync(conversationContext, userInput, "user");
            
            // Generate response
            var response = await GenerateAIResponseAsync(userInput, intent, plan, executionResult, startTime, updatedContext);
            
            _logger.LogInformation("Successfully processed user input with Semantic Kernel in {ProcessingTime}ms", 
                response.ProcessingTime.TotalMilliseconds);
            
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing user input with Semantic Kernel: {UserInput}", userInput);
            return CreateErrorResponse(userInput, startTime, ex.Message);
        }
    }

    public async Task<AIResponse> ContinueExecutionAsync(Guid executionId, string? humanInput = null)
    {
        try
        {
            _logger.LogInformation("Continuing execution: {ExecutionId}", executionId);

            if (!_activeExecutions.TryGetValue(executionId, out var context))
            {
                throw new InvalidOperationException($"Execution {executionId} not found");
            }

            if (humanInput != null)
            {
                // Update context with human input
                context.Variables["humanInput"] = humanInput;
                context.Results["humanInput"] = humanInput;
            }

            // Continue execution logic here
            // This would involve resuming the plan execution from where it left off
            
            return new AIResponse
            {
                ResponseId = Guid.NewGuid(),
                UserInput = humanInput ?? "Continuing execution",
                Response = "Execution continued successfully",
                CreatedAt = DateTime.UtcNow,
                ProcessingTime = TimeSpan.Zero,
                TotalCost = 0.0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error continuing execution: {ExecutionId}", executionId);
            throw;
        }
    }

    public async Task<ExecutionStatus> GetStatusAsync(Guid executionId)
    {
        if (_activeExecutions.TryGetValue(executionId, out var context))
        {
            // Return current execution status
            return ExecutionStatus.Running; // Simplified for now
        }
        
        return ExecutionStatus.NotFound;
    }

    public async Task<bool> CancelExecutionAsync(Guid executionId)
    {
        try
        {
            if (_activeExecutions.TryGetValue(executionId, out var context))
            {
                _activeExecutions.Remove(executionId);
                _logger.LogInformation("Execution cancelled: {ExecutionId}", executionId);
                return true;
            }
            
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling execution: {ExecutionId}", executionId);
            return false;
        }
    }

    public async Task<Kernel> GetOrCreateKernelAsync(string tenantCode, string? modelName = null, string? purpose = null)
    {
        var cacheKey = $"{tenantCode}:{modelName}:{purpose}";
        
        if (_kernels.TryGetValue(cacheKey, out var existingKernel))
        {
            return existingKernel;
        }

        // Get the best model for the purpose if specified
        string selectedModel = modelName ?? _semanticKernelOptions.Value.DefaultModel;
        string selectedProvider = _semanticKernelOptions.Value.DefaultProvider;
        
        if (!string.IsNullOrEmpty(purpose))
        {
            // Use AI model registry to get the best model for the purpose
            var bestModel = await GetBestModelForPurposeAsync(purpose);
            if (bestModel != null)
            {
                selectedModel = bestModel.Name;
                selectedProvider = GetProviderForModel(selectedModel);
            }
        }

        Kernel kernel = await CreateKernelForProviderAsync(selectedProvider, selectedModel, tenantCode);
        
        if (kernel != null)
        {
            _kernels[cacheKey] = kernel;
            _logger.LogInformation("Created new Semantic Kernel for tenant: {TenantCode} with provider: {Provider} and model: {Model}", 
                tenantCode, selectedProvider, selectedModel);
        }
        
        return kernel;
    }

    private async Task<AIModelInfo?> GetBestModelForPurposeAsync(string purpose)
    {
        // This would integrate with the AI model registry service
        // For now, return a default model based on purpose
        return purpose switch
        {
            ModelPurposes.Reasoning => new AIModelInfo { Name = "gpt-4o", DisplayName = "GPT-4 Omni" },
            ModelPurposes.Planning => new AIModelInfo { Name = "gpt-4o", DisplayName = "GPT-4 Omni" },
            ModelPurposes.Embedding => new AIModelInfo { Name = "text-embedding-3-large", DisplayName = "Text Embedding 3 Large" },
            ModelPurposes.ImageGeneration => new AIModelInfo { Name = "dall-e-3", DisplayName = "DALL-E 3" },
            ModelPurposes.Summarization => new AIModelInfo { Name = "gpt-4o-mini", DisplayName = "GPT-4 Omni Mini" },
            ModelPurposes.Conversation => new AIModelInfo { Name = "gpt-4o-mini", DisplayName = "GPT-4 Omni Mini" },
            _ => new AIModelInfo { Name = "gpt-4o", DisplayName = "GPT-4 Omni" }
        };
    }

    private string GetProviderForModel(string modelName)
    {
        return modelName switch
        {
            var m when m.StartsWith("gpt-") || m.StartsWith("text-embedding-") || m.StartsWith("dall-") => "OpenAI",
            var m when m.StartsWith("gemini-") => "Google",
            var m when m.StartsWith("claude-") => "Anthropic",
            var m when m.StartsWith("llama-") => "Meta",
            _ => "OpenAI"
        };
    }

    private async Task<Kernel> CreateKernelForProviderAsync(string provider, string model, string tenantCode)
    {
        try
        {
            var options = _semanticKernelOptions.Value;
            
            switch (provider.ToLower())
            {
                case "openai":
                    if (options.Providers.TryGetValue("OpenAI", out var openAIOptions))
                    {
                        return Kernel.CreateBuilder()
                            .AddOpenAIChatCompletion(model, openAIOptions.ApiKey)
                            .Build();
                    }
                    break;
                    
                case "azureopenai":
                    if (options.Providers.TryGetValue("AzureOpenAI", out var azureOptions))
                    {
                        return Kernel.CreateBuilder()
                            .AddAzureOpenAIChatCompletion(model, azureOptions.Endpoint, azureOptions.ApiKey)
                            .Build();
                    }
                    break;
                    
                case "google":
                    // Add Google Gemini support when available
                    _logger.LogWarning("Google Gemini support not yet implemented for model: {Model}", model);
                    break;
                    
                case "anthropic":
                    // Add Anthropic Claude support when available
                    _logger.LogWarning("Anthropic Claude support not yet implemented for model: {Model}", model);
                    break;
                    
                case "meta":
                    // Add Meta Llama support when available
                    _logger.LogWarning("Meta Llama support not yet implemented for model: {Model}", model);
                    break;
                    
                default:
                    _logger.LogWarning("Provider {Provider} not supported, falling back to OpenAI", provider);
                    break;
            }
            
            // Fallback to OpenAI
            if (options.Providers.TryGetValue("OpenAI", out var fallbackOptions))
            {
                return Kernel.CreateBuilder()
                    .AddOpenAIChatCompletion("gpt-4o-mini", fallbackOptions.ApiKey)
                    .Build();
            }
            
            throw new NotSupportedException($"No supported providers available for tenant: {tenantCode}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating kernel for provider: {Provider} and model: {Model}", provider, model);
            throw;
        }
    }

    public async Task<bool> RegisterToolAsync(string tenantCode, string toolName, object toolInstance)
    {
        try
        {
            if (!_registeredTools.ContainsKey(tenantCode))
            {
                _registeredTools[tenantCode] = new Dictionary<string, object>();
            }

            _registeredTools[tenantCode][toolName] = toolInstance;
            _logger.LogInformation("Registered tool {ToolName} for tenant {TenantCode}", toolName, tenantCode);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering tool {ToolName} for tenant {TenantCode}", toolName, tenantCode);
            return false;
        }
    }

    public async Task<List<string>> GetAvailableToolsAsync(string tenantCode)
    {
        if (_registeredTools.TryGetValue(tenantCode, out var tools))
        {
            return tools.Keys.ToList();
        }
        
        return new List<string>();
    }

    public async Task<object?> InvokeToolAsync(string tenantCode, string toolName, Dictionary<string, object> parameters)
    {
        try
        {
            if (_registeredTools.TryGetValue(tenantCode, out var tools) && tools.TryGetValue(toolName, out var tool))
            {
                // Invoke the tool using reflection or other mechanism
                _logger.LogInformation("Invoking tool {ToolName} for tenant {TenantCode}", toolName, tenantCode);
                return tool; // Simplified for now
            }
            
            _logger.LogWarning("Tool {ToolName} not found for tenant {TenantCode}", toolName, tenantCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invoking tool {ToolName} for tenant {TenantCode}", toolName, tenantCode);
            return null;
        }
    }

    // Additional methods will be implemented in subsequent parts...
    public async Task<ConversationContext> BuildConversationContextAsync(string tenantCode, Guid userId, int maxMessages = 50)
    {
        // Implementation will be added
        return new ConversationContext
        {
            ConversationId = Guid.NewGuid(),
            TenantCode = tenantCode,
            UserId = userId,
            RecentMessages = new List<ConversationMessage>(),
            SummarizedHistory = "",
            ContextVariables = new Dictionary<string, object>(),
            AvailableTools = await GetAvailableToolsAsync(tenantCode),
            LastActivity = DateTime.UtcNow,
            TotalMessages = 0,
            TokenCount = 0
        };
    }

    public async Task<string> SummarizeConversationWithAIAsync(List<ConversationMessage> messages, int maxTokens = 1000)
    {
        // Implementation will be added
        return "Conversation summary placeholder";
    }

    public async Task<ConversationContext> UpdateConversationContextAsync(ConversationContext context, string newMessage, string role)
    {
        // Implementation will be added
        return context;
    }

    public async Task<IntentResult> ClassifyIntentWithSemanticKernelAsync(string userInput, string tenantCode, Guid userId, ConversationContext context)
    {
        try
        {
            var cacheKey = $"intent:{tenantCode}:{ComputeContentHash(userInput)}";
            
            // Check cache first for fast intent matching
            if (_memoryCache.TryGetValue(cacheKey, out IntentResult cachedIntent))
            {
                _logger.LogInformation("Intent classification cache hit for user input: {UserInput}", userInput);
                return cachedIntent;
            }

            var kernel = await GetOrCreateKernelAsync(tenantCode);
            
            // Create intent classification prompt with conversation context
            var intentPrompt = CreateIntentClassificationPrompt(userInput, context);
            
            var intentResult = await kernel.InvokePromptAsync(intentPrompt);
            var intentText = intentResult.GetValue<string>() ?? "general";
            
            // Parse intent and confidence from AI response
            var parsedIntent = ParseIntentFromAIResponse(intentText, userInput);
            
            // Cache the result for fast future matching
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _cachingOptions.Value.DefaultExpiration,
                SlidingExpiration = TimeSpan.FromMinutes(10)
            };
            _memoryCache.Set(cacheKey, parsedIntent, cacheOptions);
            
            _logger.LogInformation("Intent classified using Semantic Kernel: {IntentType} with confidence {Confidence}", 
                parsedIntent.IntentType, parsedIntent.Confidence);
            
            return parsedIntent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error classifying intent with Semantic Kernel: {UserInput}", userInput);
            return new IntentResult
            {
                IntentType = "general",
                Confidence = 0.5,
                Reasoning = "Fallback intent due to classification error",
                RequiresHumanInput = false,
                EstimatedExecutionTime = TimeSpan.FromSeconds(30)
            };
        }
    }

    public async Task<List<ToolMatch>> IdentifyToolsWithSemanticKernelAsync(string userInput, IntentResult intent, string tenantCode)
    {
        try
        {
            var cacheKey = $"tools:{tenantCode}:{ComputeContentHash(userInput + intent.IntentType)}";
            
            // Check cache for tool identification
            if (_memoryCache.TryGetValue(cacheKey, out List<ToolMatch> cachedTools))
            {
                _logger.LogInformation("Tool identification cache hit for intent: {IntentType}", intent.IntentType);
                return cachedTools;
            }

            var kernel = await GetOrCreateKernelAsync(tenantCode);
            var availableTools = await GetAvailableToolsAsync(tenantCode);
            
            // Create tool identification prompt
            var toolPrompt = CreateToolIdentificationPrompt(userInput, intent, availableTools);
            
            var toolResult = await kernel.InvokePromptAsync(toolPrompt);
            var toolText = toolResult.GetValue<string>() ?? "";
            
            // Parse tool matches from AI response
            var toolMatches = ParseToolMatchesFromAIResponse(toolText, availableTools, intent);
            
            // Cache the result
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _cachingOptions.Value.DefaultExpiration,
                SlidingExpiration = TimeSpan.FromMinutes(10)
            };
            _memoryCache.Set(cacheKey, toolMatches, cacheOptions);
            
            _logger.LogInformation("Identified {ToolCount} tools using Semantic Kernel for intent: {IntentType}", 
                toolMatches.Count, intent.IntentType);
            
            return toolMatches;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error identifying tools with Semantic Kernel: {UserInput}", userInput);
            return new List<ToolMatch>();
        }
    }

    public async Task<double> CalculateIntentConfidenceWithAIAsync(string userInput, IntentResult intent, ConversationContext context)
    {
        // Implementation will be added
        return 0.8;
    }

    public async Task<ExecutionPlan> GenerateIntelligentPlanAsync(string userInput, IntentResult intent, string tenantCode, Guid userId, ConversationContext context)
    {
        try
        {
            // Check for reusable plans first
            var reusablePlan = await FindReusablePlanAsync(tenantCode, userId, intent.IntentType, userInput);
            if (reusablePlan != null)
            {
                _logger.LogInformation("Found reusable plan for intent: {IntentType}", intent.IntentType);
                return await AdaptReusablePlanAsync(reusablePlan, userInput, context);
            }

            var kernel = await GetOrCreateKernelAsync(tenantCode);
            var availableTools = await GetAvailableToolsAsync(tenantCode);
            
            // Create plan generation prompt
            var planPrompt = CreatePlanGenerationPrompt(userInput, intent, availableTools, context);
            
            var planResult = await kernel.InvokePromptAsync(planPrompt);
            var planText = planResult.GetValue<string>() ?? "";
            
            // Parse plan from AI response
            var plan = ParsePlanFromAIResponse(planText, userInput, intent, context);
            
            // Validate and optimize the plan
            plan = await ValidateAndOptimizePlanAsync(plan, context);
            
            // Store the plan for future reuse
            await StorePlanForReuseAsync(plan, tenantCode, userId, intent.IntentType);
            
            _logger.LogInformation("Generated intelligent plan with {StepCount} steps for intent: {IntentType}", 
                plan.Steps.Count, intent.IntentType);
            
            return plan;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating intelligent plan: {UserInput}", userInput);
            return CreateFallbackPlan(userInput, intent, context);
        }
    }

    public async Task<ExecutionResult> ExecutePlanWithSemanticKernelAsync(ExecutionPlan plan, string tenantCode, Guid userId)
    {
        var executionId = Guid.NewGuid();
        var startTime = DateTime.UtcNow;
        var stepResults = new List<StepResult>();
        var errors = new List<string>();
        var executionContext = new ExecutionContext
        {
            ExecutionId = executionId,
            PlanId = plan.Id,
            TenantCode = tenantCode,
            UserId = userId,
            Variables = new Dictionary<string, object>(),
            Results = new Dictionary<string, object>(),
            StartTime = startTime
        };

        try
        {
            _logger.LogInformation("Starting plan execution: {PlanId} with {StepCount} steps", plan.Id, plan.Steps.Count);
            
            // Persist execution plan for analytics
            var executionPlanEntity = new ExecutionPlanEntity
            {
                Name = plan.Name,
                Description = plan.Description,
                PlanDefinition = plan.PlanDefinition,
                ConversationId = plan.ConversationId,
                IntentType = "execution", // This would come from the intent classification
                IntentConfidence = 1.0,
                Status = "Running",
                StartedAt = startTime,
                TotalSteps = plan.Steps.Count,
                Tenant = tenantCode,
                CreatedByUser = new User { Id = userId }
            };
            
            var persistedPlan = await _analyticsRepository.CreateExecutionPlanAsync(executionPlanEntity);
            
            // Execute steps based on their type and dependencies
            foreach (var step in plan.Steps.OrderBy(s => s.Order))
            {
                var stepResult = await ExecuteStepWithSemanticKernelAsync(step, executionContext);
                stepResults.Add(stepResult);
                
                // Update execution context with step results
                executionContext.Results[$"step_{step.Order}"] = stepResult.Result;
                executionContext.Variables[$"step_{step.Order}_output"] = stepResult.Result;
                
                // Handle conditional logic
                if (step.Condition != null && !EvaluateCondition(step.Condition, executionContext))
                {
                    _logger.LogInformation("Step {StepOrder} condition not met, skipping", step.Order);
                    continue;
                }
                
                // Handle human input requirements
                if (step.RequiresHumanInput)
                {
                    var humanInputResult = await HandleHumanInputAsync(executionId, step.HumanInputPrompt, step.Timeout);
                    if (humanInputResult.Status == ExecutionStatus.WaitingForHumanInput)
                    {
                        // Update plan status to waiting for human input
                        persistedPlan.Status = "WaitingForHumanInput";
                        await _analyticsRepository.UpdateExecutionPlanAsync(persistedPlan);
                        
                        return new ExecutionResult
                        {
                            ExecutionId = executionId,
                            Status = ExecutionStatus.WaitingForHumanInput,
                            StepResults = stepResults,
                            FinalResult = null,
                            Errors = errors,
                            TotalExecutionTime = DateTime.UtcNow - startTime,
                            TotalCost = stepResults.Sum(s => s.Cost),
                            CompletedAt = null,
                            RequiresHumanInput = true,
                            HumanInputPrompt = step.HumanInputPrompt
                        };
                    }
                }
                
                // Handle parallel execution for independent steps
                if (step.CanExecuteInParallel && step.Order < plan.Steps.Count - 1)
                {
                    var parallelSteps = plan.Steps.Where(s => s.CanExecuteInParallel && s.Order > step.Order).ToList();
                    if (parallelSteps.Any())
                    {
                        var parallelResult = await ExecuteStepsInParallelWithAIAsync(parallelSteps, executionContext);
                        stepResults.AddRange(parallelResult.StepResults);
                        break; // Exit loop as parallel steps handle remaining execution
                    }
                }
            }
            
            var totalExecutionTime = DateTime.UtcNow - startTime;
            var totalCost = stepResults.Sum(s => s.Cost);
            var totalTokens = stepResults.Sum(s => s.TokensConsumed);
            
            // Update plan with completion data
            persistedPlan.Status = "Completed";
            persistedPlan.CompletedAt = DateTime.UtcNow;
            persistedPlan.TotalExecutionTime = totalExecutionTime;
            persistedPlan.TotalCost = totalCost;
            persistedPlan.TotalTokens = totalTokens;
            persistedPlan.CompletedSteps = stepResults.Count(s => s.Status == ExecutionStatus.Completed);
            persistedPlan.FailedSteps = stepResults.Count(s => s.Status == ExecutionStatus.Failed);
            persistedPlan.SuccessRate = stepResults.Count > 0 ? (double)persistedPlan.CompletedSteps / stepResults.Count : 0.0;
            
            await _analyticsRepository.UpdateExecutionPlanAsync(persistedPlan);
            
            // Mark plan as successful for reuse
            await MarkPlanAsSuccessfulAsync(plan.Id, tenantCode, userId, totalExecutionTime, totalCost);
            
            _logger.LogInformation("Plan execution completed successfully in {ExecutionTime}ms", totalExecutionTime.TotalMilliseconds);
            
            return new ExecutionResult
            {
                ExecutionId = executionId,
                Status = ExecutionStatus.Completed,
                StepResults = stepResults,
                FinalResult = GenerateFinalResult(stepResults, executionContext),
                Errors = errors,
                TotalExecutionTime = totalExecutionTime,
                TotalCost = totalCost,
                CompletedAt = DateTime.UtcNow,
                RequiresHumanInput = false
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing plan: {PlanId}", plan.Id);
            errors.Add($"Execution error: {ex.Message}");
            
            // Update plan with failure data
            if (persistedPlan != null)
            {
                persistedPlan.Status = "Failed";
                persistedPlan.CompletedAt = DateTime.UtcNow;
                persistedPlan.TotalExecutionTime = DateTime.UtcNow - startTime;
                persistedPlan.TotalCost = stepResults.Sum(s => s.Cost);
                persistedPlan.ErrorMessage = ex.Message;
                persistedPlan.FailedSteps = stepResults.Count(s => s.Status == ExecutionStatus.Failed);
                
                await _analyticsRepository.UpdateExecutionPlanAsync(persistedPlan);
            }
            
            return new ExecutionResult
            {
                ExecutionId = executionId,
                Status = ExecutionStatus.Failed,
                StepResults = stepResults,
                FinalResult = null,
                Errors = errors,
                TotalExecutionTime = DateTime.UtcNow - startTime,
                TotalCost = stepResults.Sum(s => s.Cost),
                CompletedAt = DateTime.UtcNow,
                RequiresHumanInput = false
            };
        }
    }

    public async Task<ExecutionPlan> GeneratePlanWithSemanticKernelAsync(string userInput, IntentResult intent, string tenantCode, Guid userId, ConversationContext context)
    {
        return await GenerateIntelligentPlanAsync(userInput, intent, tenantCode, userId, context);
    }

    public async Task<ExecutionPlan> OptimizePlanWithAIAsync(ExecutionPlan plan, ExecutionContext context)
    {
        try
        {
            var kernel = await GetOrCreateKernelAsync(context.TenantCode);
            
            // Create optimization prompt
            var optimizationPrompt = CreatePlanOptimizationPrompt(plan, context);
            
            var optimizationResult = await kernel.InvokePromptAsync(optimizationPrompt);
            var optimizationText = optimizationResult.GetValue<string>() ?? "";
            
            // Parse optimization suggestions
            var optimizedPlan = ApplyOptimizationSuggestions(plan, optimizationText);
            
            _logger.LogInformation("Plan optimized successfully with {StepCount} steps", optimizedPlan.Steps.Count);
            
            return optimizedPlan;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error optimizing plan: {PlanId}", plan.Id);
            return plan; // Return original plan if optimization fails
        }
    }

    public async Task<PlanValidationResult> ValidatePlanWithAIAsync(ExecutionPlan plan, ExecutionContext context)
    {
        try
        {
            var kernel = await GetOrCreateKernelAsync(context.TenantCode);
            
            // Create validation prompt
            var validationPrompt = CreatePlanValidationPrompt(plan, context);
            
            var validationResult = await kernel.InvokePromptAsync(validationPrompt);
            var validationText = validationResult.GetValue<string>() ?? "";
            
            // Parse validation results
            var validationResultObj = ParseValidationResult(validationText, plan);
            
            _logger.LogInformation("Plan validation completed. Valid: {IsValid}, Issues: {IssueCount}", 
                validationResultObj.IsValid, validationResultObj.Issues.Count);
            
            return validationResultObj;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating plan: {PlanId}", plan.Id);
            return new PlanValidationResult
            {
                IsValid = false,
                Errors = new List<string> { $"Validation error: {ex.Message}" },
                Warnings = new List<string>(),
                Suggestions = new List<string>(),
                ValidationMetrics = new Dictionary<string, object>(),
                Issues = new List<PlanValidationIssue>(),
                Severity = PlanValidationSeverity.Error,
                Summary = "Plan validation failed due to error"
            };
        }
    }

    public async Task<ExecutionResult> ExecuteStepWithSemanticKernelAsync(PlanStep step, ExecutionContext context)
    {
        var stepStartTime = DateTime.UtcNow;
        var stepResult = new StepResult
        {
            Id = Guid.NewGuid(),
            StepId = step.Id,
            Name = step.Name,
            Status = ExecutionStatus.Running,
            StartTime = stepStartTime,
            ExecutionTime = TimeSpan.Zero,
            Cost = 0.0,
            TokensConsumed = 0,
            Result = null,
            Error = null,
            Metadata = new Dictionary<string, object>()
        };

        try
        {
            _logger.LogInformation("Executing step: {StepName} with tool: {Tool}", step.Name, step.Tool);
            
            // Persist plan step for analytics
            var planStepEntity = new PlanStepEntity
            {
                ExecutionPlanId = context.PlanId,
                Order = step.Order,
                Name = step.Name,
                Tool = step.Tool,
                Parameters = JsonConvert.SerializeObject(step.Parameters),
                Condition = step.Condition,
                CanExecuteInParallel = step.CanExecuteInParallel,
                RequiresHumanInput = step.RequiresHumanInput,
                Timeout = step.Timeout,
                RetryCount = step.RetryCount,
                Status = "Running",
                StartedAt = stepStartTime,
                Tenant = context.TenantCode,
                CreatedByUser = new User { Id = context.UserId }
            };
            
            var persistedStep = await _analyticsRepository.CreatePlanStepAsync(planStepEntity);
            
            // Execute the tool based on step configuration
            var toolResult = await ExecuteToolAsync(step.Tool, step.Parameters, context);
            
            // Update step result
            stepResult.Status = ExecutionStatus.Completed;
            stepResult.Result = toolResult;
            stepResult.ExecutionTime = DateTime.UtcNow - stepStartTime;
            stepResult.Cost = CalculateStepCost(step, stepResult.ExecutionTime);
            stepResult.TokensConsumed = EstimateTokenCount(toolResult?.ToString() ?? "");
            stepResult.CompletedAt = DateTime.UtcNow;
            
            // Update persisted step with completion data
            persistedStep.Status = "Completed";
            persistedStep.CompletedAt = DateTime.UtcNow;
            persistedStep.ExecutionTime = stepResult.ExecutionTime;
            persistedStep.Cost = stepResult.Cost;
            persistedStep.TokensConsumed = stepResult.TokensConsumed;
            persistedStep.Result = toolResult?.ToString();
            
            await _analyticsRepository.UpdatePlanStepAsync(persistedStep);
            
            // Update tool usage analytics
            await _analyticsRepository.CreateOrUpdateToolUsageAsync(
                step.Tool, 
                GetToolCategory(step.Tool), 
                true, 
                stepResult.ExecutionTime, 
                stepResult.Cost, 
                stepResult.TokensConsumed);
            
            _logger.LogInformation("Step {StepName} completed successfully in {ExecutionTime}ms", 
                step.Name, stepResult.ExecutionTime.TotalMilliseconds);
            
            return new ExecutionResult
            {
                ExecutionId = context.ExecutionId,
                Status = ExecutionStatus.Completed,
                StepResults = new List<StepResult> { stepResult },
                FinalResult = toolResult?.ToString() ?? "Step completed",
                Errors = new List<string>(),
                TotalExecutionTime = stepResult.ExecutionTime,
                TotalCost = stepResult.Cost,
                CompletedAt = DateTime.UtcNow,
                RequiresHumanInput = false
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing step: {StepName}", step.Name);
            
            stepResult.Status = ExecutionStatus.Failed;
            stepResult.Error = ex.Message;
            stepResult.ExecutionTime = DateTime.UtcNow - stepStartTime;
            stepResult.CompletedAt = DateTime.UtcNow;
            
            // Update persisted step with failure data
            if (persistedStep != null)
            {
                persistedStep.Status = "Failed";
                persistedStep.CompletedAt = DateTime.UtcNow;
                persistedStep.ExecutionTime = stepResult.ExecutionTime;
                persistedStep.Error = ex.Message;
                
                await _analyticsRepository.UpdatePlanStepAsync(persistedStep);
            }
            
            // Update tool usage analytics for failed execution
            await _analyticsRepository.CreateOrUpdateToolUsageAsync(
                step.Tool, 
                GetToolCategory(step.Tool), 
                false, 
                stepResult.ExecutionTime, 
                stepResult.Cost, 
                stepResult.TokensConsumed);
            
            return new ExecutionResult
            {
                ExecutionId = context.ExecutionId,
                Status = ExecutionStatus.Failed,
                StepResults = new List<StepResult> { stepResult },
                FinalResult = null,
                Errors = new List<string> { ex.Message },
                TotalExecutionTime = stepResult.ExecutionTime,
                TotalCost = stepResult.Cost,
                CompletedAt = DateTime.UtcNow,
                RequiresHumanInput = false
            };
        }
    }

    public async Task<ExecutionResult> ExecuteStepsInParallelWithAIAsync(List<PlanStep> steps, ExecutionContext context)
    {
        // Implementation will be added
        return new ExecutionResult
        {
            ExecutionId = Guid.NewGuid(),
            Status = ExecutionStatus.Completed,
            StepResults = new List<StepResult>(),
            FinalResult = "Parallel steps executed successfully",
            Errors = new List<string>(),
            TotalExecutionTime = TimeSpan.FromSeconds(10),
            TotalCost = 0.0,
            CompletedAt = DateTime.UtcNow,
            RequiresHumanInput = false
        };
    }

    public async Task<ExecutionResult> HandleHumanInputAsync(Guid executionId, string prompt, TimeSpan timeout)
    {
        // Implementation will be added
        return new ExecutionResult
        {
            ExecutionId = executionId,
            Status = ExecutionStatus.WaitingForHumanInput,
            StepResults = new List<StepResult>(),
            FinalResult = null,
            Errors = new List<string>(),
            TotalExecutionTime = TimeSpan.Zero,
            TotalCost = 0.0,
            CompletedAt = DateTime.UtcNow,
            RequiresHumanInput = true,
            HumanInputPrompt = prompt
        };
    }

    public async Task<ExecutionMetrics> TrackExecutionMetricsAsync(Guid executionId, StepResult stepResult)
    {
        // Implementation will be added
        return new ExecutionMetrics
        {
            TotalSteps = 1,
            CompletedSteps = 1,
            FailedSteps = 0,
            SkippedSteps = 0,
            RetriedSteps = 0,
            TotalExecutionTime = stepResult.ExecutionTime,
            TotalCost = stepResult.Cost,
            TotalTokens = stepResult.TokensConsumed,
            AverageStepTime = stepResult.ExecutionTime.TotalMilliseconds,
            SuccessRate = 1.0,
            CustomMetrics = new Dictionary<string, object>()
        };
    }

    public async Task<ExecutionAnalytics> GenerateExecutionAnalyticsAsync(string tenantCode, Guid userId, DateTime startDate, DateTime endDate)
    {
        // Implementation will be added
        return new ExecutionAnalytics
        {
            PeriodStart = startDate,
            PeriodEnd = endDate,
            TotalExecutions = 0,
            AverageExecutionTime = 0.0,
            AverageCost = 0.0,
            TotalCost = 0.0,
            TotalTokens = 0,
            IntentDistribution = new Dictionary<string, int>(),
            ToolUsage = new Dictionary<string, double>(),
            Trends = new List<ExecutionTrend>()
        };
    }

    public async Task<List<ExecutionInsight>> GenerateExecutionInsightsAsync(string tenantCode, Guid userId, int limit = 100)
    {
        // Implementation will be added
        return new List<ExecutionInsight>();
    }

    public async Task<bool> LearnFromExecutionAsync(Guid executionId, ExecutionFeedback feedback)
    {
        // Implementation will be added
        return true;
    }

    public async Task<bool> UpdateOrchestrationStrategyAsync(string tenantCode, Guid userId, OrchestrationStrategy strategy)
    {
        // Implementation will be added
        return true;
    }

    public async Task<OrchestrationStrategy> GetCurrentStrategyAsync(string tenantCode, Guid userId)
    {
        // Implementation will be added
        return new OrchestrationStrategy
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Default Strategy",
            Description = "Default orchestration strategy",
            Configuration = new Dictionary<string, object>(),
            EnabledFeatures = new List<string>(),
            Thresholds = new Dictionary<string, object>(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            LastUpdated = DateTime.UtcNow
        };
    }

    public async Task<bool> ConfigureSemanticKernelAsync(string tenantCode, SemanticKernelConfiguration config)
    {
        // Implementation will be added
        return true;
    }

    public async Task<SemanticKernelConfiguration> GetSemanticKernelConfigurationAsync(string tenantCode)
    {
        // Implementation will be added
        return new SemanticKernelConfiguration();
    }

    public async Task<bool> TestSemanticKernelConnectionAsync(string tenantCode)
    {
        try
        {
            var kernel = await GetOrCreateKernelAsync(tenantCode);
            return kernel != null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing Semantic Kernel connection for tenant: {TenantCode}", tenantCode);
            return false;
        }
    }

    private async Task<AIResponse> GenerateAIResponseAsync(string userInput, IntentResult intent, ExecutionPlan plan, ExecutionResult executionResult, DateTime startTime, ConversationContext context)
    {
        var processingTime = DateTime.UtcNow - startTime;
        
        return new AIResponse
        {
            ResponseId = Guid.NewGuid(),
            UserInput = userInput,
            Intent = intent,
            Plan = plan,
            ExecutionResult = executionResult,
            Response = "AI response generated successfully",
            SuggestedActions = new List<string>(),
            RequiresHumanInput = executionResult.RequiresHumanInput,
            HumanInputPrompt = executionResult.HumanInputPrompt,
            CreatedAt = DateTime.UtcNow,
            ProcessingTime = processingTime,
            TotalCost = executionResult.TotalCost,
            Metadata = new Dictionary<string, object>(),
            ConversationContext = context,
            Insights = new List<ExecutionInsight>(),
            Optimizations = new List<OptimizationSuggestion>(),
            Metrics = new ExecutionMetrics(),
            NextStepSuggestion = null,
            IsPartialResponse = false
        };
    }

    private AIResponse CreateErrorResponse(string userInput, DateTime startTime, string errorMessage)
    {
        var processingTime = DateTime.UtcNow - startTime;
        
        return new AIResponse
        {
            ResponseId = Guid.NewGuid(),
            UserInput = userInput,
            Intent = new IntentResult(),
            Plan = null,
            ExecutionResult = null,
            Response = $"Error: {errorMessage}",
            SuggestedActions = new List<string>(),
            RequiresHumanInput = true,
            HumanInputPrompt = "Please try again or provide more details.",
            CreatedAt = DateTime.UtcNow,
            ProcessingTime = processingTime,
            TotalCost = 0.0,
            Metadata = new Dictionary<string, object>(),
            ConversationContext = null,
            Insights = new List<ExecutionInsight>(),
            Optimizations = new List<OptimizationSuggestion>(),
            Metrics = null,
            NextStepSuggestion = null,
            IsPartialResponse = false
        };
    }

    #region Helper Methods

    private string ComputeContentHash(string content)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(content);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    private string CreateIntentClassificationPrompt(string userInput, ConversationContext context)
    {
        var prompt = $@"
You are an AI intent classifier. Analyze the user input and classify the intent into one of these categories:

- web_search: User wants to search the web for information
- document_search: User wants to search documents or knowledge base
- api_call: User wants to call an external API
- a2a_call: User wants to make an agent-to-agent call
- mcp_call: User wants to use Model Context Protocol
- data_analysis: User wants to analyze data or generate reports
- workflow: User wants to create or modify workflows
- general: General conversation or unclear intent

User Input: {userInput}

Conversation Context: {context.SummarizedHistory}
Available Tools: {string.Join(", ", context.AvailableTools)}

Respond with only the intent category and confidence (0.0-1.0) in this format:
intent:web_search|confidence:0.9|reasoning:User is asking for current information that requires web search
";

        return prompt;
    }

    private IntentResult ParseIntentFromAIResponse(string aiResponse, string userInput)
    {
        try
        {
            var lines = aiResponse.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var intent = "general";
            var confidence = 0.8;
            var reasoning = "AI-based intent classification";

            foreach (var line in lines)
            {
                if (line.StartsWith("intent:"))
                    intent = line.Split(':')[1].Split('|')[0];
                else if (line.StartsWith("confidence:"))
                    double.TryParse(line.Split(':')[1].Split('|')[0], out confidence);
                else if (line.StartsWith("reasoning:"))
                    reasoning = line.Split(':')[1];
            }

            return new IntentResult
            {
                IntentType = intent,
                Confidence = confidence,
                Reasoning = reasoning,
                RequiresHumanInput = false,
                EstimatedExecutionTime = EstimateExecutionTime(intent)
            };
        }
        catch
        {
            return new IntentResult
            {
                IntentType = "general",
                Confidence = 0.7,
                Reasoning = "Fallback intent classification",
                RequiresHumanInput = false,
                EstimatedExecutionTime = TimeSpan.FromSeconds(30)
            };
        }
    }

    private string CreateToolIdentificationPrompt(string userInput, IntentResult intent, List<string> availableTools)
    {
        var prompt = $@"
You are an AI tool identifier. Based on the user input and intent, identify the most relevant tools to use.

User Input: {userInput}
Intent: {intent.IntentType}
Confidence: {intent.Confidence}
Available Tools: {string.Join(", ", availableTools)}

Tool Categories:
- web_search_tool: For searching the web
- document_search_tool: For searching documents/knowledge
- api_caller_tool: For calling external APIs
- a2a_tool: For agent-to-agent communication
- mcp_tool: For Model Context Protocol operations
- data_analyzer_tool: For data analysis and reporting

Respond with tool matches in this format:
tool:web_search_tool|confidence:0.9|parameters:query,limit|reasoning:User needs current web information
tool:document_search_tool|confidence:0.7|parameters:query,source|reasoning:User might need document context
";

        return prompt;
    }

    private List<ToolMatch> ParseToolMatchesFromAIResponse(string aiResponse, List<string> availableTools, IntentResult intent)
    {
        var toolMatches = new List<ToolMatch>();
        
        try
        {
            var lines = aiResponse.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var line in lines)
            {
                if (line.StartsWith("tool:"))
                {
                    var parts = line.Split('|');
                    var toolName = parts[0].Split(':')[1];
                    var confidence = 0.8;
                    var parameters = new List<string>();
                    var reasoning = "AI-identified tool match";

                    foreach (var part in parts.Skip(1))
                    {
                        if (part.StartsWith("confidence:"))
                            double.TryParse(part.Split(':')[1], out confidence);
                        else if (part.StartsWith("parameters:"))
                            parameters = part.Split(':')[1].Split(',').ToList();
                        else if (part.StartsWith("reasoning:"))
                            reasoning = part.Split(':')[1];
                    }

                    if (availableTools.Contains(toolName))
                    {
                        toolMatches.Add(new ToolMatch
                        {
                            ToolName = toolName,
                            Confidence = confidence,
                            Parameters = parameters,
                            Reasoning = reasoning
                        });
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error parsing tool matches from AI response");
        }

        return toolMatches.OrderByDescending(t => t.Confidence).ToList();
    }

    private string CreatePlanGenerationPrompt(string userInput, IntentResult intent, List<string> availableTools, ConversationContext context)
    {
        var prompt = $@"
You are an AI plan generator. Create an execution plan for the user's request.

User Input: {userInput}
Intent: {intent.IntentType}
Available Tools: {string.Join(", ", availableTools)}
Conversation Context: {context.SummarizedHistory}

Generate a plan with these capabilities:
- Support for conditional logic (if/else)
- Parallel execution for independent steps
- Human input requests when needed
- Loop structures for repetitive tasks
- Error handling and retry logic

Respond with a JSON plan structure:
{{
  ""name"": ""Plan Name"",
  ""description"": ""Plan description"",
  ""steps"": [
    {{
      ""order"": 1,
      ""name"": ""Step Name"",
      ""tool"": ""tool_name"",
      ""parameters"": {{""param"": ""value""}},
      ""condition"": ""condition_expression"",
      ""canExecuteInParallel"": false,
      ""requiresHumanInput"": false,
      ""timeout"": ""00:05:00"",
      ""retryCount"": 3
    }}
  ]
}}
";

        return prompt;
    }

    private ExecutionPlan ParsePlanFromAIResponse(string aiResponse, string userInput, IntentResult intent, ConversationContext context)
    {
        try
        {
            // Extract JSON from AI response
            var jsonStart = aiResponse.IndexOf('{');
            var jsonEnd = aiResponse.LastIndexOf('}') + 1;
            var jsonContent = aiResponse.Substring(jsonStart, jsonEnd - jsonStart);

            var planData = JsonConvert.DeserializeObject<dynamic>(jsonContent);
            
            var plan = new ExecutionPlan
            {
                Id = Guid.NewGuid(),
                Name = planData.name ?? "AI Generated Plan",
                Description = planData.description ?? "Plan generated by AI",
                PlanDefinition = jsonContent,
                ConversationId = context.ConversationId,
                Steps = new List<PlanStep>(),
                Parameters = new Dictionary<string, object>(),
                Results = new Dictionary<string, object>(),
                TotalSteps = 0,
                CompletedSteps = 0,
                FailedSteps = 0
            };

            if (planData.steps != null)
            {
                foreach (var stepData in planData.steps)
                {
                    var step = new PlanStep
                    {
                        Id = Guid.NewGuid(),
                        Order = stepData.order ?? 1,
                        Name = stepData.name ?? "Step",
                        Tool = stepData.tool ?? "",
                        Parameters = JsonConvert.DeserializeObject<Dictionary<string, object>>(stepData.parameters?.ToString() ?? "{}"),
                        Condition = stepData.condition?.ToString(),
                        CanExecuteInParallel = stepData.canExecuteInParallel ?? false,
                        RequiresHumanInput = stepData.requiresHumanInput ?? false,
                        Timeout = TimeSpan.Parse(stepData.timeout?.ToString() ?? "00:05:00"),
                        RetryCount = stepData.retryCount ?? 3
                    };
                    
                    plan.Steps.Add(step);
                }
            }

            plan.TotalSteps = plan.Steps.Count;
            return plan;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing plan from AI response");
            return CreateFallbackPlan(userInput, intent, context);
        }
    }

    private ExecutionPlan CreateFallbackPlan(string userInput, IntentResult intent, ConversationContext context)
    {
        return new ExecutionPlan
        {
            Id = Guid.NewGuid(),
            Name = "Fallback Plan",
            Description = "Simple fallback plan due to parsing error",
            PlanDefinition = "{}",
            ConversationId = context.ConversationId,
            Steps = new List<PlanStep>
            {
                new PlanStep
                {
                    Id = Guid.NewGuid(),
                    Order = 1,
                    Name = "Basic Response",
                    Tool = "general_response_tool",
                    Parameters = new Dictionary<string, object>(),
                    Condition = null,
                    CanExecuteInParallel = false,
                    RequiresHumanInput = false,
                    Timeout = TimeSpan.FromMinutes(1),
                    RetryCount = 1
                }
            },
            Parameters = new Dictionary<string, object>(),
            Results = new Dictionary<string, object>(),
            TotalSteps = 1,
            CompletedSteps = 0,
            FailedSteps = 0
        };
    }

    private TimeSpan EstimateExecutionTime(string intentType)
    {
        return intentType switch
        {
            "web_search" => TimeSpan.FromSeconds(10),
            "document_search" => TimeSpan.FromSeconds(5),
            "api_call" => TimeSpan.FromSeconds(15),
            "a2a_call" => TimeSpan.FromSeconds(20),
            "mcp_call" => TimeSpan.FromSeconds(25),
            "data_analysis" => TimeSpan.FromSeconds(30),
            "workflow" => TimeSpan.FromSeconds(45),
            _ => TimeSpan.FromSeconds(30)
        };
    }

    private bool EvaluateCondition(string condition, ExecutionContext context)
    {
        try
        {
            // Simple condition evaluation - can be enhanced with more complex logic
            if (string.IsNullOrEmpty(condition))
                return true;

            // Replace variables with actual values
            var evaluatedCondition = condition;
            foreach (var variable in context.Variables)
            {
                evaluatedCondition = evaluatedCondition.Replace($"{{{variable.Key}}}", variable.Value?.ToString() ?? "");
            }

            // Basic condition evaluation (can be enhanced)
            return evaluatedCondition.Contains("true") || evaluatedCondition.Contains("success");
        }
        catch
        {
            return true; // Default to true if condition evaluation fails
        }
    }

    private string GenerateFinalResult(List<StepResult> stepResults, ExecutionContext context)
    {
        var successfulSteps = stepResults.Where(s => s.Status == ExecutionStatus.Completed).ToList();
        var failedSteps = stepResults.Where(s => s.Status == ExecutionStatus.Failed).ToList();

        if (!successfulSteps.Any())
            return "No steps were executed successfully.";

        if (!failedSteps.Any())
            return $"All {successfulSteps.Count} steps completed successfully.";

        return $"{successfulSteps.Count} steps completed successfully, {failedSteps.Count} steps failed.";
    }

    private string CreatePlanOptimizationPrompt(ExecutionPlan plan, ExecutionContext context)
    {
        var prompt = $@"
You are an AI plan optimizer. Analyze the execution plan and suggest optimizations for better performance, cost efficiency, and reliability.

Plan: {JsonConvert.SerializeObject(plan, Formatting.Indented)}
Context: {JsonConvert.SerializeObject(context, Formatting.Indented)}

Optimization areas to consider:
- Parallel execution opportunities
- Tool selection optimization
- Parameter tuning
- Error handling improvements
- Cost optimization
- Performance improvements

Respond with optimization suggestions in this format:
optimization:parallel_execution|description:Steps 3-5 can run in parallel|impact:high|effort:low
optimization:tool_selection|description:Use faster tool for step 2|impact:medium|effort:low
";

        return prompt;
    }

    private ExecutionPlan ApplyOptimizationSuggestions(ExecutionPlan plan, string optimizationText)
    {
        var optimizedPlan = new ExecutionPlan
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            PlanDefinition = plan.PlanDefinition,
            ConversationId = plan.ConversationId,
            Steps = new List<PlanStep>(plan.Steps),
            Parameters = new Dictionary<string, object>(plan.Parameters),
            Results = new Dictionary<string, object>(plan.Results),
            TotalSteps = plan.TotalSteps,
            CompletedSteps = plan.CompletedSteps,
            FailedSteps = plan.FailedSteps
        };

        try
        {
            var lines = optimizationText.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var line in lines)
            {
                if (line.StartsWith("optimization:"))
                {
                    var parts = line.Split('|');
                    var optimizationType = parts[0].Split(':')[1];
                    var description = parts[1].Split(':')[1];
                    var impact = parts[2].Split(':')[1];
                    var effort = parts[3].Split(':')[1];

                    // Apply optimization based on type
                    switch (optimizationType)
                    {
                        case "parallel_execution":
                            ApplyParallelExecutionOptimization(optimizedPlan, description);
                            break;
                        case "tool_selection":
                            ApplyToolSelectionOptimization(optimizedPlan, description);
                            break;
                        case "parameter_tuning":
                            ApplyParameterTuningOptimization(optimizedPlan, description);
                            break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error applying optimization suggestions");
        }

        return optimizedPlan;
    }

    private void ApplyParallelExecutionOptimization(ExecutionPlan plan, string description)
    {
        // Simple parallel execution optimization
        var independentSteps = plan.Steps.Where(s => !s.Parameters.ContainsKey("depends_on")).ToList();
        foreach (var step in independentSteps)
        {
            step.CanExecuteInParallel = true;
        }
    }

    private void ApplyToolSelectionOptimization(ExecutionPlan plan, string description)
    {
        // Tool selection optimization would be implemented here
        _logger.LogInformation("Applied tool selection optimization: {Description}", description);
    }

    private void ApplyParameterTuningOptimization(ExecutionPlan plan, string description)
    {
        // Parameter tuning optimization would be implemented here
        _logger.LogInformation("Applied parameter tuning optimization: {Description}", description);
    }

    private string CreatePlanValidationPrompt(ExecutionPlan plan, ExecutionContext context)
    {
        var prompt = $@"
You are an AI plan validator. Analyze the execution plan for potential issues, errors, and improvements.

Plan: {JsonConvert.SerializeObject(plan, Formatting.Indented)}
Context: {JsonConvert.SerializeObject(context, Formatting.Indented)}

Validation areas to check:
- Tool availability and compatibility
- Parameter validation
- Dependency cycles
- Resource constraints
- Security considerations
- Cost implications

Respond with validation results in this format:
validation:success|summary:Plan is valid and ready for execution
validation:warning|issue:Step 3 timeout might be too short|severity:medium|suggestion:Increase timeout to 10 minutes
validation:error|issue:Tool 'unknown_tool' not found|severity:high|suggestion:Replace with 'general_response_tool'
";

        return prompt;
    }

    private PlanValidationResult ParseValidationResult(string validationText, ExecutionPlan plan)
    {
        var result = new PlanValidationResult
        {
            IsValid = true,
            Errors = new List<string>(),
            Warnings = new List<string>(),
            Suggestions = new List<string>(),
            ValidationMetrics = new Dictionary<string, object>(),
            Issues = new List<PlanValidationIssue>(),
            Severity = PlanValidationSeverity.Info,
            Summary = "Plan validation completed successfully"
        };

        try
        {
            var lines = validationText.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var line in lines)
            {
                if (line.StartsWith("validation:"))
                {
                    var parts = line.Split('|');
                    var validationType = parts[0].Split(':')[1];
                    var summary = parts[1].Split(':')[1];
                    
                    switch (validationType)
                    {
                        case "success":
                            result.Summary = summary;
                            break;
                        case "warning":
                            result.Warnings.Add(summary);
                            if (parts.Length > 2)
                            {
                                var issue = parts[2].Split(':')[1];
                                var severity = parts[3].Split(':')[1];
                                var suggestion = parts[4].Split(':')[1];
                                
                                result.Issues.Add(new PlanValidationIssue
                                {
                                    Type = "Warning",
                                    Message = issue,
                                    Severity = ParseValidationSeverity(severity),
                                    Suggestion = suggestion
                                });
                            }
                            break;
                        case "error":
                            result.IsValid = false;
                            result.Errors.Add(summary);
                            result.Severity = PlanValidationSeverity.Error;
                            
                            if (parts.Length > 2)
                            {
                                var issue = parts[2].Split(':')[1];
                                var severity = parts[3].Split(':')[1];
                                var suggestion = parts[4].Split(':')[1];
                                
                                result.Issues.Add(new PlanValidationIssue
                                {
                                    Type = "Error",
                                    Message = issue,
                                    Severity = ParseValidationSeverity(severity),
                                    Suggestion = suggestion
                                });
                            }
                            break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error parsing validation result");
            result.IsValid = false;
            result.Errors.Add($"Validation parsing error: {ex.Message}");
        }

        return result;
    }

    private PlanValidationSeverity ParseValidationSeverity(string severity)
    {
        return severity.ToLower() switch
        {
            "high" => PlanValidationSeverity.High,
            "medium" => PlanValidationSeverity.Medium,
            "low" => PlanValidationSeverity.Low,
            "critical" => PlanValidationSeverity.Critical,
            _ => PlanValidationSeverity.Info
        };
    }

    #endregion

    #region Plan Validation and Optimization

    private async Task<ExecutionPlan> ValidateAndOptimizePlanAsync(ExecutionPlan plan, ExecutionContext context)
    {
        try
        {
            // First validate the plan
            var validationResult = await ValidatePlanWithAIAsync(plan, context);
            
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Plan validation failed: {Errors}", string.Join(", ", validationResult.Errors));
                
                // Try to fix critical issues
                plan = await FixPlanIssuesAsync(plan, validationResult);
                
                // Re-validate after fixes
                validationResult = await ValidatePlanWithAIAsync(plan, context);
            }
            
            // Optimize the plan if validation passes
            if (validationResult.IsValid)
            {
                plan = await OptimizePlanWithAIAsync(plan, context);
            }
            
            return plan;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during plan validation and optimization");
            return plan; // Return original plan if validation/optimization fails
        }
    }

    private async Task<ExecutionPlan> FixPlanIssuesAsync(ExecutionPlan plan, PlanValidationResult validationResult)
    {
        var fixedPlan = new ExecutionPlan
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            PlanDefinition = plan.PlanDefinition,
            ConversationId = plan.ConversationId,
            Steps = new List<PlanStep>(plan.Steps),
            Parameters = new Dictionary<string, object>(plan.Parameters),
            Results = new Dictionary<string, object>(plan.Results),
            TotalSteps = plan.TotalSteps,
            CompletedSteps = plan.CompletedSteps,
            FailedSteps = plan.FailedSteps
        };

        foreach (var issue in validationResult.Issues.Where(i => i.Severity == PlanValidationSeverity.Critical || i.Severity == PlanValidationSeverity.High))
        {
            if (issue.Message.Contains("Tool") && issue.Message.Contains("not found"))
            {
                // Replace unknown tools with general response tool
                foreach (var step in fixedPlan.Steps)
                {
                    if (step.Tool == "unknown_tool" || !await IsToolAvailableAsync(step.Tool))
                    {
                        step.Tool = "general_response_tool";
                        step.Parameters = new Dictionary<string, object> { { "input", "Tool not available, providing general response" } };
                    }
                }
            }
        }

        return fixedPlan;
    }

    private async Task<bool> IsToolAvailableAsync(string toolName)
    {
        // Check if tool is available in the registered tools
        // This is a simplified check - in a real implementation, you'd check against actual tool availability
        var availableTools = new[] { "web_search_tool", "document_search_tool", "api_caller_tool", "a2a_tool", "mcp_tool", "data_analyzer_tool", "general_response_tool" };
        return availableTools.Contains(toolName);
    }

    #endregion

    #region Plan Reuse and Caching

    private async Task<ExecutionPlan?> FindReusablePlanAsync(string tenantCode, Guid userId, string intentType, string userInput)
    {
        var cacheKey = $"reusable_plan:{tenantCode}:{userId}:{intentType}";
        
        if (_memoryCache.TryGetValue(cacheKey, out ExecutionPlan cachedPlan))
        {
            return cachedPlan;
        }

        // In a real implementation, this would query a database
        // For now, return null to generate new plans
        return null;
    }

    private async Task<ExecutionPlan> AdaptReusablePlanAsync(ExecutionPlan reusablePlan, string userInput, ConversationContext context)
    {
        // Clone the reusable plan and adapt it for the current context
        var adaptedPlan = new ExecutionPlan
        {
            Id = Guid.NewGuid(),
            Name = $"{reusablePlan.Name} (Adapted)",
            Description = reusablePlan.Description,
            PlanDefinition = reusablePlan.PlanDefinition,
            ConversationId = context.ConversationId,
            Steps = reusablePlan.Steps.Select(s => new PlanStep
            {
                Id = Guid.NewGuid(),
                Order = s.Order,
                Name = s.Name,
                Tool = s.Tool,
                Parameters = new Dictionary<string, object>(s.Parameters),
                Condition = s.Condition,
                CanExecuteInParallel = s.CanExecuteInParallel,
                RequiresHumanInput = s.RequiresHumanInput,
                Timeout = s.Timeout,
                RetryCount = s.RetryCount
            }).ToList(),
            Parameters = new Dictionary<string, object>(reusablePlan.Parameters),
            Results = new Dictionary<string, object>(),
            TotalSteps = reusablePlan.TotalSteps,
            CompletedSteps = 0,
            FailedSteps = 0
        };

        return adaptedPlan;
    }

    private async Task StorePlanForReuseAsync(ExecutionPlan plan, string tenantCode, Guid userId, string intentType)
    {
        var cacheKey = $"reusable_plan:{tenantCode}:{userId}:{intentType}";
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(7), // Keep plans for a week
            SlidingExpiration = TimeSpan.FromDays(1)
        };
        
        _memoryCache.Set(cacheKey, plan, cacheOptions);
    }

    private async Task MarkPlanAsSuccessfulAsync(Guid planId, string tenantCode, Guid userId, TimeSpan executionTime, double cost)
    {
        // In a real implementation, this would update a database
        // For now, just log the success
        _logger.LogInformation("Plan {PlanId} marked as successful for reuse", planId);
    }

    #endregion

    #region Realistic Tools

    public async Task<bool> RegisterDefaultToolsAsync(string tenantCode)
    {
        try
        {
            // Register realistic tools for different use cases
            var tools = new Dictionary<string, object>
            {
                { "web_search_tool", new WebSearchTool() },
                { "document_search_tool", new DocumentSearchTool() },
                { "api_caller_tool", new ApiCallerTool() },
                { "a2a_tool", new A2ATool() },
                { "mcp_tool", new MCPTool() },
                { "data_analyzer_tool", new DataAnalyzerTool() },
                { "general_response_tool", new GeneralResponseTool() }
            };

            foreach (var tool in tools)
            {
                await RegisterToolAsync(tenantCode, tool.Key, tool.Value);
            }

            _logger.LogInformation("Registered {ToolCount} default tools for tenant: {TenantCode}", tools.Count, tenantCode);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering default tools for tenant: {TenantCode}", tenantCode);
            return false;
        }
    }

    #endregion

    #region Tool Execution and Cost Calculation

    private async Task<object?> ExecuteToolAsync(string toolName, Dictionary<string, object> parameters, ExecutionContext context)
    {
        try
        {
            // Get the tool instance
            var tool = await GetToolInstanceAsync(context.TenantCode, toolName);
            if (tool == null)
            {
                throw new InvalidOperationException($"Tool {toolName} not found");
            }

            // Execute the tool based on its type
            return toolName switch
            {
                "web_search_tool" => await ExecuteWebSearchToolAsync(tool, parameters),
                "document_search_tool" => await ExecuteDocumentSearchToolAsync(tool, parameters),
                "api_caller_tool" => await ExecuteApiCallerToolAsync(tool, parameters),
                "a2a_tool" => await ExecuteA2AToolAsync(tool, parameters),
                "mcp_tool" => await ExecuteMCPToolAsync(tool, parameters),
                "data_analyzer_tool" => await ExecuteDataAnalyzerToolAsync(tool, parameters),
                "general_response_tool" => await ExecuteGeneralResponseToolAsync(tool, parameters),
                _ => throw new NotSupportedException($"Tool {toolName} is not supported")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing tool: {ToolName}", toolName);
            throw;
        }
    }

    private async Task<object?> GetToolInstanceAsync(string tenantCode, string toolName)
    {
        if (_registeredTools.TryGetValue(tenantCode, out var tools) && tools.TryGetValue(toolName, out var tool))
        {
            return tool;
        }
        return null;
    }

    private async Task<object?> ExecuteWebSearchToolAsync(object tool, Dictionary<string, object> parameters)
    {
        var webSearchTool = (WebSearchTool)tool;
        var query = parameters.GetValueOrDefault("query", "").ToString() ?? "";
        var limit = parameters.GetValueOrDefault("limit", 5);
        var region = parameters.GetValueOrDefault("region", "").ToString();

        var result = await webSearchTool.SearchAsync(query, Convert.ToInt32(limit), region);
        return result;
    }

    private async Task<object?> ExecuteDocumentSearchToolAsync(object tool, Dictionary<string, object> parameters)
    {
        var documentSearchTool = (DocumentSearchTool)tool;
        var query = parameters.GetValueOrDefault("query", "").ToString() ?? "";
        var source = parameters.GetValueOrDefault("source", "").ToString();
        var limit = parameters.GetValueOrDefault("limit", 10);

        var result = await documentSearchTool.SearchAsync(query, source, Convert.ToInt32(limit));
        return result;
    }

    private async Task<object?> ExecuteApiCallerToolAsync(object tool, Dictionary<string, object> parameters)
    {
        var apiCallerTool = (ApiCallerTool)tool;
        var url = parameters.GetValueOrDefault("url", "").ToString() ?? "";
        var method = parameters.GetValueOrDefault("method", "GET").ToString() ?? "GET";
        var headers = parameters.GetValueOrDefault("headers", new Dictionary<string, object>()) as Dictionary<string, object>;
        var body = parameters.GetValueOrDefault("body", null);

        var result = await apiCallerTool.CallAsync(url, method, headers, body);
        return result;
    }

    private async Task<object?> ExecuteA2AToolAsync(object tool, Dictionary<string, object> parameters)
    {
        var a2aTool = (A2ATool)tool;
        var agentId = parameters.GetValueOrDefault("agentId", "").ToString() ?? "";
        var message = parameters.GetValueOrDefault("message", "").ToString() ?? "";
        var context = parameters.GetValueOrDefault("context", new Dictionary<string, object>()) as Dictionary<string, object>;

        var result = await a2aTool.CommunicateAsync(agentId, message, context);
        return result;
    }

    private async Task<object?> ExecuteMCPToolAsync(object tool, Dictionary<string, object> parameters)
    {
        var mcpTool = (MCPTool)tool;
        var operation = parameters.GetValueOrDefault("operation", "").ToString() ?? "";
        var mcpParameters = parameters.GetValueOrDefault("parameters", new Dictionary<string, object>()) as Dictionary<string, object>;
        var modelContext = parameters.GetValueOrDefault("modelContext", "").ToString();

        var result = await mcpTool.ExecuteAsync(operation, mcpParameters, modelContext);
        return result;
    }

    private async Task<object?> ExecuteDataAnalyzerToolAsync(object tool, Dictionary<string, object> parameters)
    {
        var dataAnalyzerTool = (DataAnalyzerTool)tool;
        var data = parameters.GetValueOrDefault("data", new object());
        var analysisType = parameters.GetValueOrDefault("analysisType", "").ToString() ?? "";
        var options = parameters.GetValueOrDefault("options", new Dictionary<string, object>()) as Dictionary<string, object>;

        var result = await dataAnalyzerTool.AnalyzeAsync(data, analysisType, options);
        return result;
    }

    private async Task<object?> ExecuteGeneralResponseToolAsync(object tool, Dictionary<string, object> parameters)
    {
        var generalResponseTool = (GeneralResponseTool)tool;
        var input = parameters.GetValueOrDefault("input", "").ToString() ?? "";
        var context = parameters.GetValueOrDefault("context", "").ToString();

        var result = await generalResponseTool.RespondAsync(input, context);
        return result;
    }

    private double CalculateStepCost(PlanStep step, TimeSpan executionTime)
    {
        // Calculate cost based on tool type and execution time
        var baseCost = step.Tool switch
        {
            "web_search_tool" => 0.001, // $0.001 per search
            "document_search_tool" => 0.0005, // $0.0005 per search
            "api_caller_tool" => 0.002, // $0.002 per API call
            "a2a_tool" => 0.003, // $0.003 per A2A call
            "mcp_tool" => 0.005, // $0.005 per MCP operation
            "data_analyzer_tool" => 0.01, // $0.01 per analysis
            "general_response_tool" => 0.0001, // $0.0001 per response
            _ => 0.001 // Default cost
        };

        // Add time-based cost (more time = more cost)
        var timeCost = executionTime.TotalSeconds * 0.0001;
        
        return baseCost + timeCost;
    }

    private int EstimateTokenCount(string content)
    {
        if (string.IsNullOrEmpty(content))
            return 0;

        // Rough estimation: 1 token ≈ 4 characters for English text
        return content.Length / 4;
    }

    private string GetToolCategory(string toolName)
    {
        return toolName switch
        {
            "web_search_tool" => "Search",
            "document_search_tool" => "Search",
            "api_caller_tool" => "Integration",
            "a2a_tool" => "Communication",
            "mcp_tool" => "Protocol",
            "data_analyzer_tool" => "Analysis",
            "general_response_tool" => "Response",
            _ => "General"
        };
    }

    #endregion
}
