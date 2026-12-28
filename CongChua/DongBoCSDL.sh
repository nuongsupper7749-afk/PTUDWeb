#!/usr/bin/env bash
# Script tự động đồng bộ thư mục Models từ cơ sở dữ liệu SQL Server (Database-First)
set -e
cd "$(dirname "$0")/CongChua"
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer \
    --output-dir Models \
    --context CongChuaContext \
    --data-annotations \
    --no-pluralize \
    --force
echo "Đã đồng bộ thành công toàn bộ bảng từ CSDL SQL Server vào thư mục Models!"
