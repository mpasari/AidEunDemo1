# Semantic Kernel Orchestration Service - Usage Examples

## Overview

This document provides comprehensive examples of how to use the new Semantic Kernel AI Orchestration Service for real-world scenarios. The service now includes:

- **Real Semantic Kernel Integration** - Actual AI-powered intent classification and plan generation
- **Realistic Tools** - Web search, document search, API calling, A2A communication, MCP operations
- **Advanced Orchestration** - Conditional logic, parallel execution, human-in-the-loop
- **Plan Reuse & Caching** - Intelligent caching and plan optimization
- **Performance Tracking** - Token consumption and cost monitoring

## Example 1: Web Search and Analysis Workflow

### Scenario
User wants to search for current information about AI trends and analyze the results.

### User Input
```
"Search for the latest AI trends in 2024 and analyze the key developments"
```

### Expected AI-Generated Plan
```json
{
  "name": "AI Trends Research and Analysis",
  "description": "Search for current AI trends and perform analysis",
  "steps": [
    {
      "order": 1,
      "name": "Web Search for AI Trends",
      "tool": "web_search_tool",
      "parameters": {
        "query": "AI trends 2024 artificial intelligence developments",
        "limit": 10,
        "region": "Global"
      },
      "condition": null,
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:05:00",
      "retryCount": 3
    },
    {
      "order": 2,
      "name": "Document Search for Context",
      "tool": "document_search_tool",
      "parameters": {
        "query": "AI trends analysis reports",
        "source": "Knowledge Base",
        "limit": 5
      },
      "condition": null,
      "canExecuteInParallel": true,
      "requiresHumanInput": false,
      "timeout": "00:03:00",
      "retryCount": 2
    },
    {
      "order": 3,
      "name": "Data Analysis of Results",
      "tool": "data_analyzer_tool",
      "parameters": {
        "data": "{{step_1_output}}",
        "analysisType": "trend_analysis",
        "options": {
          "extract_key_themes": true,
          "identify_patterns": true,
          "generate_insights": true
        }
      },
      "condition": "{{step_1_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:10:00",
      "retryCount": 2
    },
    {
      "order": 4,
      "name": "Human Review and Approval",
      "tool": "general_response_tool",
      "parameters": {
        "input": "Please review the AI trends analysis and confirm if you want me to proceed with generating a summary report",
        "context": "Analysis completion"
      },
      "condition": "{{step_3_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": true,
      "timeout": "00:15:00",
      "retryCount": 1
    }
  ]
}
```

### Execution Flow
1. **Intent Classification**: AI identifies this as a `web_search` + `data_analysis` intent
2. **Tool Identification**: AI selects `web_search_tool`, `document_search_tool`, and `data_analyzer_tool`
3. **Plan Generation**: AI creates a multi-step plan with conditional logic and human input
4. **Execution**: 
   - Step 1: Web search executes (can run in parallel with step 2)
   - Step 2: Document search executes (parallel with step 1)
   - Step 3: Data analysis runs after step 1 completes
   - Step 4: Pauses for human input
5. **Plan Reuse**: If similar request comes later, the plan is reused and adapted

## Example 2: Multi-Agent Collaboration (A2A + MCP)

### Scenario
User wants to coordinate multiple AI agents to solve a complex business problem.

### User Input
```
"Coordinate with the sales agent and marketing agent to analyze Q4 performance and create a joint strategy"
```

