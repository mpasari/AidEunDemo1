# Enterprise AI Assistant API Documentation

## Overview
This document provides comprehensive API documentation for all microservices in the Enterprise AI Assistant system. Each service exposes RESTful endpoints with OpenAPI/Swagger documentation.

## Base URLs
- **Development**: `https://localhost:5001`
- **Staging**: `https://staging.assistantdemo.com`
- **Production**: `https://api.assistantdemo.com`

## Authentication
All API endpoints require JWT authentication. Include the token in the Authorization header:

```http
Authorization: Bearer <your-jwt-token>
```

## Common Response Format
```json
{
  "success": true,
  "data": {},
  "message": "Operation completed successfully",
  "timestamp": "2024-01-01T00:00:00Z",
  "requestId": "uuid-here"
}
```

## Error Response Format
```json
{
  "success": false,
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Invalid input parameters",
    "details": [
      "UserId is required",
      "TenantId is required"
    ]
  },
  "timestamp": "2024-01-01T00:00:00Z",
  "requestId": "uuid-here"
}
```

---

## 1. Authentication Service (`/api/auth`)

### Login
**POST** `/api/auth/login`

Authenticate user and receive JWT token.

**Request Body:**
```json
{
  "username": "user@example.com",
  "password": "securepassword"
}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "refresh-token-here",
    "expiresIn": 3600,
    "user": {
      "id": "user-id",
      "username": "user@example.com",
      "email": "user@example.com",
      "firstName": "John",
      "lastName": "Doe",
      "roles": ["NormalUser"]
    }
  }
}
```

### Refresh Token
**POST** `/api/auth/refresh`

Refresh expired access token using refresh token.

**Request Body:**
```json
{
  "refreshToken": "refresh-token-here"
}
```

### Validate Token
**POST** `/api/auth/validate`

Validate JWT token and return user information.

**Headers:**
```http
Authorization: Bearer <jwt-token>
```

---

## 2. AI Service (`/api/ai`)

### Process Input
**POST** `/api/ai/process`

Main endpoint for processing user input through the complete AI pipeline.

**Request Body:**
```json
{
  "userInput": "What's the weather like in New York?",
  "userId": "user-id",
  "tenantId": "tenant-id",
  "context": {
    "sessionId": "session-id",
    "userRole": "NormalUser",
    "previousMessages": []
  }
}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "executionId": "execution-id",
    "intent": {
      "type": "ToolCalling",
      "confidence": 0.95,
      "entities": ["weather", "New York"]
    },
    "plan": {
      "id": "plan-id",
      "steps": [
        {
          "id": "step-1",
          "name": "Get Weather",
          "type": "ToolExecution",
          "tool": "Weather Tool",
          "parameters": {
            "location": "New York"
          }
        }
      ]
    },
    "status": "InProgress"
  }
}
```

### Intent Classification
**POST** `/api/ai/intent/classify`

Classify user input to determine intent.

