# Enterprise AI Assistant Deployment Guide

## Overview
This guide covers deploying the Enterprise AI Assistant system across different environments and platforms, including local development, staging, and production.

## Prerequisites

### System Requirements
- **CPU**: Minimum 4 cores, recommended 8+ cores
- **Memory**: Minimum 8GB RAM, recommended 16GB+ RAM
- **Storage**: Minimum 50GB available space
- **Network**: Stable internet connection for external API calls

### Software Requirements
- **Docker**: Version 20.10+ with Docker Compose
- **.NET 9.0 SDK**: For local development and building
- **Azure CLI**: For Azure deployments
- **kubectl**: For Kubernetes deployments
- **Helm**: For Kubernetes package management

---

## 1. Local Development Setup

### Using Docker Compose

1. **Clone the repository**
```bash
git clone https://github.com/your-org/assistant-demo.git
cd assistant-demo
```

2. **Start infrastructure services**
```bash
docker-compose up -d
```

This starts:
- SQL Server (port 1433)
- Redis (port 6379)
- Qdrant (port 6333)
- Azurite (port 10000)
- Elasticsearch (port 9200)
- Kibana (port 5601)
- Grafana (port 3000)
- Prometheus (port 9090)
- Jaeger (port 16686)
- RabbitMQ (port 5672)
- MinIO (port 9000)

3. **Build and run services**
```bash
# Build all projects
dotnet build

# Run individual services
dotnet run --project src/AssistantDemo.Gateway
dotnet run --project src/AssistantDemo.Auth
dotnet run --project src/AssistantDemo.AI
# ... other services
```

4. **Verify services**
```bash
# Check Gateway health
curl http://localhost:5000/health

# Check Auth service health
curl http://localhost:5001/health

# Check AI service health
curl http://localhost:5002/health
```

### Environment Configuration

Create `appsettings.Development.json` for each service:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=AssistantDemo;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true",
    "Redis": "localhost:6379",
    "Qdrant": "http://localhost:6333"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## 2. Docker Deployment

### Building Docker Images

1. **Create Dockerfile for each service**

Example for AI service:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/AssistantDemo.AI/AssistantDemo.AI.csproj", "src/AssistantDemo.AI/"]
COPY ["src/AssistantDemo.Core/AssistantDemo.Core.csproj", "src/AssistantDemo.Core/"]
COPY ["src/AssistantDemo.Application/AssistantDemo.Application.csproj", "src/AssistantDemo.Application/"]
RUN dotnet restore "src/AssistantDemo.AI/AssistantDemo.AI.csproj"
COPY . .
WORKDIR "/src/src/AssistantDemo.AI"
RUN dotnet build "AssistantDemo.AI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AssistantDemo.AI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AssistantDemo.AI.dll"]
```

2. **Build images**
```bash
docker build -t assistantdemo-ai:latest -f src/AssistantDemo.AI/Dockerfile .
docker build -t assistantdemo-auth:latest -f src/AssistantDemo.Auth/Dockerfile .
docker build -t assistantdemo-gateway:latest -f src/AssistantDemo.Gateway/Dockerfile .
# ... build other services
```

3. **Create production docker-compose**
```yaml
version: '3.8'

services:
  gateway:
    image: assistantdemo-gateway:latest
    ports:
      - "80:80"
      - "443:443"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=${DB_CONNECTION_STRING}
    depends_on:
      - sqlserver
      - redis

  auth:
    image: assistantdemo-auth:latest
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=${DB_CONNECTION_STRING}
    depends_on:
      - sqlserver

  ai:
    image: assistantdemo-ai:latest
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=${DB_CONNECTION_STRING}
    depends_on:
      - sqlserver
      - redis

  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=${SA_PASSWORD}
    volumes:
      - sqlserver_data:/var/opt/mssql

  redis:
    image: redis:7-alpine
    volumes:
      - redis_data:/data

volumes:
  sqlserver_data:
  redis_data:
```

4. **Deploy with Docker Compose**
```bash
export DB_CONNECTION_STRING="Server=sqlserver,1433;Database=AssistantDemo;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true"
export SA_PASSWORD="YourStrong@Passw0rd"

