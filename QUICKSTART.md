# DeviceFleet - Quick Start Guide

## ✅ What's Been Implemented

### Core Components Created

#### 1. **Domain Layer** (`src/Core/DeviceFleet.Domain/`)
- ✅ BaseEntity with audit fields
- ✅ Organization entity (multi-tenant support)
- ✅ User entity with roles (Admin, Manager, Operator, Viewer)
- ✅ Device entity with status tracking
- ✅ DeviceTelemetry for real-time data
- ✅ DeviceLog for device logging
- ✅ Alert & AlertRule entities

#### 2. **Application Layer** (`src/Core/DeviceFleet.Application/`)
- ✅ DTOs (RegisterRequest, LoginRequest, AuthResponse, DeviceDto, etc.)
- ✅ Service interfaces (IAuthService, IDeviceService, ITelemetryService, IAlertService, IJwtService)

#### 3. **Infrastructure Layer** (`src/Infrastructure/`)
- ✅ **Persistence**: ApplicationDbContext with EF Core configuration
- ✅ **Services**:
  - AuthService (registration, login with JWT)
  - DeviceService (CRUD operations, heartbeat tracking)
  - JwtService (token generation and validation)

#### 4. **API Layer** (`src/API/DeviceFleet.API/`)
- ✅ **Controllers**:
  - AuthController (register, login, refresh, /me endpoint)
  - DevicesController (full CRUD + heartbeat)
- ✅ **SignalR Hub**: DeviceStatusHub for real-time updates
- ✅ Program.cs with:
  - JWT authentication
  - CORS configuration
  - Swagger/OpenAPI setup
  - SignalR integration
  - Health check endpoint

#### 5. **DevOps & Configuration**
- ✅ docker-compose.yml (SQL Server, Redis, RabbitMQ, API, Web)
- ✅ azure-pipelines.yml (CI/CD for Azure)
- ✅ Dockerfile for API
- ✅ appsettings.json with all configurations
- ✅ .gitignore
- ✅ LICENSE (MIT)
- ✅ Comprehensive README.md
- ✅ Architecture documentation

## 🎯 Implemented Workflows

### 1. Authentication & Authorization
```
POST /api/auth/register - Create new organization & admin user
POST /api/auth/login    - Login with JWT token
POST /api/auth/refresh  - Refresh expired tokens
GET  /api/auth/me       - Get current user info
```

**Features:**
- SHA256 password hashing
- JWT token generation with claims
- Organization-based multi-tenancy
- Role-based access control (RBAC)

### 2. Device Management
```
GET    /api/devices           - List all devices (org-scoped)
POST   /api/devices           - Register new device
GET    /api/devices/{id}      - Get device details
PUT    /api/devices/{id}      - Update device info
DELETE /api/devices/{id}      - Soft delete device
POST   /api/devices/{deviceId}/heartbeat - Send heartbeat
```

**Features:**
- Organization-scoped queries (multi-tenant)
- Device status tracking (Online, Offline, Maintenance, Error)
- Last heartbeat and connection timestamps
- Metadata support for custom fields

### 3. Real-time Communication (SignalR)
```
Hub: /hubs/devicestatus
```

**Events:**
- DeviceHeartbeat - Real-time heartbeat notifications
- Organization-based groups
- Device-specific subscriptions

**Methods:**
- SendHeartbeat(deviceId)
- SubscribeToDevice(deviceId)
- UnsubscribeFromDevice(deviceId)

### 4. Health Monitoring
```
GET /health - API health check
```

## 📦 Package Issue & Resolution

### Current Issue
The project has a NuGet PackageSourceMapping configuration that restricts package sources. This prevents certain packages from being installed from nuget.org.

### Quick Fix Options

**Option 1: Remove PackageSourceMapping (Recommended for Development)**
Delete or rename the `nuget.config` file if it exists in the repository root.

**Option 2: Use In-Memory Database (Fastest)**
Update `Program.cs` to use in-memory database for quick testing:

```csharp
// Replace SQL Server with In-Memory Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("DeviceFleetDb"));
```

Add package:
```bash
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.0.11
```

**Option 3: Configure nuget.config**
Create `nuget.config` in repository root:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" protocolVersion="3" />
  </packageSources>
</configuration>
```

## 🚀 Running the Application

### Prerequisites
- .NET 8 SDK
- SQL Server (or use in-memory database)
- (Optional) Redis, RabbitMQ for full features

### Steps

1. **Navigate to project**
```bash
cd "d:\IoT Monitoring SaaS"
```

2. **Use In-Memory Database (Quick Start)**
Update `src/API/DeviceFleet.API/Program.cs`:
```csharp
// Comment out SQL Server line:
// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add In-Memory Database:
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("DeviceFleetDb"));
```

3. **Add In-Memory Package**
```bash
cd src/API/DeviceFleet.API
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.0.11
```

4. **Build**
```bash
dotnet build
```

5. **Run**
```bash
dotnet run
```

6. **Access Swagger UI**
Navigate to: `http://localhost:5193/swagger`

