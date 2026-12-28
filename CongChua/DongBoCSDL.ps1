# Script tự động đồng bộ thư mục Models từ cơ sở dữ liệu SQL Server (Database-First)
# Cách chạy trong PowerShell (hoặc Package Manager Console của Visual Studio):
#   .\DongBoCSDL.ps1
# Hoặc chạy trực tiếp trong Package Manager Console:
#   Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context CongChuaContext -DataAnnotations -NoPluralize -Force

$ErrorActionPreference = "Stop"
Push-Location "$PSScriptRoot\CongChua"
try {
    dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer `
        --output-dir Models `
        --context CongChuaContext `
        --data-annotations `
        --no-pluralize `
        --force
    Write-Host "Đã đồng bộ thành công toàn bộ bảng từ CSDL SQL Server vào thư mục Models!" -ForegroundColor Green
} finally {
    Pop-Location
}
