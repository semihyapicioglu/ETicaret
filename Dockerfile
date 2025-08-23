# AŞAMA 1: Build ortamı
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Proje dosyasını kopyala ve restore et
COPY ETicaret.csproj ./
RUN dotnet restore ETicaret.csproj

# Diğer tüm dosyaları kopyala ve publish et
COPY . ./
RUN dotnet publish ETicaret.csproj -c Release -o /app/publish

# AŞAMA 2: Runtime ortamı
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Yayınlanan uygulamayı kopyala
COPY --from=build /app/publish .

# Uygulamayı başlat
ENTRYPOINT ["dotnet", "ETicaret.dll"]
