using Microsoft.EntityFrameworkCore;
using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Infrastructure.Data;
using Newtonsoft.Json;

namespace AssistantDemo.Infrastructure.Data.Repositories;

/// <summary>
/// Repository implementation for execution analytics data
/// </summary>
public class ExecutionAnalyticsRepository : IExecutionAnalyticsRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ExecutionAnalyticsRepository> _logger;

    public ExecutionAnalyticsRepository(ApplicationDbContext context, ILogger<ExecutionAnalyticsRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    #region Execution Plan Management

    public async Task<ExecutionPlanEntity> CreateExecutionPlanAsync(ExecutionPlanEntity plan)
    {
        try
        {
            _context.ExecutionPlans.Add(plan);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Created execution plan: {PlanId} for tenant: {TenantCode}", plan.Id, plan.Tenant);
            return plan;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating execution plan for tenant: {TenantCode}", plan.Tenant);
            throw;
        }
    }

    public async Task<ExecutionPlanEntity?> GetExecutionPlanAsync(Guid planId)
    {
        return await _context.ExecutionPlans
            .Include(p => p.Steps)
            .Include(p => p.ExecutionResults)
            .FirstOrDefaultAsync(p => p.Id == planId && !p.IsDeleted);
    }

    public async Task<List<ExecutionPlanEntity>> GetExecutionPlansByTenantAsync(string tenantCode, int skip = 0, int take = 100)
    {
        return await _context.ExecutionPlans
            .Where(p => p.Tenant == tenantCode && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Include(p => p.Steps)
            .ToListAsync();
    }

    public async Task<List<ExecutionPlanEntity>> GetExecutionPlansByUserAsync(Guid userId, int skip = 0, int take = 100)
    {
        return await _context.ExecutionPlans
            .Where(p => p.CreatedByUser.Id == userId && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Include(p => p.Steps)
            .ToListAsync();
    }

    public async Task<List<ExecutionPlanEntity>> GetExecutionPlansByIntentAsync(string intentType, int skip = 0, int take = 100)
    {
        return await _context.ExecutionPlans
            .Where(p => p.IntentType == intentType && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Include(p => p.Steps)
            .ToListAsync();
    }

    public async Task<bool> UpdateExecutionPlanAsync(ExecutionPlanEntity plan)
    {
        try
        {
            plan.UpdatedAt = DateTime.UtcNow;
            _context.ExecutionPlans.Update(plan);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Updated execution plan: {PlanId}", plan.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating execution plan: {PlanId}", plan.Id);
            return false;
        }
    }

    public async Task<bool> DeleteExecutionPlanAsync(Guid planId)
    {
        try
        {
            var plan = await _context.ExecutionPlans.FindAsync(planId);
            if (plan != null)
            {
                plan.IsDeleted = true;
                plan.DeletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Deleted execution plan: {PlanId}", planId);
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting execution plan: {PlanId}", planId);
            return false;
        }
    }

    #endregion

    #region Plan Step Management

    public async Task<PlanStepEntity> CreatePlanStepAsync(PlanStepEntity step)
    {
        try
        {
            _context.PlanSteps.Add(step);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Created plan step: {StepId} for plan: {PlanId}", step.Id, step.ExecutionPlanId);
            return step;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating plan step for plan: {PlanId}", step.ExecutionPlanId);
            throw;
        }
    }

    public async Task<PlanStepEntity?> GetPlanStepAsync(Guid stepId)
    {
        return await _context.PlanSteps
            .Include(s => s.ExecutionResults)
            .FirstOrDefaultAsync(s => s.Id == stepId && !s.IsDeleted);
    }

    public async Task<List<PlanStepEntity>> GetPlanStepsAsync(Guid planId)
    {
        return await _context.PlanSteps
            .Where(s => s.ExecutionPlanId == planId && !s.IsDeleted)
            .OrderBy(s => s.Order)
            .Include(s => s.ExecutionResults)
            .ToListAsync();
    }

    public async Task<bool> UpdatePlanStepAsync(PlanStepEntity step)
    {
        try
        {
            step.UpdatedAt = DateTime.UtcNow;
            _context.PlanSteps.Update(step);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Updated plan step: {StepId}", step.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating plan step: {StepId}", step.Id);
            return false;
        }
    }

    public async Task<bool> DeletePlanStepAsync(Guid stepId)
    {
        try
        {
            var step = await _context.PlanSteps.FindAsync(stepId);
            if (step != null)
            {
                step.IsDeleted = true;
                step.DeletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Deleted plan step: {StepId}", stepId);
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting plan step: {StepId}", stepId);
            return false;
        }
    }

    #endregion

    #region Execution Result Management

    public async Task<ExecutionResultEntity> CreateExecutionResultAsync(ExecutionResultEntity result)
    {
        try
        {
            _context.ExecutionResults.Add(result);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Created execution result: {ResultId} for plan: {PlanId}", result.Id, result.ExecutionPlanId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating execution result for plan: {PlanId}", result.ExecutionPlanId);
            throw;
        }
    }

    public async Task<ExecutionResultEntity?> GetExecutionResultAsync(Guid resultId)
    {
        return await _context.ExecutionResults
            .Include(r => r.StepResults)
            .FirstOrDefaultAsync(r => r.Id == resultId && !r.IsDeleted);
    }

    public async Task<List<ExecutionResultEntity>> GetExecutionResultsByPlanAsync(Guid planId)
    {
        return await _context.ExecutionResults
            .Where(r => r.ExecutionPlanId == planId && !r.IsDeleted)
            .OrderByDescending(r => r.StartedAt)
            .Include(r => r.StepResults)
            .ToListAsync();
    }

    public async Task<bool> UpdateExecutionResultAsync(ExecutionResultEntity result)
    {
        try
        {
            result.UpdatedAt = DateTime.UtcNow;
            _context.ExecutionResults.Update(result);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Updated execution result: {ResultId}", result.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating execution result: {ResultId}", result.Id);
            return false;
        }
    }

    public async Task<bool> DeleteExecutionResultAsync(Guid resultId)
    {
        try
        {
            var result = await _context.ExecutionResults.FindAsync(resultId);
            if (result != null)
            {
                result.IsDeleted = true;
                result.DeletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Deleted execution result: {ResultId}", resultId);
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting execution result: {ResultId}", resultId);
            return false;
        }
    }

    #endregion

    #region Step Execution Result Management

    public async Task<StepExecutionResultEntity> CreateStepExecutionResultAsync(StepExecutionResultEntity result)
    {
        try
        {
            _context.StepExecutionResults.Add(result);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Created step execution result: {ResultId} for step: {StepId}", result.Id, result.PlanStepId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating step execution result for step: {StepId}", result.PlanStepId);
            throw;
        }
    }

    public async Task<StepExecutionResultEntity?> GetStepExecutionResultAsync(Guid resultId)
    {
        return await _context.StepExecutionResults
            .FirstOrDefaultAsync(r => r.Id == resultId && !r.IsDeleted);
    }

    public async Task<List<StepExecutionResultEntity>> GetStepExecutionResultsByStepAsync(Guid stepId)
    {
        return await _context.StepExecutionResults
            .Where(r => r.PlanStepId == stepId && !r.IsDeleted)
            .OrderByDescending(r => r.StartedAt)
            .ToListAsync();
    }

    public async Task<bool> UpdateStepExecutionResultAsync(StepExecutionResultEntity result)
    {
        try
        {
            result.UpdatedAt = DateTime.UtcNow;
            _context.StepExecutionResults.Update(result);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Updated step execution result: {ResultId}", result.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating step execution result: {ResultId}", result.Id);
            return false;
        }
    }

    public async Task<bool> DeleteStepExecutionResultAsync(Guid resultId)
    {
        try
        {
            var result = await _context.StepExecutionResults.FindAsync(resultId);
            if (result != null)
            {
                result.IsDeleted = true;
                result.DeletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Deleted step execution result: {ResultId}", resultId);
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting step execution result: {ResultId}", resultId);
            return false;
        }
    }

    #endregion

    #region Metrics Management

    public async Task<ExecutionMetricsEntity> CreateExecutionMetricAsync(ExecutionMetricsEntity metric)
    {
        try
        {
            _context.ExecutionMetrics.Add(metric);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Created execution metric: {MetricName} = {Value} {Unit}", metric.MetricName, metric.Value, metric.Unit);
            return metric;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating execution metric: {MetricName}", metric.MetricName);
            throw;
        }
    }

    public async Task<List<ExecutionMetricsEntity>> GetMetricsByTypeAsync(string metricType, DateTime startDate, DateTime endDate)
    {
        return await _context.ExecutionMetrics
            .Where(m => m.MetricType == metricType && 
                       m.MetricDate >= startDate && 
                       m.MetricDate <= endDate && 
                       !m.IsDeleted)
            .OrderBy(m => m.MetricDate)
            .ToListAsync();
    }

    public async Task<List<ExecutionMetricsEntity>> GetMetricsByCategoryAsync(string category, DateTime startDate, DateTime endDate)
    {
        return await _context.ExecutionMetrics
            .Where(m => m.MetricCategory == category && 
                       m.MetricDate >= startDate && 
                       m.MetricDate <= endDate && 
                       !m.IsDeleted)
            .OrderBy(m => m.MetricDate)
            .ToListAsync();
    }

    public async Task<double> GetAverageMetricValueAsync(string metricType, string? category = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.ExecutionMetrics.Where(m => m.MetricType == metricType && !m.IsDeleted);
        
        if (!string.IsNullOrEmpty(category))
            query = query.Where(m => m.MetricCategory == category);
        
        if (startDate.HasValue)
            query = query.Where(m => m.MetricDate >= startDate.Value);
        
        if (endDate.HasValue)
            query = query.Where(m => m.MetricDate <= endDate.Value);
        
        return await query.AverageAsync(m => m.Value);
    }

    #endregion

    #region Insights Management

    public async Task<ExecutionInsightEntity> CreateExecutionInsightAsync(ExecutionInsightEntity insight)
    {
        try
        {
            _context.ExecutionInsights.Add(insight);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Created execution insight: {Title} ({Severity})", insight.Title, insight.Severity);
            return insight;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating execution insight: {Title}", insight.Title);
            throw;
        }
    }

    public async Task<List<ExecutionInsightEntity>> GetInsightsByTypeAsync(string insightType, int limit = 100)
    {
        return await _context.ExecutionInsights
            .Where(i => i.InsightType == insightType && !i.IsDeleted)
            .OrderByDescending(i => i.CreatedAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<List<ExecutionInsightEntity>> GetInsightsBySeverityAsync(string severity, int limit = 100)
    {
        return await _context.ExecutionInsights
            .Where(i => i.Severity == severity && !i.IsDeleted)
            .OrderByDescending(i => i.CreatedAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<bool> UpdateInsightImplementationStatusAsync(Guid insightId, bool isImplemented)
    {
        try
        {
            var insight = await _context.ExecutionInsights.FindAsync(insightId);
            if (insight != null)
            {
                insight.IsImplemented = isImplemented;
                insight.ImplementedAt = isImplemented ? DateTime.UtcNow : null;
                insight.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Updated insight implementation status: {InsightId} = {IsImplemented}", insightId, isImplemented);
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating insight implementation status: {InsightId}", insightId);
            return false;
        }
    }

    #endregion

    #region Tool Usage Analytics

    public async Task<ToolUsageAnalyticsEntity> CreateOrUpdateToolUsageAsync(string toolName, string toolCategory, bool isSuccess, TimeSpan executionTime, double cost, int tokens)
    {
        try
        {
            var existing = await _context.ToolUsageAnalytics
                .FirstOrDefaultAsync(t => t.ToolName == toolName && t.Tenant == _context.GetCurrentTenant() && !t.IsDeleted);
            
            if (existing != null)
            {
                // Update existing analytics
                existing.TotalExecutions++;
                if (isSuccess)
                    existing.SuccessfulExecutions++;
                else
                    existing.FailedExecutions++;
                
                existing.SuccessRate = (double)existing.SuccessfulExecutions / existing.TotalExecutions;
                existing.AverageExecutionTime = ((existing.AverageExecutionTime * (existing.TotalExecutions - 1)) + executionTime.TotalMilliseconds) / existing.TotalExecutions;
                existing.TotalCost += cost;
                existing.TotalTokens += tokens;
                existing.LastUsedAt = DateTime.UtcNow;
                existing.UpdatedAt = DateTime.UtcNow;
                
                _context.ToolUsageAnalytics.Update(existing);
                await _context.SaveChangesAsync();
                
                return existing;
            }
            else
            {
                // Create new analytics
                var newAnalytics = new ToolUsageAnalyticsEntity
                {
                    ToolName = toolName,
                    ToolCategory = toolCategory,
                    TotalExecutions = 1,
                    SuccessfulExecutions = isSuccess ? 1 : 0,
                    FailedExecutions = isSuccess ? 0 : 1,
                    SuccessRate = isSuccess ? 1.0 : 0.0,
                    AverageExecutionTime = executionTime.TotalMilliseconds,
                    TotalCost = cost,
                    TotalTokens = tokens,
                    LastUsedAt = DateTime.UtcNow
                };
                
                _context.ToolUsageAnalytics.Add(newAnalytics);
                await _context.SaveChangesAsync();
                
                return newAnalytics;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating tool usage analytics for tool: {ToolName}", toolName);
            throw;
        }
    }

    public async Task<List<ToolUsageAnalyticsEntity>> GetToolUsageAnalyticsAsync(string tenantCode, DateTime startDate, DateTime endDate)
    {
        return await _context.ToolUsageAnalytics
            .Where(t => t.Tenant == tenantCode && 
                       t.LastUsedAt >= startDate && 
                       t.LastUsedAt <= endDate && 
                       !t.IsDeleted)
            .OrderByDescending(t => t.LastUsedAt)
            .ToListAsync();
    }

    public async Task<ToolUsageAnalyticsEntity?> GetToolUsageByToolAsync(string toolName)
    {
        return await _context.ToolUsageAnalytics
            .FirstOrDefaultAsync(t => t.ToolName == toolName && 
                                    t.Tenant == _context.GetCurrentTenant() && 
                                    !t.IsDeleted);
    }

    #endregion

    #region Intent Analytics

    public async Task<IntentAnalyticsEntity> CreateOrUpdateIntentAnalyticsAsync(string intentType, string? intentSubtype, double confidence, bool isSuccess, TimeSpan executionTime, double cost, int tokens)
    {
        try
        {
            var existing = await _context.IntentAnalytics
                .FirstOrDefaultAsync(i => i.IntentType == intentType && 
                                        i.IntentSubtype == intentSubtype && 
                                        i.Tenant == _context.GetCurrentTenant() && 
                                        !i.IsDeleted);
            
            if (existing != null)
            {
                // Update existing analytics
                existing.TotalOccurrences++;
                existing.AverageConfidence = ((existing.AverageConfidence * (existing.TotalOccurrences - 1)) + confidence) / existing.TotalOccurrences;
                existing.SuccessRate = ((existing.SuccessRate * (existing.TotalOccurrences - 1)) + (isSuccess ? 1.0 : 0.0)) / existing.TotalOccurrences;
                existing.AverageExecutionTime = ((existing.AverageExecutionTime * (existing.TotalOccurrences - 1)) + executionTime.TotalMilliseconds) / existing.TotalOccurrences;
                existing.AverageCost = ((existing.AverageCost * (existing.TotalOccurrences - 1)) + cost) / existing.TotalOccurrences;
                existing.AverageTokens = ((existing.AverageTokens * (existing.TotalOccurrences - 1)) + tokens) / existing.TotalOccurrences;
                existing.LastOccurrence = DateTime.UtcNow;
                existing.UpdatedAt = DateTime.UtcNow;
                
                _context.IntentAnalytics.Update(existing);
                await _context.SaveChangesAsync();
                
                return existing;
            }
            else
            {
                // Create new analytics
                var newAnalytics = new IntentAnalyticsEntity
                {
                    IntentType = intentType,
                    IntentSubtype = intentSubtype,
                    TotalOccurrences = 1,
                    AverageConfidence = confidence,
                    SuccessRate = isSuccess ? 1.0 : 0.0,
                    AverageExecutionTime = executionTime.TotalMilliseconds,
                    AverageCost = cost,
                    AverageTokens = tokens,
                    LastOccurrence = DateTime.UtcNow
                };
                
                _context.IntentAnalytics.Add(newAnalytics);
                await _context.SaveChangesAsync();
                
                return newAnalytics;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating intent analytics for intent: {IntentType}", intentType);
            throw;
        }
    }

    public async Task<List<IntentAnalyticsEntity>> GetIntentAnalyticsAsync(string tenantCode, DateTime startDate, DateTime endDate)
    {
        return await _context.IntentAnalytics
            .Where(i => i.Tenant == tenantCode && 
                       i.LastOccurrence >= startDate && 
                       i.LastOccurrence <= endDate && 
                       !i.IsDeleted)
            .OrderByDescending(i => i.LastOccurrence)
            .ToListAsync();
    }

    public async Task<IntentAnalyticsEntity?> GetIntentAnalyticsByTypeAsync(string intentType)
    {
        return await _context.IntentAnalytics
            .FirstOrDefaultAsync(i => i.IntentType == intentType && 
                                    i.Tenant == _context.GetCurrentTenant() && 
                                    !i.IsDeleted);
    }

    #endregion

    #region Analytics Queries

    public async Task<Dictionary<string, object>> GetAnalyticsSummaryAsync(string tenantCode, DateTime startDate, DateTime endDate)
    {
        try
        {
            var summary = new Dictionary<string, object>();
            
            // Execution plans summary
            var totalPlans = await _context.ExecutionPlans
                .Where(p => p.Tenant == tenantCode && 
                           p.CreatedAt >= startDate && 
                           p.CreatedAt <= endDate && 
                           !p.IsDeleted)
                .CountAsync();
            
            var completedPlans = await _context.ExecutionPlans
                .Where(p => p.Tenant == tenantCode && 
                           p.CreatedAt >= startDate && 
                           p.CreatedAt <= endDate && 
                           p.Status == "Completed" && 
                           !p.IsDeleted)
                .CountAsync();
            
            summary["TotalPlans"] = totalPlans;
            summary["CompletedPlans"] = completedPlans;
            summary["PlanSuccessRate"] = totalPlans > 0 ? (double)completedPlans / totalPlans : 0.0;
            
            // Cost summary
            var totalCost = await _context.ExecutionPlans
                .Where(p => p.Tenant == tenantCode && 
                           p.CreatedAt >= startDate && 
                           p.CreatedAt <= endDate && 
                           !p.IsDeleted)
                .SumAsync(p => p.TotalCost);
            
            summary["TotalCost"] = totalCost;
            
            // Token summary
            var totalTokens = await _context.ExecutionPlans
                .Where(p => p.Tenant == tenantCode && 
                           p.CreatedAt >= startDate && 
                           p.CreatedAt <= endDate && 
                           !p.IsDeleted)
                .SumAsync(p => p.TotalTokens);
            
            summary["TotalTokens"] = totalTokens;
            
            // Tool usage summary
            var toolUsage = await _context.ToolUsageAnalytics
                .Where(t => t.Tenant == tenantCode && 
                           t.LastUsedAt >= startDate && 
                           t.LastUsedAt <= endDate && 
                           !t.IsDeleted)
                .ToListAsync();
            
            summary["TotalToolsUsed"] = toolUsage.Count;
            summary["MostUsedTool"] = toolUsage.OrderByDescending(t => t.TotalExecutions).FirstOrDefault()?.ToolName ?? "None";
            
            return summary;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting analytics summary for tenant: {TenantCode}", tenantCode);
            return new Dictionary<string, object>();
        }
    }

    public async Task<List<Dictionary<string, object>>> GetPerformanceTrendsAsync(string tenantCode, string metricType, DateTime startDate, DateTime endDate, string interval = "day")
    {
        try
        {
            var trends = new List<Dictionary<string, object>>();
            var currentDate = startDate;
            
            while (currentDate <= endDate)
            {
                var endOfInterval = interval switch
                {
                    "hour" => currentDate.AddHours(1),
                    "day" => currentDate.AddDays(1),
                    "week" => currentDate.AddWeeks(1),
                    "month" => currentDate.AddMonths(1),
                    _ => currentDate.AddDays(1)
                };
                
                var averageValue = await GetAverageMetricValueAsync(metricType, null, currentDate, endOfInterval);
                
                trends.Add(new Dictionary<string, object>
                {
                    ["Date"] = currentDate,
                    ["Value"] = averageValue,
                    ["Interval"] = interval
                });
                
                currentDate = endOfInterval;
            }
            
            return trends;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting performance trends for tenant: {TenantCode}, metric: {MetricType}", tenantCode, metricType);
            return new List<Dictionary<string, object>>();
        }
    }

    public async Task<List<Dictionary<string, object>>> GetCostAnalysisAsync(string tenantCode, DateTime startDate, DateTime endDate)
    {
        try
        {
            var costAnalysis = new List<Dictionary<string, object>>();
            
            // Cost by intent type
            var intentCosts = await _context.ExecutionPlans
                .Where(p => p.Tenant == tenantCode && 
                           p.CreatedAt >= startDate && 
                           p.CreatedAt <= endDate && 
                           !p.IsDeleted)
                .GroupBy(p => p.IntentType)
                .Select(g => new Dictionary<string, object>
                {
                    ["Category"] = "Intent",
                    ["Subcategory"] = g.Key,
                    ["TotalCost"] = g.Sum(p => p.TotalCost),
                    ["AverageCost"] = g.Average(p => p.TotalCost),
                    ["Count"] = g.Count()
                })
                .ToListAsync();
            
            costAnalysis.AddRange(intentCosts);
            
            // Cost by tool
            var toolCosts = await _context.PlanSteps
                .Where(s => s.ExecutionPlan.Tenant == tenantCode && 
                           s.CreatedAt >= startDate && 
                           s.CreatedAt <= endDate && 
                           !s.IsDeleted)
                .GroupBy(s => s.Tool)
                .Select(g => new Dictionary<string, object>
                {
                    ["Category"] = "Tool",
                    ["Subcategory"] = g.Key,
                    ["TotalCost"] = g.Sum(s => s.Cost),
                    ["AverageCost"] = g.Average(s => s.Cost),
                    ["Count"] = g.Count()
                })
                .ToListAsync();
            
            costAnalysis.AddRange(toolCosts);
            
            return costAnalysis;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cost analysis for tenant: {TenantCode}", tenantCode);
            return new List<Dictionary<string, object>>();
        }
    }

    public async Task<List<Dictionary<string, object>>> GetToolPerformanceComparisonAsync(string tenantCode, DateTime startDate, DateTime endDate)
    {
        try
        {
            return await _context.ToolUsageAnalytics
                .Where(t => t.Tenant == tenantCode && 
                           t.LastUsedAt >= startDate && 
                           t.LastUsedAt <= endDate && 
                           !t.IsDeleted)
                .Select(t => new Dictionary<string, object>
                {
                    ["ToolName"] = t.ToolName,
                    ["ToolCategory"] = t.ToolCategory,
                    ["TotalExecutions"] = t.TotalExecutions,
                    ["SuccessRate"] = t.SuccessRate,
                    ["AverageExecutionTime"] = t.AverageExecutionTime,
                    ["TotalCost"] = t.TotalCost,
                    ["TotalTokens"] = t.TotalTokens,
                    ["LastUsedAt"] = t.LastUsedAt
                })
                .OrderByDescending(t => t["TotalExecutions"])
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tool performance comparison for tenant: {TenantCode}", tenantCode);
            return new List<Dictionary<string, object>>();
        }
    }

    #endregion

    #region Cleanup and Maintenance

    public async Task<int> CleanupOldAnalyticsDataAsync(DateTime cutoffDate)
    {
        try
        {
            var deletedCount = 0;
            
            // Clean up old execution plans
            var oldPlans = await _context.ExecutionPlans
                .Where(p => p.CreatedAt < cutoffDate && !p.IsDeleted)
                .ToListAsync();
            
            foreach (var plan in oldPlans)
            {
                plan.IsDeleted = true;
                plan.DeletedAt = DateTime.UtcNow;
                deletedCount++;
            }
            
            // Clean up old metrics
            var oldMetrics = await _context.ExecutionMetrics
                .Where(m => m.MetricDate < cutoffDate && !m.IsDeleted)
                .ToListAsync();
            
            foreach (var metric in oldMetrics)
            {
                metric.IsDeleted = true;
                metric.DeletedAt = DateTime.UtcNow;
                deletedCount++;
            }
            
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Cleaned up {DeletedCount} old analytics records before {CutoffDate}", deletedCount, cutoffDate);
            return deletedCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cleaning up old analytics data before {CutoffDate}", cutoffDate);
            return 0;
        }
    }

    public async Task<bool> ArchiveAnalyticsDataAsync(DateTime cutoffDate, string archiveLocation)
    {
        try
        {
            // This is a placeholder implementation
            // In a real scenario, you would export data to files or move to archival storage
            _logger.LogInformation("Archiving analytics data before {CutoffDate} to {ArchiveLocation}", cutoffDate, archiveLocation);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error archiving analytics data before {CutoffDate}", cutoffDate);
            return false;
        }
    }

    #endregion
}
