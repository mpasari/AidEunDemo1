using AssistantDemo.Core.Entities;

namespace AssistantDemo.Prompts.Services;

public interface IPromptAnalyticsService
{
    Task<PromptAnalyticsSummary> GetAnalyticsSummaryAsync(string tenantCode, DateTime from, DateTime to);
    Task<List<PromptOptimizationRecommendation>> GetOptimizationRecommendationsAsync(string tenantCode);
    Task<PromptQualityReport> GenerateQualityReportAsync(Guid promptId, int versionNumber, string tenantCode);
}

public class PromptAnalyticsService : IPromptAnalyticsService
{
    private readonly Dictionary<Guid, SystemPrompt> _prompts;
    private readonly Dictionary<Guid, PromptExecution> _executions;

    public PromptAnalyticsService(
        Dictionary<Guid, SystemPrompt> prompts,
        Dictionary<Guid, PromptExecution> executions)
    {
        _prompts = prompts;
        _executions = executions;
    }

    public async Task<PromptAnalyticsSummary> GetAnalyticsSummaryAsync(string tenantCode, DateTime from, DateTime to)
    {
        var tenantPrompts = _prompts.Values.Where(p => p.Tenant.TenantCode == tenantCode).ToList();
        var tenantExecutions = _executions.Values.Where(e => e.TenantCode == tenantCode && e.ExecutedAt >= from && e.ExecutedAt <= to).ToList();

        var summary = new PromptAnalyticsSummary
        {
            TotalPrompts = tenantPrompts.Count,
            ActivePrompts = tenantPrompts.Count(p => p.Status == PromptStatus.Active),
            TotalExecutions = tenantExecutions.Count,
            SuccessfulExecutions = tenantExecutions.Count(e => e.IsSuccess),
            FailedExecutions = tenantExecutions.Count(e => !e.IsSuccess),
            AverageExecutionTime = tenantExecutions.Any() ? tenantExecutions.Average(e => e.ExecutionTime.TotalMilliseconds) : 0,
            TotalCost = tenantExecutions.Sum(e => e.Cost),
            AverageEffectivenessScore = tenantPrompts.Any() ? tenantPrompts.Average(p => p.AverageEffectivenessScore) : 0
        };

        return await Task.FromResult(summary);
    }

    public async Task<List<PromptOptimizationRecommendation>> GetOptimizationRecommendationsAsync(string tenantCode)
    {
        var recommendations = new List<PromptOptimizationRecommendation>();
        var tenantPrompts = _prompts.Values.Where(p => p.Tenant.TenantCode == tenantCode).ToList();

        foreach (var prompt in tenantPrompts)
        {
            var promptExecutions = _executions.Values.Where(e => e.PromptVersionId == prompt.CurrentVersion.Id).ToList();
            
            if (!promptExecutions.Any()) continue;

            var avgExecutionTime = promptExecutions.Average(e => e.ExecutionTime.TotalMilliseconds);
            var successRate = (double)promptExecutions.Count(e => e.IsSuccess) / promptExecutions.Count;

            if (avgExecutionTime > 2000)
            {
                recommendations.Add(new PromptOptimizationRecommendation
                {
                    PromptId = prompt.Id,
                    PromptName = prompt.Name,
                    Category = "Performance",
                    Priority = "High",
                    Issue = "Slow execution time",
                    Recommendation = "Consider optimizing prompt content or using a faster model"
                });
            }

            if (successRate < 0.8)
            {
                recommendations.Add(new PromptOptimizationRecommendation
                {
                    PromptId = prompt.Id,
                    PromptName = prompt.Name,
                    Category = "Quality",
                    Priority = "High",
                    Issue = "Low success rate",
                    Recommendation = "Review and improve prompt clarity"
                });
            }
        }

        return await Task.FromResult(recommendations);
    }

    public async Task<PromptQualityReport> GenerateQualityReportAsync(Guid promptId, int versionNumber, string tenantCode)
    {
        if (!_prompts.TryGetValue(promptId, out var prompt))
            throw new ArgumentException($"Prompt with ID {promptId} not found");

        var version = prompt.Versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
        if (version == null)
            throw new ArgumentException($"Version {versionNumber} not found for prompt {promptId}");

        var promptExecutions = _executions.Values.Where(e => e.PromptVersionId == version.Id).ToList();

        var report = new PromptQualityReport
        {
            PromptId = promptId,
            PromptName = prompt.Name,
            VersionNumber = versionNumber,
            GeneratedAt = DateTime.UtcNow,
            OverallScore = CalculateOverallQualityScore(version, promptExecutions),
            ContentQuality = new QualityMetric
            {
                Score = CalculateContentQualityScore(version),
                Issues = AnalyzeContentIssues(version),
                Recommendations = GenerateContentRecommendations(version)
            }
        };

        return await Task.FromResult(report);
    }

    private static double CalculateOverallQualityScore(SystemPromptVersion version, List<PromptExecution> executions)
    {
        var contentScore = CalculateContentQualityScore(version);
        var performanceScore = executions.Any() ? 
            (double)executions.Count(e => e.IsSuccess) / executions.Count * 100 : 0;

        return (contentScore * 0.6 + performanceScore * 0.4);
    }

    private static double CalculateContentQualityScore(SystemPromptVersion version)
    {
        var score = 100.0;

        if (string.IsNullOrWhiteSpace(version.Content)) score -= 50;
        if (version.TokenCount > 4000) score -= 20;
        if (version.Examples.Count < 2) score -= 10;

        return Math.Max(0, score);
    }

    private static List<string> AnalyzeContentIssues(SystemPromptVersion version)
    {
        var issues = new List<string>();

        if (string.IsNullOrWhiteSpace(version.Content))
            issues.Add("Prompt content is empty");

        if (version.TokenCount > 4000)
            issues.Add($"High token count ({version.TokenCount}) may increase costs");

        if (version.Examples.Count < 2)
            issues.Add("Insufficient examples for effective learning");

        return issues;
    }

    private static List<string> GenerateContentRecommendations(SystemPromptVersion version)
    {
        var recommendations = new List<string>();

        if (version.TokenCount > 4000)
            recommendations.Add("Simplify prompt content and remove redundant instructions");

        if (version.Examples.Count < 2)
            recommendations.Add("Add 2-3 concrete examples to improve model understanding");

        return recommendations;
    }
}

public record PromptAnalyticsSummary
{
    public int TotalPrompts { get; init; }
    public int ActivePrompts { get; init; }
    public int TotalExecutions { get; init; }
    public int SuccessfulExecutions { get; init; }
    public int FailedExecutions { get; init; }
    public double AverageExecutionTime { get; init; }
    public double TotalCost { get; init; }
    public double AverageEffectivenessScore { get; init; }
}

public record PromptOptimizationRecommendation
{
    public Guid PromptId { get; init; }
    public string PromptName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Priority { get; init; } = string.Empty;
    public string Issue { get; init; } = string.Empty;
    public string Recommendation { get; init; } = string.Empty;
}

public record PromptQualityReport
{
    public Guid PromptId { get; init; }
    public string PromptName { get; init; } = string.Empty;
    public int VersionNumber { get; init; }
    public DateTime GeneratedAt { get; init; }
    public double OverallScore { get; init; }
    public QualityMetric ContentQuality { get; init; } = new();
}

public record QualityMetric
{
    public double Score { get; init; }
    public List<string> Issues { get; init; } = new();
    public List<string> Recommendations { get; init; } = new();
}
