# Build and Publish Script for GarageJolusv Services
# Run this script from the repository root

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Building and Publishing GarageJolusv Services" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Define service paths
$services = @(
    @{
        Name = "AutoAdministratieService"
        ProjectPath = "GarageJolusv.AutoAdministratieService\GarageJolusv.AutoAdministratieService\GarageJolusv.AutoAdministratieService.csproj"
        OutputPath = "GarageJolusv.AutoAdministratieService\GarageJolusv.AutoAdministratieService\bin\publish"
    },
    @{
        Name = "OnderhoudService"
        ProjectPath = "GarageJolusv.OnderhoudService\GarageJolusv.OnderhoudService\GarageJolusv.OnderhoudService.csproj"
        OutputPath = "GarageJolusv.OnderhoudService\GarageJolusv.OnderhoudService\bin\publish"
    },
    @{
        Name = "Portaal"
        ProjectPath = "GarageJolusv.Portaal\GarageJolusv.Portaal\GarageJolusv.Portaal.csproj"
        OutputPath = "GarageJolusv.Portaal\GarageJolusv.Portaal\bin\publish"
    },
    @{
        Name = "RdwIntegratie"
        ProjectPath = "GarageJolusv.RdwIntegratie\GarageJolusv.RdwIntegratie\GarageJolusv.RdwIntegratie.csproj"
        OutputPath = "GarageJolusv.RdwIntegratie\GarageJolusv.RdwIntegratie\bin\publish"
    }
)

# Build and publish each service
foreach ($service in $services) {
    Write-Host "`nProcessing $($service.Name)..." -ForegroundColor Yellow
    
    if (Test-Path $service.ProjectPath) {
        Write-Host "  Building..." -ForegroundColor Gray
        dotnet build $service.ProjectPath --configuration Release
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "  Publishing..." -ForegroundColor Gray
            dotnet publish $service.ProjectPath --configuration Release --output $service.OutputPath --no-build
            
            if ($LASTEXITCODE -eq 0) {
                Write-Host "  ? $($service.Name) published successfully" -ForegroundColor Green
            } else {
                Write-Host "  ? Failed to publish $($service.Name)" -ForegroundColor Red
                exit 1
            }
        } else {
            Write-Host "  ? Failed to build $($service.Name)" -ForegroundColor Red
            exit 1
        }
    } else {
        Write-Host "  ? Project file not found: $($service.ProjectPath)" -ForegroundColor Yellow
    }
}

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "All services built and published successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "`nYou can now run: docker compose up --build" -ForegroundColor Cyan