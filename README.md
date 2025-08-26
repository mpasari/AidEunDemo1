# Enterprise AI Assistant

A modular, headless AI assistant service built in C# using .NET 9.0 that helps enterprise users interact with tools like APIs, MCPs, and other agents. The system is designed for high performance, modularity, and extensibility.

## 🚀 Quick Start

### Prerequisites
- .NET 9.0 SDK
- Docker and Docker Compose
- SQL Server (or use the provided Docker setup)

### Local Development
```bash
# Clone the repository
git clone <repository-url>
cd AssistantDemo1

# Start infrastructure services
docker-compose up -d

# Build the solution
dotnet build

# Run tests
dotnet test

# Start individual services
dotnet run --project src/AssistantDemo.Gateway
dotnet run --project src/AssistantDemo.Auth
dotnet run --project src/AssistantDemo.AI
```

## 🏗️ Architecture

### System Design Principles
- **Modular & Headless**: Service-oriented architecture with clear separation of concerns
- **High Performance**: Fast response times with intelligent caching and optimization
- **Extensible**: Plugin-based architecture for tools, LLMs, and storage providers
- **Multi-LLM Strategy**: Different models for different tasks (reasoning vs. simple tasks)
- **Quality Assurance**: LLM-based response evaluation before user delivery

### Core Components
1. **Intent Processing Engine** - Natural language understanding and intent extraction
2. **Planning Engine** - Execution plan generation and optimization
3. **Tool Service** - Modular tool management (APIs, MCPs, custom tools)
4. **Execution Engine** - Plan execution with monitoring and caching
5. **Knowledge Management** - Vector and relational database integration
6. **Response Quality Engine** - LLM-based response evaluation
7. **Caching Service** - Multi-level caching for performance optimization
8. **Chat Management** - Conversation persistence and context management

## 🗂️ Project Structure

```
AssistantDemo1/
├── src/                                    # Source code
│   ├── AssistantDemo.Core/                 # Domain models and business logic
│   ├── AssistantDemo.Application/          # Application services and DTOs
│   ├── AssistantDemo.Infrastructure/      # Data access and external services
│   ├── AssistantDemo.Auth/                # Authentication and authorization
│   ├── AssistantDemo.AI/                  # AI services (Intent, Planning, Execution)
│   ├── AssistantDemo.Workflow/            # Workflow management
│   ├── AssistantDemo.Prompts/             # System prompt management
│   ├── AssistantDemo.Knowledge/           # Knowledge management
│   ├── AssistantDemo.Tools/               # Tool implementations
│   ├── AssistantDemo.Caching/             # Caching services
│   ├── AssistantDemo.Tenants/             # Multi-tenancy management
│   ├── AssistantDemo.Conversations/       # Conversation management
│   ├── AssistantDemo.Gateway/             # API Gateway
│   ├── AssistantDemo.Frontend/            # React frontend application
│   ├── AssistantDemo.Playground/          # Testing and development playground
│   └── AssistantDemo.Analytics/           # Analytics and monitoring
├── tests/                                  # Test projects
│   ├── AssistantDemo.UnitTests/           # Unit tests
│   ├── AssistantDemo.IntegrationTests/    # Integration tests
│   └── AssistantDemo.PerformanceTests/    # Performance tests
├── docs/                                   # Documentation
├── scripts/                                # Build and deployment scripts
├── mock-data/                              # Mock data for testing
├── monitoring/                             # Monitoring configuration
└── docker-compose.yml                      # Infrastructure services
```

## 🧪 Testing

### Test Categories
- **Unit Tests**: 70% - Fast, isolated, test individual components
- **Integration Tests**: 20% - Test component interactions
- **Performance Tests**: 10% - Test performance and scalability

### Running Tests
```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test tests/AssistantDemo.UnitTests/
dotnet test tests/AssistantDemo.IntegrationTests/
dotnet test tests/AssistantDemo.PerformanceTests/

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Performance Testing
```bash
# Run benchmarks
dotnet run --project tests/AssistantDemo.PerformanceTests/

# Run load tests
dotnet test tests/AssistantDemo.PerformanceTests/ --filter "Category=LoadTest"
```

## 📊 Monitoring & Observability

### Infrastructure Monitoring
- **Prometheus**: Metrics collection
- **Grafana**: Dashboards and visualization
- **Jaeger**: Distributed tracing
- **Elasticsearch + Kibana**: Log aggregation and analysis

### Application Metrics
- Response times and throughput
- Error rates and availability
- Resource utilization (CPU, memory, I/O)
- Custom business metrics

### Health Checks
All services expose health check endpoints:
- `/health` - Overall service health
- `/health/ready` - Service readiness
- `/health/live` - Service liveness

## 🔐 Security

### Authentication & Authorization
- **JWT-based authentication**
- **Role-based access control (RBAC)**
- **Multi-tenant isolation**
- **API key management for tools**

### Data Protection
- **PII data encryption**
- **Secure storage of API keys**
- **Audit logging**
- **Data retention policies**

## 🚀 Deployment

### Docker Deployment
```bash
# Build images
docker build -t assistantdemo-ai:latest -f src/AssistantDemo.AI/Dockerfile .
docker build -t assistantdemo-auth:latest -f src/AssistantDemo.Auth/Dockerfile .

