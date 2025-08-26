using AssistantDemo.Core.Entities;

namespace AssistantDemo.Core.Interfaces;

/// <summary>
/// Repository interface for execution analytics data
/// </summary>
public interface IExecutionAnalyticsRepository
{
    // Execution Plan Management
    Task<ExecutionPlanEntity> CreateExecutionPlanAsync(ExecutionPlanEntity plan);
    Task<ExecutionPlanEntity?> GetExecutionPlanAsync(Guid planId);
    Task<List<ExecutionPlanEntity>> GetExecutionPlansByTenantAsync(string tenantCode, int skip = 0, int take = 100);
    Task<List<ExecutionPlanEntity>> GetExecutionPlansByUserAsync(Guid userId, int skip = 0, int take = 100);
    Task<List<ExecutionPlanEntity>> GetExecutionPlansByIntentAsync(string intentType, int skip = 0, int take = 100);
    Task<bool> UpdateExecutionPlanAsync(ExecutionPlanEntity plan);
    Task<bool> DeleteExecutionPlanAsync(Guid planId);
    
    // Plan Step Management
    Task<PlanStepEntity> CreatePlanStepAsync(PlanStepEntity step);
    Task<PlanStepEntity?> GetPlanStepAsync(Guid stepId);
    Task<List<PlanStepEntity>> GetPlanStepsAsync(Guid planId);
    Task<bool> UpdatePlanStepAsync(PlanStepEntity step);
    Task<bool> DeletePlanStepAsync(Guid stepId);
    
    // Execution Result Management
    Task<ExecutionResultEntity> CreateExecutionResultAsync(ExecutionResultEntity result);
    Task<ExecutionResultEntity?> GetExecutionResultAsync(Guid resultId);
    Task<List<ExecutionResultEntity>> GetExecutionResultsByPlanAsync(Guid planId);
    Task<bool> UpdateExecutionResultAsync(ExecutionResultEntity result);
    Task<bool> DeleteExecutionResultAsync(Guid resultId);
    
    // Step Execution Result Management
    Task<StepExecutionResultEntity> CreateStepExecutionResultAsync(StepExecutionResultEntity result);
    Task<StepExecutionResultEntity?> GetStepExecutionResultAsync(Guid resultId);
    Task<List<StepExecutionResultEntity>> GetStepExecutionResultsByStepAsync(Guid stepId);
    Task<bool> UpdateStepExecutionResultAsync(StepExecutionResultEntity result);
    Task<bool> DeleteStepExecutionResultAsync(Guid resultId);
    
    // Metrics Management
    Task<ExecutionMetricsEntity> CreateExecutionMetricAsync(ExecutionMetricsEntity metric);
    Task<List<ExecutionMetricsEntity>> GetMetricsByTypeAsync(string metricType, DateTime startDate, DateTime endDate);
    Task<List<ExecutionMetricsEntity>> GetMetricsByCategoryAsync(string category, DateTime startDate, DateTime endDate);
    Task<double> GetAverageMetricValueAsync(string metricType, string? category = null, DateTime? startDate = null, DateTime? endDate = null);
    
    // Insights Management
    Task<ExecutionInsightEntity> CreateExecutionInsightAsync(ExecutionInsightEntity insight);
    Task<List<ExecutionInsightEntity>> GetInsightsByTypeAsync(string insightType, int limit = 100);
    Task<List<ExecutionInsightEntity>> GetInsightsBySeverityAsync(string severity, int limit = 100);
    Task<bool> UpdateInsightImplementationStatusAsync(Guid insightId, bool isImplemented);
    
    // Tool Usage Analytics
    Task<ToolUsageAnalyticsEntity> CreateOrUpdateToolUsageAsync(string toolName, string toolCategory, bool isSuccess, TimeSpan executionTime, double cost, int tokens);
    Task<List<ToolUsageAnalyticsEntity>> GetToolUsageAnalyticsAsync(string tenantCode, DateTime startDate, DateTime endDate);
    Task<ToolUsageAnalyticsEntity?> GetToolUsageByToolAsync(string toolName);
    
    // Intent Analytics
    Task<IntentAnalyticsEntity> CreateOrUpdateIntentAnalyticsAsync(string intentType, string? intentSubtype, double confidence, bool isSuccess, TimeSpan executionTime, double cost, int tokens);
    Task<List<IntentAnalyticsEntity>> GetIntentAnalyticsAsync(string tenantCode, DateTime startDate, DateTime endDate);
    Task<IntentAnalyticsEntity?> GetIntentAnalyticsByTypeAsync(string intentType);
    
    // Analytics Queries
    Task<Dictionary<string, object>> GetAnalyticsSummaryAsync(string tenantCode, DateTime startDate, DateTime endDate);
    Task<List<Dictionary<string, object>>> GetPerformanceTrendsAsync(string tenantCode, string metricType, DateTime startDate, DateTime endDate, string interval = "day");
    Task<List<Dictionary<string, object>>> GetCostAnalysisAsync(string tenantCode, DateTime startDate, DateTime endDate);
    Task<List<Dictionary<string, object>>> GetToolPerformanceComparisonAsync(string tenantCode, DateTime startDate, DateTime endDate);
    
    // Cleanup and Maintenance
    Task<int> CleanupOldAnalyticsDataAsync(DateTime cutoffDate);
    Task<bool> ArchiveAnalyticsDataAsync(DateTime cutoffDate, string archiveLocation);
}
