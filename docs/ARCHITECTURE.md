# DeviceFleet - Architecture Documentation

## System Architecture

### Overview
DeviceFleet follows Clean Architecture principles with clear separation of concerns across layers:

```
┌─────────────────────────────────────────────────────────────────┐
│                        Presentation Layer                        │
│                   (Angular SPA + Web API)                        │
└────────────────────────────┬────────────────────────────────────┘
                             │
┌────────────────────────────┴────────────────────────────────────┐
│                      Application Layer                           │
│          (Use Cases, DTOs, Interfaces, Validators)              │
└────────────────────────────┬────────────────────────────────────┘
                             │
┌────────────────────────────┴────────────────────────────────────┐
│                        Domain Layer                              │
│              (Entities, Value Objects, Domain Logic)             │
└─────────────────────────────────────────────────────────────────┘
                             ▲
┌────────────────────────────┴────────────────────────────────────┐
│                    Infrastructure Layer                          │
│    (EF Core, External Services, SignalR, Message Queue)         │
└─────────────────────────────────────────────────────────────────┘
```

### Core Components

#### 1. API Gateway
- ASP.NET Core Web API
- RESTful endpoints
- JWT authentication
- Rate limiting
- API versioning
- Swagger/OpenAPI documentation

#### 2. Real-time Communication
- SignalR hubs for bidirectional communication
- WebSocket connections for live device data
- Event broadcasting to connected clients

#### 3. Message Queue
- RabbitMQ / Azure Service Bus
- Event-driven architecture
- Async processing of device events
- Reliable message delivery

#### 4. Data Storage
- **SQL Server**: Relational data (organizations, users, devices, alerts)
- **Redis**: Caching, session management, real-time device status
- **Blob Storage**: Firmware files, device logs (future)

#### 5. Background Services
- Device heartbeat monitoring
- Alert rule evaluation
- Data aggregation and cleanup
- Scheduled report generation

### Multi-Tenancy Design

```
Organization (Tenant)
├── Users (role-based access)
├── Devices
├── Telemetry Data
├── Alerts & Rules
└── Subscription Settings
```

**Isolation Strategy**: Database-level tenant isolation using OrganizationId foreign key with query filters.

### Security Architecture

#### Authentication & Authorization
- JWT tokens with refresh tokens
- Role-based access control (RBAC)
- API key authentication for devices
- Multi-factor authentication (MFA) support

#### Data Protection
- Encryption at rest (SQL Server TDE)
- Encryption in transit (TLS 1.3)
- Secrets management (Azure Key Vault)
- GDPR compliance ready

### Scalability Patterns

#### Horizontal Scaling
- Stateless API design
- Load balancer ready
- Distributed caching (Redis)
- Message queue for decoupling

#### Performance Optimization
- Database indexing strategy
- Query optimization with EF Core
- Response caching
- CDN for static assets
- Connection pooling

### Monitoring & Observability

- **Application Insights**: Performance metrics, exceptions
- **Structured Logging**: Serilog with log aggregation
- **Health Checks**: /health endpoint with dependency checks
- **Distributed Tracing**: OpenTelemetry support

### Deployment Architecture (Azure)

```
┌─────────────────────────────────────────────────────────────┐
│                     Azure Front Door                         │
│                  (CDN + Web Application Firewall)           │
└────────────────────┬────────────────────────────────────────┘
                     │
        ┌────────────┴────────────┐
        │                         │
┌───────▼──────┐         ┌───────▼──────┐
│ Angular SPA  │         │   Web API    │
│ (Static Web) │         │ (App Service)│
└──────────────┘         └───────┬──────┘
                                 │
                 ┌───────────────┼───────────────┐
                 │               │               │
        ┌────────▼──────┐ ┌─────▼─────┐ ┌──────▼─────┐
        │  Azure SQL    │ │   Redis   │ │ Service Bus│
        │   Database    │ │   Cache   │ │            │
        └───────────────┘ └───────────┘ └────────────┘
```

### API Design

#### Endpoints Structure
```
/api/v1/
├── auth/
│   ├── POST register
│   ├── POST login
│   └── POST refresh
├── organizations/
│   ├── GET /
│   ├── GET /{id}
│   └── PUT /{id}
├── devices/
│   ├── GET /
│   ├── POST /
│   ├── GET /{id}
│   ├── PUT /{id}
│   ├── DELETE /{id}
│   ├── GET /{id}/telemetry
│   ├── POST /{id}/commands
│   └── GET /{id}/logs
├── alerts/
│   ├── GET /
│   ├── GET /{id}
│   ├── POST /{id}/acknowledge
│   └── GET /rules
└── users/
    ├── GET /
    ├── POST /
    └── PUT /{id}
```

### Database Schema

#### Core Tables
- **Organizations**: Tenant data
- **Users**: User accounts and roles
- **Devices**: Device registrations
- **DeviceTelemetry**: Time-series data
- **DeviceLogs**: Application logs
- **Alerts**: Triggered alerts
- **AlertRules**: Alert configurations
- **AuditLogs**: System audit trail

#### Indexes Strategy
- OrganizationId (all tables)
- DeviceId + Timestamp (telemetry, logs)
- Status + LastHeartbeat (devices)
- IsAcknowledged + CreatedAt (alerts)

### Event-Driven Architecture

#### Domain Events
```
DeviceConnected
DeviceDisconnected
TelemetryReceived
AlertTriggered
AlertAcknowledged
FirmwareUpdateRequested
```

#### Event Handlers
- Update device status
- Evaluate alert rules
- Send notifications
- Log audit events
- Update analytics

### Testing Strategy

- **Unit Tests**: Domain logic, validators
- **Integration Tests**: API endpoints, database operations
- **E2E Tests**: Critical user flows
- **Load Tests**: Performance benchmarks
- **Security Tests**: Penetration testing

### CI/CD Pipeline

```
GitHub/Azure DevOps
│
├── Push to branch
│   ├── Lint code
│   ├── Run unit tests
│   └── Build Docker images
│
├── Pull Request
│   ├── Code review required
│   ├── All tests must pass
│   └── Code coverage > 80%
│
└── Merge to main
    ├── Build & publish artifacts
    ├── Deploy to staging
    ├── Run smoke tests
    └── Deploy to production (approval required)
```

### Future Enhancements

- [ ] Kubernetes orchestration
- [ ] GraphQL API
- [ ] Machine learning for anomaly detection
- [ ] Mobile apps (iOS/Android)
- [ ] Advanced analytics dashboard
- [ ] Multi-region deployment
- [ ] Blockchain for device authenticity
- [ ] Edge computing support