### Expected AI-Generated Plan
```json
{
  "name": "Multi-Agent Business Strategy",
  "description": "Coordinate multiple agents for business analysis and strategy",
  "steps": [
    {
      "order": 1,
      "name": "Contact Sales Agent",
      "tool": "a2a_tool",
      "parameters": {
        "agentId": "sales_agent_001",
        "message": "Please provide Q4 sales performance data and key metrics",
        "context": {
          "request_type": "performance_data",
          "timeframe": "Q4 2024",
          "priority": "high"
        }
      },
      "condition": null,
      "canExecuteInParallel": true,
      "requiresHumanInput": false,
      "timeout": "00:10:00",
      "retryCount": 3
    },
    {
      "order": 2,
      "name": "Contact Marketing Agent",
      "tool": "a2a_tool",
      "parameters": {
        "agentId": "marketing_agent_001",
        "message": "Please provide Q4 marketing campaign results and ROI analysis",
        "context": {
          "request_type": "campaign_results",
          "timeframe": "Q4 2024",
          "priority": "high"
        }
      },
      "condition": null,
      "canExecuteInParallel": true,
      "requiresHumanInput": false,
      "timeout": "00:10:00",
      "retryCount": 3
    },
    {
      "order": 3,
      "name": "Wait for Agent Responses",
      "tool": "general_response_tool",
      "parameters": {
        "input": "Waiting for both agents to respond with their data",
        "context": "Coordination"
      },
      "condition": "{{step_1_success}} && {{step_2_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:15:00",
      "retryCount": 1
    },
    {
      "order": 4,
      "name": "MCP Context Integration",
      "tool": "mcp_tool",
      "parameters": {
        "operation": "integrate_context",
        "parameters": {
          "sales_data": "{{step_1_output}}",
          "marketing_data": "{{step_2_output}}",
          "integration_type": "business_strategy"
        },
        "modelContext": "business_analysis"
      },
      "condition": "{{step_3_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:20:00",
      "retryCount": 2
    },
    {
      "order": 5,
      "name": "Generate Joint Strategy",
      "tool": "data_analyzer_tool",
      "parameters": {
        "data": "{{step_4_output}}",
        "analysisType": "strategy_generation",
        "options": {
          "include_recommendations": true,
          "prioritize_actions": true,
          "estimate_impact": true
        }
      },
      "condition": "{{step_4_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:15:00",
      "retryCount": 2
    }
  ]
}
```

### Execution Flow
1. **Parallel Execution**: Steps 1 and 2 run simultaneously (both agents contacted at once)
2. **Conditional Logic**: Step 3 only runs when both agents respond successfully
3. **MCP Integration**: Step 4 uses Model Context Protocol to integrate data from multiple sources
4. **Strategy Generation**: Final step creates actionable business strategy

## Example 3: API Integration with Error Handling

### Scenario
User wants to fetch data from multiple external APIs and handle potential failures gracefully.

### User Input
```
"Fetch customer data from CRM API, payment data from Stripe, and create a unified customer profile"
```

### Expected AI-Generated Plan
```json
{
  "name": "Multi-API Customer Profile",
  "description": "Integrate data from multiple APIs with error handling",
  "steps": [
    {
      "order": 1,
      "name": "Fetch CRM Data",
      "tool": "api_caller_tool",
      "parameters": {
        "url": "https://api.crm.company.com/customers",
        "method": "GET",
        "headers": {
          "Authorization": "Bearer {{crm_token}}",
          "Content-Type": "application/json"
        }
      },
      "condition": null,
      "canExecuteInParallel": true,
      "requiresHumanInput": false,
      "timeout": "00:10:00",
      "retryCount": 3
    },
    {
      "order": 2,
      "name": "Fetch Stripe Data",
      "tool": "api_caller_tool",
      "parameters": {
        "url": "https://api.stripe.com/v1/customers",
        "method": "GET",
        "headers": {
          "Authorization": "Bearer {{stripe_token}}",
          "Content-Type": "application/json"
        }
      },
      "condition": null,
      "canExecuteInParallel": true,
      "requiresHumanInput": false,
      "timeout": "00:10:00",
      "retryCount": 3
    },
    {
      "order": 3,
      "name": "Handle CRM Failure",
      "tool": "general_response_tool",
      "parameters": {
        "input": "CRM API is unavailable. Should I proceed with only Stripe data or retry later?",
        "context": "Error handling"
      },
      "condition": "!{{step_1_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": true,
      "timeout": "00:05:00",
      "retryCount": 1
    },
    {
      "order": 4,
      "name": "Handle Stripe Failure",
      "tool": "general_response_tool",
      "parameters": {
        "input": "Stripe API is unavailable. Should I proceed with only CRM data or retry later?",
        "context": "Error handling"
      },
      "condition": "!{{step_2_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": true,
      "timeout": "00:05:00",
      "retryCount": 1
    },
    {
      "order": 5,
      "name": "Create Unified Profile",
      "tool": "data_analyzer_tool",
      "parameters": {
        "data": {
          "crm_data": "{{step_1_output}}",
          "stripe_data": "{{step_2_output}}"
        },
        "analysisType": "profile_integration",
        "options": {
          "merge_strategy": "intelligent",
          "conflict_resolution": "priority_based",
          "data_validation": true
        }
      },
      "condition": "{{step_1_success}} || {{step_2_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:15:00",
      "retryCount": 2
    }
  ]
}
```

