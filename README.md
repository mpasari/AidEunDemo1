# Enterprise AI Assistant Application

A modular, headless AI assistant service built in C# using .NET 9.0 and Semantic Kernel that helps enterprise users interact with tools like APIs, MCPs, and other agents.

## 🚀 Quick Start

### Prerequisites
- .NET 9.0 SDK
- Docker Desktop
- Visual Studio 2022 or VS Code
- SQL Server Management Studio (optional)

### Getting Started

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd AssistantDemo1
   ```

2. **Start the infrastructure services**
   ```bash
   docker-compose up -d
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run --project src/AssistantDemo.Gateway
   ```

## 🏗️ Architecture

### Project Structure
```
AssistantDemo/
├── src/                           # Source code
│   ├── AssistantDemo.Core/        # Domain models and entities
│   ├── AssistantDemo.Application/ # Application services and DTOs
│   ├── AssistantDemo.Infrastructure/ # Data access and external services
│   ├── AssistantDemo.AI/          # AI services (Intent, Planning, Execution)
│   ├── AssistantDemo.Tools/       # Tool management and MCP integration
│   ├── AssistantDemo.Knowledge/   # Knowledge management services
│   ├── AssistantDemo.Caching/     # Caching services
│   ├── AssistantDemo.Workflow/    # Workflow engine and execution
│   ├── AssistantDemo.Prompts/     # Prompt management and versioning
│   ├── AssistantDemo.Auth/        # Authentication and authorization
│   ├── AssistantDemo.Tenants/     # Multi-tenant management
│   ├── AssistantDemo.Conversations/ # Conversation management
│   ├── AssistantDemo.Gateway/     # API Gateway
│   ├── AssistantDemo.Frontend/    # React frontend application
│   ├── AssistantDemo.Playground/  # Testing and development playground
│   └── AssistantDemo.Analytics/   # Analytics and monitoring
├── tests/                         # Test projects
├── docs/                          # Documentation
├── scripts/                       # Build and deployment scripts
├── mock-data/                     # Mock data for testing
├── monitoring/                    # Monitoring configuration
└── docker-compose.yml            # Development environment
```

### Technology Stack
- **Backend**: C# 12, .NET 9.0, ASP.NET Core
- **AI Framework**: Microsoft Semantic Kernel
- **Database**: SQL Server (Azure), Redis, Qdrant (Vector)
- **Authentication**: JWT, Azure AD, OAuth 2.0
- **API**: RESTful with OpenAPI/Swagger
- **Frontend**: React 18, TypeScript, Tailwind CSS
- **Monitoring**: Prometheus, Grafana, Jaeger

## 🐳 Development Environment

### Infrastructure Services
The `docker-compose.yml` file provides the following services:

- **SQL Server**: Database for relational data
- **Redis**: Caching and session storage
- **Qdrant**: Vector database for embeddings
- **Elasticsearch**: Advanced search capabilities
- **Grafana**: Monitoring dashboards
- **Prometheus**: Metrics collection
- **Jaeger**: Distributed tracing
- **RabbitMQ**: Message queuing
- **MinIO**: S3-compatible storage
- **Azurite**: Azure Storage emulator

### Ports
- **5000**: API Gateway
- **5001**: Authentication Service
- **5002**: Tenant Management
- **5003**: Tool Management
- **5004**: AI Services
- **5005**: Workflow Engine
- **5006**: Knowledge Management
- **5007**: Caching Service
- **5008**: Prompt Management
- **5009**: Conversation Management
- **5010**: Playground Service
- **5011**: Analytics Service

## 🔧 Development Workflow

### Milestone 1: Foundation ✅
- [x] Project structure setup
- [x] Core domain entities
- [x] Docker infrastructure
- [x] Health checks foundation

### Milestone 2: Authentication & Authorization ✅
- [x] JWT authentication service
- [x] Role-based access control (RBAC)
- [x] Multi-tenant user management
- [x] User authentication and validation
- [x] Token refresh and revocation
- [x] Comprehensive unit tests
- [x] Mock user data for testing

### Milestone 3: Core Services ✅
- [x] Intent classification service
- [x] Plan generation and optimization
- [x] Execution engine (mock implementation)
- [x] AI router for LLM selection
- [x] AI orchestrator service
- [x] RESTful API endpoints
- [x] Comprehensive unit tests
- [x] Mock execution service

### Milestone 4: Advanced Features
- [ ] Visual workflow editor
- [ ] Prompt management
- [ ] Knowledge stores
- [ ] MCP integration

### Milestone 5: Frontend & Integration
- [ ] React application
- [ ] Chat interface
- [ ] Tool testing
- [ ] Playground

## 🧪 Testing

### Running Tests
```bash
# Unit tests
dotnet test tests/AssistantDemo.UnitTests

# Integration tests
dotnet test tests/AssistantDemo.IntegrationTests

# Performance tests
dotnet test tests/AssistantDemo.PerformanceTests
```

### Health Checks
Each service exposes health check endpoints:
- `/health` - Basic health status
- `/health/ready` - Readiness probe
- `/health/live` - Liveness probe
- `/metrics` - Prometheus metrics

## 📊 Monitoring

### Dashboards
- **Grafana**: http://localhost:3000 (admin/admin)
- **Prometheus**: http://localhost:9090
- **Jaeger**: http://localhost:16686
- **Kibana**: http://localhost:5601
- **MinIO Console**: http://localhost:9001 (minioadmin/minioadmin)
- **RabbitMQ Management**: http://localhost:15672 (admin/admin)

### Key Metrics
- Response times
- Token usage and costs
- Tool execution success rates
- Cache hit rates
- Database performance

## 🔐 Security

### Authentication Methods
- JWT tokens
- Azure AD integration
- OAuth 2.0 providers
- API key authentication

### Authorization
- Role-based access control (RBAC)
- Tenant isolation
- Function-level permissions
- Audit logging

## 🚀 Deployment

### Production
- Azure App Service
- Azure Kubernetes Service
- Azure Container Instances
- On-premises deployment

### Configuration
- Environment variables
- Azure Key Vault integration
- Configuration management
- Feature flags

## 📚 Documentation

### API Documentation
- Swagger/OpenAPI at `/swagger`
- Interactive playground
- Code examples
- Integration guides

### Development Guides
- Architecture decisions
- Contributing guidelines
- Testing strategies
- Performance optimization

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

- **Issues**: GitHub Issues
- **Discussions**: GitHub Discussions
- **Documentation**: `/docs` folder
- **Examples**: `/mock-data` folder

## 🔮 Roadmap

### Phase 1: Core Infrastructure ✅
- [x] Project foundation
- [x] Domain models
- [x] Infrastructure setup

### Phase 2: AI Services
- [ ] Intent processing
- [ ] Plan generation
- [ ] Execution engine

### Phase 3: Tool Integration
- [ ] MCP support
- [ ] API tools
- [ ] Custom agents

### Phase 4: Advanced Features
- [ ] Visual workflows
- [ ] Knowledge management
- [ ] Analytics dashboard

### Phase 5: Enterprise Features
- [ ] Multi-tenancy
- [ ] SSO integration
- [ ] Compliance tools