docker-compose -f docker-compose.prod.yml up -d
```

---

## 3. Kubernetes Deployment

### Prerequisites
- Kubernetes cluster (AKS, EKS, GKE, or local)
- Helm 3.0+
- kubectl configured

### Using Helm Charts

1. **Create Helm chart structure**
```
charts/
├── assistant-demo/
│   ├── Chart.yaml
│   ├── values.yaml
│   ├── templates/
│   │   ├── deployment.yaml
│   │   ├── service.yaml
│   │   ├── ingress.yaml
│   │   ├── configmap.yaml
│   │   └── secret.yaml
│   └── charts/
```

2. **Chart.yaml**
```yaml
apiVersion: v2
name: assistant-demo
description: Enterprise AI Assistant
version: 1.0.0
appVersion: "1.0.0"
dependencies:
  - name: postgresql
    version: 12.x.x
    repository: https://charts.bitnami.com/bitnami
  - name: redis
    version: 17.x.x
    repository: https://charts.bitnami.com/bitnami
```

3. **values.yaml**
```yaml
global:
  environment: production
  imageRegistry: your-registry.azurecr.io
  imageTag: latest

gateway:
  replicaCount: 2
  resources:
    limits:
      cpu: 500m
      memory: 512Mi
    requests:
      cpu: 250m
      memory: 256Mi

auth:
  replicaCount: 2
  resources:
    limits:
      cpu: 500m
      memory: 512Mi
    requests:
      cpu: 250m
      memory: 256Mi

ai:
  replicaCount: 3
  resources:
    limits:
      cpu: 1000m
      memory: 1Gi
    requests:
      cpu: 500m
      memory: 512Mi

postgresql:
  enabled: true
  postgresqlPassword: "your-password"
  postgresqlDatabase: "assistantdemo"

redis:
  enabled: true
  password: "your-password"

ingress:
  enabled: true
  className: nginx
  annotations:
    cert-manager.io/cluster-issuer: letsencrypt-prod
  hosts:
    - host: api.assistantdemo.com
      paths:
        - path: /
          pathType: Prefix
  tls:
    - secretName: assistant-demo-tls
      hosts:
        - api.assistantdemo.com
```

4. **Deploy to Kubernetes**
```bash
# Add Helm repositories
helm repo add bitnami https://charts.bitnami.com/bitnami
helm repo update

# Install dependencies
helm dependency build charts/assistant-demo

# Install the chart
helm install assistant-demo charts/assistant-demo \
  --namespace assistant-demo \
  --create-namespace \
  --values charts/assistant-demo/values.yaml

# Verify deployment
kubectl get pods -n assistant-demo
kubectl get services -n assistant-demo
kubectl get ingress -n assistant-demo
```

---

## 4. Azure Deployment

### Azure Container Registry (ACR)

1. **Create ACR**
```bash
az group create --name AssistantDemo-RG --location eastus
az acr create --resource-group AssistantDemo-RG --name assistantdemoacr --sku Basic
az acr login --name assistantdemoacr
```

2. **Build and push images**
```bash
# Tag images
docker tag assistantdemo-gateway:latest assistantdemoacr.azurecr.io/assistantdemo-gateway:latest
docker tag assistantdemo-auth:latest assistantdemoacr.azurecr.io/assistantdemo-auth:latest
docker tag assistantdemo-ai:latest assistantdemoacr.azurecr.io/assistantdemo-ai:latest

# Push images
docker push assistantdemoacr.azurecr.io/assistantdemo-gateway:latest
docker push assistantdemoacr.azurecr.io/assistantdemo-auth:latest
docker push assistantdemoacr.azurecr.io/assistantdemo-ai:latest
```

### Azure Kubernetes Service (AKS)

1. **Create AKS cluster**
```bash
az aks create \
  --resource-group AssistantDemo-RG \
  --name AssistantDemo-AKS \
  --node-count 3 \
  --enable-addons monitoring \
  --generate-ssh-keys \
  --attach-acr assistantdemoacr

# Get credentials
az aks get-credentials --resource-group AssistantDemo-RG --name AssistantDemo-AKS
```

2. **Deploy with Helm**
```bash
# Update values.yaml with ACR details
helm install assistant-demo charts/assistant-demo \
  --namespace assistant-demo \
  --create-namespace \
  --values charts/assistant-demo/values.azure.yaml
```

### Azure App Service

1. **Create App Service Plan**
```bash
az appservice plan create \
  --name AssistantDemo-Plan \
  --resource-group AssistantDemo-RG \
  --sku P1V2 \
  --is-linux