### Execution Flow
1. **Parallel API Calls**: Both APIs are called simultaneously for efficiency
2. **Error Handling**: Conditional steps handle API failures gracefully
3. **Human Input**: User decides how to proceed when APIs fail
4. **Graceful Degradation**: Profile creation works with partial data if needed

## Example 4: Document Analysis with Human Review

### Scenario
User wants to analyze a large document collection and get human approval before finalizing insights.

### User Input
```
"Analyze all Q4 reports in our knowledge base and identify key insights, but wait for my approval before generating the final summary"
```

### Expected AI-Generated Plan
```json
{
  "name": "Document Analysis with Human Review",
  "description": "Analyze documents and get human approval for final insights",
  "steps": [
    {
      "order": 1,
      "name": "Search Q4 Reports",
      "tool": "document_search_tool",
      "parameters": {
        "query": "Q4 2024 quarterly reports",
        "source": "Knowledge Base",
        "limit": 50
      },
      "condition": null,
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:05:00",
      "retryCount": 2
    },
    {
      "order": 2,
      "name": "Analyze Document Content",
      "tool": "data_analyzer_tool",
      "parameters": {
        "data": "{{step_1_output}}",
        "analysisType": "document_analysis",
        "options": {
          "extract_key_metrics": true,
          "identify_trends": true,
          "highlight_anomalies": true,
          "generate_insights": true
        }
      },
      "condition": "{{step_1_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:20:00",
      "retryCount": 2
    },
    {
      "order": 3,
      "name": "Present Initial Insights",
      "tool": "general_response_tool",
      "parameters": {
        "input": "I've analyzed {{step_1_total_results}} Q4 reports. Here are the key insights: {{step_2_summary}}. Should I proceed with generating the final summary report?",
        "context": "Human approval required"
      },
      "condition": "{{step_2_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": true,
      "timeout": "00:30:00",
      "retryCount": 1
    },
    {
      "order": 4,
      "name": "Generate Final Summary",
      "tool": "data_analyzer_tool",
      "parameters": {
        "data": "{{step_2_output}}",
        "analysisType": "summary_generation",
        "options": {
          "format": "executive_summary",
          "include_recommendations": true,
          "prioritize_insights": true,
          "add_visualizations": true
        }
      },
      "condition": "{{human_approval}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:15:00",
      "retryCount": 2
    }
  ]
}
```

### Execution Flow
1. **Document Discovery**: Searches knowledge base for relevant documents
2. **AI Analysis**: Performs comprehensive document analysis
3. **Human Review**: Presents insights and waits for approval
4. **Final Generation**: Creates final summary only after human approval

## Example 5: Complex Workflow with Loops and Conditions

### Scenario
User wants to process a batch of customer feedback and continuously improve the analysis until quality thresholds are met.

### User Input
```
"Process customer feedback from the last month, analyze sentiment, identify trends, and keep refining until we reach 95% confidence in our insights"
```

### Expected AI-Generated Plan
```json
{
  "name": "Iterative Customer Feedback Analysis",
  "description": "Process feedback with iterative refinement until quality threshold is met",
  "steps": [
    {
      "order": 1,
      "name": "Initial Feedback Collection",
      "tool": "api_caller_tool",
      "parameters": {
        "url": "https://api.company.com/feedback?period=last_month",
        "method": "GET",
        "headers": {
          "Authorization": "Bearer {{api_token}}"
        }
      },
      "condition": null,
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:10:00",
      "retryCount": 3
    },
    {
      "order": 2,
      "name": "Initial Sentiment Analysis",
      "tool": "data_analyzer_tool",
      "parameters": {
        "data": "{{step_1_output}}",
        "analysisType": "sentiment_analysis",
        "options": {
          "confidence_threshold": 0.95,
          "include_emotions": true,
          "identify_key_themes": true
        }
      },
      "condition": "{{step_1_success}}",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:15:00",
      "retryCount": 2
    },
    {
      "order": 3,
      "name": "Check Quality Threshold",
      "tool": "general_response_tool",
      "parameters": {
        "input": "Current confidence: {{step_2_confidence}}. Target: 95%. Should I refine the analysis?",
        "context": "Quality check"
      },
      "condition": "{{step_2_confidence}} < 0.95",
      "canExecuteInParallel": false,
      "requiresHumanInput": true,
      "timeout": "00:05:00",
      "retryCount": 1
    },
    {
      "order": 4,
      "name": "Refine Analysis",
      "tool": "data_analyzer_tool",
      "parameters": {
        "data": "{{step_1_output}}",
        "analysisType": "enhanced_sentiment_analysis",
        "options": {
          "confidence_threshold": 0.95,
          "include_emotions": true,
          "identify_key_themes": true,
          "use_advanced_algorithms": true,
          "cross_validate_results": true
        }
      },
      "condition": "{{human_approval}} && {{step_2_confidence}} < 0.95",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:20:00",
      "retryCount": 2
    },
    {
      "order": 5,
      "name": "Final Quality Check",
      "tool": "general_response_tool",
      "parameters": {
        "input": "Final confidence: {{step_4_confidence}}. Analysis complete!",
        "context": "Final result"
      },
      "condition": "{{step_4_confidence}} >= 0.95 || {{step_2_confidence}} >= 0.95",
      "canExecuteInParallel": false,
      "requiresHumanInput": false,
      "timeout": "00:01:00",
      "retryCount": 1
    }
  ]
}
```