## 📝 Testing the Workflows

### 1. Register Organization & User
```http
POST http://localhost:5193/api/auth/register
Content-Type: application/json

{
  "email": "admin@example.com",
  "password": "Admin@123",
  "firstName": "John",
  "lastName": "Doe",
  "organizationName": "Acme Corporation"
}
```

**Response:** JWT token + user details

### 2. Login
```http
POST http://localhost:5193/api/auth/login
Content-Type: application/json

{
  "email": "admin@example.com",
  "password": "Admin@123"
}
```

**Response:** JWT token

### 3. Create Device
```http
POST http://localhost:5193/api/devices
Authorization: Bearer {your-jwt-token}
Content-Type: application/json

{
  "name": "Temperature Sensor 001",
  "deviceId": "TEMP-001",
  "deviceType": "Temperature Sensor"
}
```

### 4. List Devices
```http
GET http://localhost:5193/api/devices
Authorization: Bearer {your-jwt-token}
```

### 5. Send Heartbeat
```http
POST http://localhost:5193/api/devices/TEMP-001/heartbeat
Authorization: Bearer {your-jwt-token}
```

### 6. Health Check
```http
GET http://localhost:5193/health
```

## 🎨 SignalR Client Example (JavaScript)

```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5193/hubs/devicestatus", {
        accessTokenFactory: () => "your-jwt-token"
    })
    .build();

// Listen for heartbeats
connection.on("DeviceHeartbeat", (data) => {
    console.log(`Device ${data.deviceId} heartbeat at ${data.timestamp}`);
});

// Connect
await connection.start();
console.log("Connected to DeviceStatus Hub");

// Send heartbeat
await connection.invoke("SendHeartbeat", "TEMP-001");
```

## 🏗️ Architecture Highlights

### Clean Architecture Layers
```
API Layer (Controllers, SignalR Hubs)
    ↓
Application Layer (DTOs, Interfaces)
    ↓
Domain Layer (Entities, Business Logic)
    ↑
Infrastructure Layer (EF Core, External Services)
```

### Multi-Tenancy
- Every request is scoped to an organization via JWT claims
- Database-level isolation using OrganizationId foreign keys
- Query filters automatically applied for soft delete

### Security
- JWT authentication with claims
- RBAC (Admin, Manager, Operator, Viewer)
- CORS configured
- API key support for devices (ready to implement)

## 📊 Database Schema

```
Organizations (tenants)
├── Users (organization members)
├── Devices (IoT devices)
│   ├── DeviceTelemetry (time-series data)
│   ├── DeviceLogs (device logs)
│   └── Alerts (triggered alerts)
└── AlertRules (alert configurations)
```

## 🔄 Next Steps to Complete

### High Priority
- [ ] Fix NuGet package source mapping issue
- [ ] Run EF Core migrations
- [ ] Test all API endpoints
- [ ] Implement telemetry service
- [ ] Implement alert service

### Medium Priority
- [ ] Add Angular frontend
- [ ] Background worker for heartbeat monitoring
- [ ] Alert rule evaluation engine
- [ ] Email/SMS notifications
- [ ] API rate limiting

### Low Priority
- [ ] Redis caching integration
- [ ] RabbitMQ event publishing
- [ ] Unit tests
- [ ] Integration tests
- [ ] API documentation

## 💡 Tips

1. **Use Swagger UI** - Interactive API testing built-in
2. **Check appsettings.json** - All configurations in one place
3. **JWT Secret** - Change the secret in production
4. **Multi-tenancy** - Organization ID is in JWT claims
5. **Soft Delete** - Records are never physically deleted

## 🆘 Troubleshooting

### "Unable to resolve package"
- Check nuget.config or use in-memory database

### "DbContext not found"
- Ensure all project references are correct
- Run `dotnet restore`

### "JWT validation failed"
- Check JWT secret in appsettings.json
- Verify token hasn't expired (60 min default)

### "CORS error"
- Update allowed origins in appsettings.json
- Check CORS middleware order in Program.cs

## 📚 Additional Resources

- [Architecture Documentation](docs/ARCHITECTURE.md)
- [README.md](README.md) - Full project overview
- [Azure Deployment Guide](azure-pipelines.yml)
- [Docker Compose](docker-compose.yml)

---

**Built with** .NET 8, Entity Framework Core, SignalR, JWT, Clean Architecture