```

2. **Deploy services**
```bash
# Deploy Gateway
az webapp create \
  --resource-group AssistantDemo-RG \
  --plan AssistantDemo-Plan \
  --name assistant-demo-gateway \
  --deployment-container-image-name assistantdemoacr.azurecr.io/assistantdemo-gateway:latest

# Deploy Auth service
az webapp create \
  --resource-group AssistantDemo-RG \
  --plan AssistantDemo-Plan \
  --name assistant-demo-auth \
  --deployment-container-image-name assistantdemoacr.azurecr.io/assistantdemo-auth:latest

# Deploy AI service
az webapp create \
  --resource-group AssistantDemo-RG \
  --plan AssistantDemo-Plan \
  --name assistant-demo-ai \
  --deployment-container-image-name assistantdemoacr.azurecr.io/assistantdemo-ai:latest
```

---

## 5. Monitoring and Observability

### Prometheus Configuration

1. **Create prometheus.yml**
```yaml
global:
  scrape_interval: 15s
  evaluation_interval: 15s

rule_files:
  - "rules/*.yml"

scrape_configs:
  - job_name: 'prometheus'
    static_configs:
      - targets: ['localhost:9090']

  - job_name: 'assistant-demo-gateway'
    metrics_path: '/metrics'
    static_configs:
      - targets: ['gateway:80']

  - job_name: 'assistant-demo-auth'
    metrics_path: '/metrics'
    static_configs:
      - targets: ['auth:80']

  - job_name: 'assistant-demo-ai'
    metrics_path: '/metrics'
    static_configs:
      - targets: ['ai:80']
```

2. **Deploy Prometheus**
```bash
kubectl create namespace monitoring
helm install prometheus prometheus-community/kube-prometheus-stack \
  --namespace monitoring \
  --values monitoring/prometheus-values.yaml
```

### Grafana Dashboards

1. **Create dashboard configuration**
```json
{
  "dashboard": {
    "title": "Assistant Demo - System Overview",
    "panels": [
      {
        "title": "Request Rate",
        "type": "graph",
        "targets": [
          {
            "expr": "rate(http_requests_total[5m])",
            "legendFormat": "{{service}}"
          }
        ]
      },
      {
        "title": "Response Time",
        "type": "graph",
        "targets": [
          {
            "expr": "histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[5m]))",
            "legendFormat": "95th percentile"
          }
        ]
      }
    ]
  }
}
```

### Application Insights

1. **Add Application Insights to services**
```csharp
// Program.cs
builder.Services.AddApplicationInsightsTelemetry();

// Add custom metrics
var telemetryClient = serviceProvider.GetRequiredService<TelemetryClient>();
telemetryClient.TrackMetric("IntentClassificationTime", responseTime);
telemetryClient.TrackEvent("PlanGenerated", new Dictionary<string, string>
{
    ["intentType"] = intent.Type,
    ["planComplexity"] = plan.Steps.Count.ToString()
});
```

---

## 6. Security Configuration

### SSL/TLS Configuration

1. **Generate certificates**
```bash
# Self-signed for development
openssl req -x509 -newkey rsa:4096 -keyout key.pem -out cert.pem -days 365 -nodes

# Let's Encrypt for production
certbot certonly --standalone -d api.assistantdemo.com
```

2. **Configure HTTPS in services**
```json
{
  "Kestrel": {
    "Endpoints": {
      "Https": {
        "Url": "https://+:443",
        "Certificate": {
          "Path": "/etc/ssl/certs/cert.pem",
          "KeyPath": "/etc/ssl/private/key.pem"
        }
      }
    }
  }
}
```

### Network Security

1. **Configure firewall rules**
```bash
# Allow only necessary ports
ufw allow 80/tcp
ufw allow 443/tcp
ufw allow 22/tcp
ufw enable
```

2. **Network policies (Kubernetes)**
```yaml
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata:
  name: assistant-demo-network-policy
spec:
  podSelector:
    matchLabels:
      app: assistant-demo
  policyTypes:
  - Ingress
  - Egress
  ingress:
  - from:
    - namespaceSelector:
        matchLabels:
          name: ingress-nginx
    ports:
    - protocol: TCP
      port: 80
  egress:
  - to:
    - namespaceSelector:
        matchLabels:
          name: monitoring
    ports:
    - protocol: TCP
      port: 9090
```

---

## 7. Backup and Recovery

### Database Backup

1. **SQL Server backup script**
```sql
-- Full backup
BACKUP DATABASE [AssistantDemo] 
TO DISK = 'C:\Backups\AssistantDemo_Full.bak'
WITH FORMAT, INIT, COMPRESSION;