### Execution Flow
1. **Data Collection**: Gathers customer feedback data
2. **Initial Analysis**: Performs first-pass sentiment analysis
3. **Quality Check**: Evaluates if confidence threshold is met
4. **Iterative Refinement**: If needed, performs enhanced analysis
5. **Completion**: Finalizes when quality threshold is reached

## Performance Features

### Caching Strategy
- **Intent Caching**: Similar user inputs get cached intent classifications
- **Plan Caching**: Successful plans are stored for reuse
- **Tool Result Caching**: API responses and search results are cached
- **Conversation Caching**: Context is efficiently managed

### Parallel Execution
- **Independent Steps**: Automatically identifies parallel execution opportunities
- **Resource Management**: Configurable limits prevent resource exhaustion
- **Dependency Resolution**: Handles step dependencies automatically

### Cost Optimization
- **Token Tracking**: Monitors AI model token consumption
- **Tool Cost Analysis**: Tracks costs per tool execution
- **Optimization Suggestions**: AI recommends cost-effective alternatives

## Error Handling and Recovery

### Graceful Degradation
- **Tool Failures**: Automatically falls back to alternative tools
- **API Timeouts**: Implements retry logic with exponential backoff
- **Partial Results**: Continues execution with available data

### Human-in-the-Loop
- **Decision Points**: Pauses execution for human input when needed
- **Approval Workflows**: Requires human approval for critical decisions
- **Error Resolution**: Human guidance for complex error scenarios

## Monitoring and Analytics

### Execution Metrics
- **Step-by-Step Tracking**: Detailed execution timeline
- **Performance Metrics**: Response times and throughput
- **Cost Analysis**: Token usage and tool costs
- **Success Rates**: Execution success and failure tracking

### AI-Generated Insights
- **Optimization Suggestions**: Automated performance recommendations
- **Trend Analysis**: Historical performance patterns
- **Anomaly Detection**: Automatic detection of performance issues

## Best Practices

### Plan Design
1. **Use Conditional Logic**: Implement smart branching based on results
2. **Enable Parallel Execution**: Identify independent steps for efficiency
3. **Plan for Failures**: Include error handling and recovery steps
4. **Human Input Points**: Add approval checkpoints for critical decisions

### Tool Selection
1. **Match Tools to Intent**: Use AI to identify the best tools
2. **Consider Costs**: Balance performance with cost efficiency
3. **Plan for Fallbacks**: Have alternative tools for critical operations
4. **Validate Parameters**: Ensure tool parameters are correct

### Performance Optimization
1. **Cache Frequently**: Enable caching for repeated operations
2. **Monitor Metrics**: Track execution times and costs
3. **Optimize Plans**: Use AI-generated optimization suggestions
4. **Scale Resources**: Adjust parallel execution limits as needed

## Conclusion

The Semantic Kernel Orchestration Service provides a powerful, production-ready platform for complex AI workflows. With real Semantic Kernel integration, realistic tools, and advanced orchestration features, it can handle enterprise-scale scenarios while maintaining efficiency and reliability.

The service automatically handles:
- **Intent Classification**: AI-powered understanding of user requests
- **Tool Selection**: Intelligent identification of appropriate tools
- **Plan Generation**: AI-created execution plans with optimization
- **Execution Control**: Conditional logic, parallel processing, and human input
- **Performance Monitoring**: Comprehensive tracking and optimization
- **Plan Reuse**: Intelligent caching and adaptation of successful plans

This makes it ideal for building sophisticated AI applications that require coordination between multiple tools, human oversight, and intelligent decision-making.
