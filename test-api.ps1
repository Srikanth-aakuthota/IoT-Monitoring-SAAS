# DeviceFleet API Test Script
# This script tests the complete workflow: Register -> Login -> Create Device -> Get Devices

$baseUrl = "http://localhost:5193"

Write-Host "================================" -ForegroundColor Cyan
Write-Host "DeviceFleet API Test" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Register a new user
Write-Host "Step 1: Registering user..." -ForegroundColor Yellow
$registerBody = @{
    email = "test@example.com"
    password = "Test@123456"
    firstName = "Test"
    lastName = "User"
    organizationName = "Test Organization"
} | ConvertTo-Json

try {
    $registerResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/register" -Method POST -Body $registerBody -ContentType 'application/json'
    Write-Host "✓ User registered successfully" -ForegroundColor Green
    Write-Host "  User ID: $($registerResponse.user.id)" -ForegroundColor Gray
    Write-Host "  Organization: $($registerResponse.user.organizationName)" -ForegroundColor Gray
    $token = $registerResponse.token
} catch {
    # If user already exists, try logging in
    Write-Host "⚠ User already exists, attempting login..." -ForegroundColor Yellow
    
    $loginBody = @{
        email = "test@example.com"
        password = "Test@123456"
    } | ConvertTo-Json
    
    $loginResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method POST -Body $loginBody -ContentType 'application/json'
    Write-Host "✓ Login successful" -ForegroundColor Green
    $token = $loginResponse.token
}

Write-Host ""

# Step 2: Get current user info
Write-Host "Step 2: Getting current user info..." -ForegroundColor Yellow
$headers = @{
    'Authorization' = "Bearer $token"
}

$userInfo = Invoke-RestMethod -Uri "$baseUrl/api/auth/me" -Method GET -Headers $headers
Write-Host "✓ Current user:" -ForegroundColor Green
Write-Host "  Email: $($userInfo.email)" -ForegroundColor Gray
Write-Host "  Role: $($userInfo.role)" -ForegroundColor Gray
Write-Host "  Organization ID: $($userInfo.organizationId)" -ForegroundColor Gray
Write-Host ""

# Step 3: Create test devices
Write-Host "Step 3: Creating test devices..." -ForegroundColor Yellow

$devices = @(
    @{
        name = "Temperature Sensor 01"
        deviceId = "TEMP-001"
        deviceType = "Temperature Sensor"
        firmwareVersion = "1.0.0"
    },
    @{
        name = "Humidity Sensor 01"
        deviceId = "HUM-001"
        deviceType = "Humidity Sensor"
        firmwareVersion = "1.0.0"
    },
    @{
        name = "Motion Detector 01"
        deviceId = "MOT-001"
        deviceType = "Motion Sensor"
        firmwareVersion = "2.1.0"
    }
)

$createdDevices = @()
foreach ($device in $devices) {
    try {
        $deviceBody = $device | ConvertTo-Json
        $response = Invoke-RestMethod -Uri "$baseUrl/api/devices" -Method POST -Body $deviceBody -ContentType 'application/json' -Headers $headers
        $createdDevices += $response
        Write-Host "✓ Created: $($response.name) (ID: $($response.deviceId))" -ForegroundColor Green
    } catch {
        Write-Host "✗ Failed to create: $($device.name)" -ForegroundColor Red
        Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host ""

# Step 4: Get all devices
Write-Host "Step 4: Retrieving all devices..." -ForegroundColor Yellow
$allDevices = Invoke-RestMethod -Uri "$baseUrl/api/devices" -Method GET -Headers $headers

Write-Host "✓ Found $($allDevices.Count) device(s):" -ForegroundColor Green
foreach ($device in $allDevices) {
    Write-Host "  - $($device.name)" -ForegroundColor Gray
    Write-Host "    Device ID: $($device.deviceId)" -ForegroundColor DarkGray
    Write-Host "    Type: $($device.deviceType)" -ForegroundColor DarkGray
    Write-Host "    Status: $($device.status)" -ForegroundColor DarkGray
    Write-Host "    Firmware: $($device.firmwareVersion)" -ForegroundColor DarkGray
    Write-Host ""
}

# Step 5: Send heartbeat for first device
if ($allDevices.Count -gt 0) {
    Write-Host "Step 5: Sending heartbeat for first device..." -ForegroundColor Yellow
    $firstDeviceId = $allDevices[0].deviceId
    try {
        $heartbeatResponse = Invoke-RestMethod -Uri "$baseUrl/api/devices/$firstDeviceId/heartbeat" -Method POST -Headers $headers
        Write-Host "✓ Heartbeat sent: $($heartbeatResponse.message)" -ForegroundColor Green
        Write-Host "  Timestamp: $($heartbeatResponse.timestamp)" -ForegroundColor Gray
    } catch {
        Write-Host "✗ Failed to send heartbeat" -ForegroundColor Red
    }
    Write-Host ""
}

Write-Host "================================" -ForegroundColor Cyan
Write-Host "Test Complete!" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Your token (save this for manual testing):" -ForegroundColor Yellow
Write-Host $token -ForegroundColor White
Write-Host ""
Write-Host "To use in Swagger UI:" -ForegroundColor Yellow
Write-Host "1. Go to http://localhost:5193/swagger" -ForegroundColor White
Write-Host "2. Click 'Authorize' button" -ForegroundColor White
Write-Host "3. Enter: Bearer $token" -ForegroundColor White
