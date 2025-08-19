```bash
.\scripts\start-docker.ps1
```
### Instruction:
# 1. Navigate to your project root (if not already there)
cd D:\Pishgaman\Pfs.Services.UrlShortener.Api

# 2. Stop any running containers
docker compose down

# 3. Start Docker services with the fixed health check
docker compose up -d --build

# 4. Run the database setup script
.\scripts\setup-database.ps1