**Request Body:**
```json
{
  "userInput": "Search for latest AI news",
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

### Plan Generation
**POST** `/api/ai/plan/generate`

Generate execution plan based on intent.

**Request Body:**
```json
{
  "intent": "WebSearch",
  "userInput": "Find information about machine learning",
  "userId": "user-id",
  "tenantId": "tenant-id",
  "context": {
    "searchScope": "academic",
    "maxResults": 10
  }
}
```

### Plan Optimization
**POST** `/api/ai/plan/optimize`

Optimize existing execution plan.

**Request Body:**
```json
{
  "planId": "plan-id",
  "optimizationCriteria": ["Performance", "Cost", "Accuracy"],
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

### Get LLM Providers
**GET** `/api/ai/providers`

Get available LLM providers and their status.

**Response:**
```json
{
  "success": true,
  "data": [
    {
      "id": "openai-gpt4",
      "name": "OpenAI GPT-4",
      "type": "GPT",
      "status": "Available",
      "performance": "High",
      "costPerToken": 0.00003,
      "capabilities": ["Reasoning", "CodeGeneration", "Analysis"]
    }
  ]
}
```

---

## 3. Workflow Service (`/api/workflow`)

### Create Workflow
**POST** `/api/workflow`

Create new workflow definition.

**Request Body:**
```json
{
  "name": "Document Analysis Workflow",
  "description": "Standard workflow for analyzing documents",
  "workflowType": "Sequential",
  "steps": [
    {
      "name": "Upload Document",
      "description": "User uploads document",
      "stepType": "HumanInput",
      "order": 1,
      "isRequired": true
    },
    {
      "name": "Extract Text",
      "description": "Extract text content",
      "stepType": "ToolExecution",
      "order": 2,
      "toolId": "tool-id",
      "isRequired": true
    }
  ],
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

### Execute Workflow
**POST** `/api/workflow/{workflowId}/execute`

Execute workflow with specific parameters.

**Request Body:**
```json
{
  "parameters": {
    "documentId": "doc-id",
    "analysisType": "summary",
    "outputFormat": "markdown"
  },
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

---

## 4. Prompt Management Service (`/api/prompts`)

### Create System Prompt
**POST** `/api/prompts`

Create new system prompt.

**Request Body:**
```json
{
  "name": "Intent Classification v2.0",
  "description": "Enhanced prompt for intent classification",
  "content": "You are an AI assistant that...",
  "version": "2.0.0",
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

### Publish Prompt
**POST** `/api/prompts/{promptId}/publish`

Publish prompt version as active.

**Request Body:**
```json
{
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

### Submit Feedback
**POST** `/api/prompts/{promptId}/feedback`

Submit feedback for prompt improvement.

**Request Body:**
```json
{
  "rating": 4,
  "feedback": "Good prompt but could be more specific",
  "suggestions": "Add examples for edge cases",
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

---

## 5. Knowledge Management Service (`/api/knowledge`)

### Create Knowledge Store
**POST** `/api/knowledge/stores`

Create new knowledge store.

**Request Body:**
```json
{
  "name": "Technical Documentation",
  "description": "Technical knowledge base",
  "settings": {
    "vectorDimension": 1536,
    "similarityThreshold": 0.8,
    "maxResults": 10
  },
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

### Upload Document
**POST** `/api/knowledge/stores/{storeId}/documents`

Upload document to knowledge store.

**Request Body (multipart/form-data):**
```
file: <document-file>
metadata: {
  "title": "API Documentation",
  "description": "REST API guide",
  "tags": ["api", "documentation"],
  "category": "technical"
}
```

### Search Knowledge
**POST** `/api/knowledge/stores/{storeId}/search`

Search knowledge store.

**Request Body:**
```json
{
  "query": "authentication methods",
  "filters": {
    "category": "security",
    "dateRange": {
      "from": "2024-01-01",
      "to": "2024-12-31"
    }
  },
  "maxResults": 10
}
```

---

## 6. MCP Tools Service (`/api/tools`)

### Register MCP Tool
**POST** `/api/tools/mcp`

Register new MCP tool.

**Request Body:**
```json
{
  "name": "Weather Tool",
  "description": "Get weather information",
  "endpoint": "mcp://weather-tool",
  "functions": [
    {
      "name": "getCurrentWeather",
      "description": "Get current weather for location",
      "parameters": {
        "location": "string",
        "units": "celsius|fahrenheit"
      }
    }
  ],
  "authentication": {
    "type": "APIKey",
    "config": {
      "headerName": "X-API-Key"
    }
  },
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

### Execute Tool
**POST** `/api/tools/{toolId}/execute`

Execute tool function.

**Request Body:**
```json
{
  "function": "getCurrentWeather",
  "parameters": {
    "location": "New York",
    "units": "celsius"
  },
  "userId": "user-id",
  "tenantId": "tenant-id"
}
```

---

## 7. Analytics Service (`/api/analytics`)

### Get Performance Metrics
**GET** `/api/analytics/performance`

Get system performance metrics.

**Query Parameters:**
- `startDate`: Start date (ISO 8601)
- `endDate`: End date (ISO 8601)
- `metric`: Metric type (responseTime, throughput, errorRate)
- `granularity`: Time granularity (hour, day, week)

**Response:**
```json
{
  "success": true,
  "data": {
    "metrics": [
      {
        "timestamp": "2024-01-01T00:00:00Z",
        "responseTime": 150,
        "throughput": 1000,
        "errorRate": 0.01
      }
    ],
    "summary": {
      "avgResponseTime": 145,
      "totalRequests": 10000,
      "successRate": 0.99
    }
  }
}
```

### Get User Analytics
**GET** `/api/analytics/users/{userId}`

Get analytics for specific user.

**Response:**
```json
{
  "success": true,
  "data": {
    "userId": "user-id",
    "totalRequests": 150,
    "avgResponseTime": 200,
    "favoriteTools": ["Weather Tool", "Database Tool"],
    "usageByIntent": {
      "WebSearch": 40,
      "ToolCalling": 35,
      "DocumentAnalysis": 25
    }
  }
}
```

---

## 8. Health Checks

### Service Health
**GET** `/api/{service}/health`

Check service health status.

**Response:**
```json
{
  "status": "Healthy",
  "timestamp": "2024-01-01T00:00:00Z",
  "version": "1.0.0",
  "dependencies": {
    "database": "Healthy",
    "redis": "Healthy",
    "externalApis": "Healthy"
  }
}
```

### Readiness Check
**GET** `/api/{service}/health/ready`

Check if service is ready to handle requests.

### Liveness Check
**GET** `/api/{service}/health/live`

Check if service is alive and responsive.

---

## Rate Limiting

All API endpoints are subject to rate limiting:

- **Normal Users**: 100 requests per minute
- **Tenant Admins**: 500 requests per minute
- **System Admins**: 1000 requests per minute

Rate limit headers are included in responses:
```http
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 95
X-RateLimit-Reset: 1640995200
```

---

## Error Codes

| Code | Description | HTTP Status |
|------|-------------|-------------|
| `AUTHENTICATION_FAILED` | Invalid or expired token | 401 |
| `AUTHORIZATION_FAILED` | Insufficient permissions | 403 |
| `VALIDATION_ERROR` | Invalid request parameters | 400 |
| `RESOURCE_NOT_FOUND` | Requested resource not found | 404 |
| `RATE_LIMIT_EXCEEDED` | Too many requests | 429 |
| `INTERNAL_ERROR` | Internal server error | 500 |
| `SERVICE_UNAVAILABLE` | Service temporarily unavailable | 503 |

---

## SDKs and Libraries

### .NET Client
```csharp
using AssistantDemo.Client;

var client = new AssistantDemoClient("https://api.assistantdemo.com", "your-api-key");

var response = await client.AI.ProcessInputAsync(new ProcessInputRequest
{
    UserInput = "What's the weather like?",
    UserId = "user-id",
    TenantId = "tenant-id"
});
```

### JavaScript/TypeScript Client
```typescript
import { AssistantDemoClient } from '@assistantdemo/client';

const client = new AssistantDemoClient('https://api.assistantdemo.com', 'your-api-key');

const response = await client.ai.processInput({
    userInput: "What's the weather like?",
    userId: "user-id",
    tenantId: "tenant-id"
});
```

---

## Support and Documentation

- **API Reference**: Interactive Swagger documentation available at `/swagger`
- **SDK Documentation**: [https://docs.assistantdemo.com/sdk](https://docs.assistantdemo.com/sdk)
- **Support**: [support@assistantdemo.com](mailto:support@assistantdemo.com)
- **Community**: [https://community.assistantdemo.com](https://community.assistantdemo.com)