# Run with Docker Compose
docker-compose -f docker-compose.prod.yml up -d
```

### Kubernetes Deployment
```bash
# Deploy with Helm
helm install assistant-demo charts/assistant-demo \
  --namespace assistant-demo \
  --create-namespace
```

### Azure Deployment
```bash
# Deploy to Azure Container Registry
az acr build --registry assistantdemoacr --image assistantdemo-ai:latest .

# Deploy to AKS
helm install assistant-demo charts/assistant-demo \
  --namespace assistant-demo \
  --values charts/assistant-demo/values.azure.yaml
```

## 📚 Documentation

- **[API Documentation](docs/API_Documentation.md)** - Complete API reference
- **[Deployment Guide](docs/Deployment_Guide.md)** - Deployment instructions
- **[Testing Strategy](docs/Testing_Strategy.md)** - Testing guidelines and examples
- **[Milestone Documentation](docs/)** - Development progress and milestones

## 🎯 Development Progress

### ✅ Completed Milestones

#### Milestone 1: Project Foundation ✅
- Solution architecture setup
- Project structure creation
- Basic project files and dependencies
- Docker Compose infrastructure setup

#### Milestone 2: Core Infrastructure ✅
- Domain models and entities
- Core business logic interfaces
- Infrastructure layer foundation
- Basic dependency injection configuration

#### Milestone 3: AI Core Services ✅
- Intent Processing Engine
- Planning Engine
- AI Router Service
- AI Orchestrator Service
- Mock Execution Service
- Comprehensive unit tests

#### Milestone 4: Advanced Features ✅
- Workflow management interfaces
- Prompt management interfaces
- Knowledge management interfaces
- MCP tool integration interfaces
- Service project configurations

#### Milestone 5: Testing & Optimization ✅
- Comprehensive testing framework
- Integration tests with WebApplicationFactory
- Performance benchmarks with BenchmarkDotNet
- Test data seeding and management
- API documentation and deployment guides
- Testing strategy and best practices

#### Milestone 6: Data Layer Implementation ✅
- Entity Framework Core setup and configuration
- Comprehensive entity configurations for all 30+ entities
- Database context with proper relationships and indexing
- Migration infrastructure and setup scripts
- Performance-optimized database schema design
- Multi-tenancy and soft delete support

#### Milestone 7: Repository Pattern & Data Access ✅
- Repository interfaces and implementations
- Unit of Work pattern for transaction management
- Specialized repositories for complex entity operations
- Query Specification pattern for complex queries
- High-level data access service abstraction
- Comprehensive test coverage for all data access components

#### Milestone 8: Tool Integration ✅
- MCP tool implementations
- API tool management
- Swagger/OpenAPI specification import
- Tool marketplace foundation

### 🚧 In Progress
- Real execution engine (replacing mock)
- React frontend development

### 📋 Upcoming Milestones

#### Milestone 9: Knowledge Management ✅
- Document processing pipeline with multiple processors
- Intelligent chunking with fixed, semantic, and hybrid strategies
- Vector embeddings using OpenAI-compatible APIs
- Qdrant vector database integration
- Hybrid search combining vector, text, and metadata search
- Knowledge store management and organization
- RESTful API endpoints for all operations
- Comprehensive unit testing coverage

#### Milestone 10: Frontend Development ✅
- React application setup with TypeScript and Vite
- Persona-based authentication system
- Interactive chat interface for AI interactions
- Comprehensive tool testing interface
- Knowledge management interface
- Settings and preferences management
- Responsive design with dark/light theme support

#### Milestone 11: Advanced Features ✅
- **Visual workflow editor** - Drag-and-drop workflow creation with validation and templates
- **Advanced prompt management** - Comprehensive prompt lifecycle management with versioning, testing, and optimization
- **Advanced analytics dashboard** - Real-time insights into system performance, costs, and user behavior
- **Business intelligence** - Actionable insights for decision-making and optimization

## 🛠️ Technology Stack

### Backend
- **Framework**: .NET 9.0, C# 12
- **Web Framework**: ASP.NET Core
- **Database**: SQL Server, Entity Framework Core
- **Cache**: Redis
- **Vector Database**: Qdrant
- **Message Queue**: RabbitMQ
- **Search**: Elasticsearch

### Frontend
- **Framework**: React 18, TypeScript
- **Styling**: Tailwind CSS
- **State Management**: React Query, Zustand
- **UI Components**: Headless UI, Radix UI

### Infrastructure
- **Containerization**: Docker, Docker Compose
- **Orchestration**: Kubernetes
- **Monitoring**: Prometheus, Grafana, Jaeger
- **CI/CD**: GitHub Actions

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

- **Documentation**: [https://docs.assistantdemo.com](https://docs.assistantdemo.com)
- **Issues**: [GitHub Issues](https://github.com/your-org/assistant-demo/issues)
- **Community**: [https://community.assistantdemo.com](https://community.assistantdemo.com)
- **Email**: [support@assistantdemo.com](mailto:support@assistantdemo.com)

## 🎉 Acknowledgments

- Microsoft for .NET and ASP.NET Core
- OpenAI for AI model inspiration
- The open-source community for various tools and libraries
