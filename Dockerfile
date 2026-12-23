# Stage 1: Build & Publish (.NET 10 SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy file .csproj trước để tối ưu Docker layer cache
COPY 3HAutoWMS/ThreeHAutoWMS/ThreeHAutoWMS.csproj 3HAutoWMS/ThreeHAutoWMS/
RUN dotnet restore 3HAutoWMS/ThreeHAutoWMS/ThreeHAutoWMS.csproj

# Copy toàn bộ mã nguồn và publish bản Release
COPY 3HAutoWMS/ThreeHAutoWMS/ 3HAutoWMS/ThreeHAutoWMS/
RUN dotnet publish 3HAutoWMS/ThreeHAutoWMS/ThreeHAutoWMS.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime (.NET 10 ASP.NET Core)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Múi giờ Việt Nam (UTC+7) & cấu hình cổng mặc định cho Render
ENV TZ=Asia/Ho_Chi_Minh \
    ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:10000

COPY --from=build /app/publish .

# Đảm bảo thư mục lưu ảnh upload và cấu hình AI tồn tại
RUN mkdir -p /app/App_Data /app/wwwroot/uploads/products

EXPOSE 10000

ENTRYPOINT ["dotnet", "ThreeHAutoWMS.dll"]