-- Transaction log backup
BACKUP LOG [AssistantDemo] 
TO DISK = 'C:\Backups\AssistantDemo_Log.trn';
```

2. **Automated backup with cron**
```bash
# /etc/cron.d/assistant-demo-backup
0 2 * * * /opt/scripts/backup-database.sh
```

### Configuration Backup

1. **Backup configuration files**
```bash
#!/bin/bash
# backup-config.sh
BACKUP_DIR="/opt/backups/config"
DATE=$(date +%Y%m%d_%H%M%S)

mkdir -p "$BACKUP_DIR/$DATE"
cp -r /etc/assistant-demo/* "$BACKUP_DIR/$DATE/"
tar -czf "$BACKUP_DIR/config_$DATE.tar.gz" -C "$BACKUP_DIR" "$DATE"
rm -rf "$BACKUP_DIR/$DATE"
```

---

## 8. Performance Tuning

### Database Optimization

1. **SQL Server configuration**
```sql
-- Enable query store
ALTER DATABASE [AssistantDemo] SET QUERY_STORE = ON;

-- Configure memory
EXEC sp_configure 'max server memory (MB)', 8192;
RECONFIGURE;
```

2. **Redis optimization**
```conf
# redis.conf
maxmemory 2gb
maxmemory-policy allkeys-lru
save 900 1
save 300 10
save 60 10000
```

### Application Optimization

1. **Configure connection pooling**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=...;Max Pool Size=100;Min Pool Size=10"
  }
}
```

2. **Enable response compression**
```csharp
// Program.cs
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
```

---

## 9. Troubleshooting

### Common Issues

1. **Service won't start**
```bash
# Check logs
docker logs <container-name>
kubectl logs <pod-name> -n <namespace>

# Check health endpoints
curl http://localhost/health
curl http://localhost/health/ready
```

2. **Database connection issues**
```bash
# Test connection
sqlcmd -S localhost,1433 -U sa -P "YourStrong@Passw0rd" -Q "SELECT @@VERSION"

# Check firewall
ufw status
```

3. **Performance issues**
```bash
# Check resource usage
docker stats
kubectl top pods -n <namespace>

# Check metrics
curl http://localhost:9090/metrics
```

### Log Analysis

1. **Centralized logging with ELK Stack**
```yaml
# docker-compose.logging.yml
version: '3.8'
services:
  elasticsearch:
    image: docker.elastic.co/elasticsearch/elasticsearch:8.x
    environment:
      - discovery.type=single-node
    ports:
      - "9200:9200"

  logstash:
    image: docker.elastic.co/logstash/logstash:8.x
    volumes:
      - ./logstash/pipeline:/usr/share/logstash/pipeline
    ports:
      - "5044:5044"

  kibana:
    image: docker.elastic.co/kibana/kibana:8.x
    ports:
      - "5601:5601"
```

---

## 10. Scaling Strategies

### Horizontal Pod Autoscaling (Kubernetes)

```yaml
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata:
  name: assistant-demo-ai-hpa
spec:
  scaleTargetRef:
    apiVersion: apps/v1
    kind: Deployment
    name: assistant-demo-ai
  minReplicas: 2
  maxReplicas: 10
  metrics:
  - type: Resource
    resource:
      name: cpu
      target:
        type: Utilization
        averageUtilization: 70
  - type: Resource
    resource:
      name: memory
      target:
        type: Utilization
        averageUtilization: 80
```

### Load Balancing

1. **Configure NGINX ingress**
```yaml
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: assistant-demo-ingress
  annotations:
    nginx.ingress.kubernetes.io/load-balance: "round_robin"
    nginx.ingress.kubernetes.io/upstream-hash-by: "$remote_addr"
spec:
  rules:
  - host: api.assistantdemo.com
    http:
      paths:
      - path: /
        pathType: Prefix
        backend:
          service:
            name: assistant-demo-gateway
            port:
              number: 80
```

---

## Support and Resources

- **Documentation**: [https://docs.assistantdemo.com](https://docs.assistantdemo.com)
- **GitHub Issues**: [https://github.com/your-org/assistant-demo/issues](https://github.com/your-org/assistant-demo/issues)
- **Community Forum**: [https://community.assistantdemo.com](https://community.assistantdemo.com)
- **Support Email**: [support@assistantdemo.com](mailto:support@assistantdemo.com)
