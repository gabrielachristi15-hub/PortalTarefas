$ErrorActionPreference = "Stop"

# Criar pastas necessárias
New-Item -ItemType Directory -Force -Path ".\OpenApi" | Out-Null
New-Item -ItemType Directory -Force -Path ".\Generated" | Out-Null

# Atualizar o documento OpenAPI
Invoke-WebRequest `
    -Uri "http://localhost:5192/openapi/v1.json" `
    -OutFile ".\OpenApi\openapi.json"

# Restaurar a ferramenta NSwag
dotnet tool restore

if ($LASTEXITCODE -ne 0) {
    throw "Falha ao restaurar o NSwag."
}

# Gerar novamente o cliente TypeScript
dotnet tool run nswag openapi2tsclient `
    /input:OpenApi/openapi.json `
    /output:Generated/TarefasApiClient.ts `
    /ClassName:TarefasApiClient `
    /Template:Fetch

if ($LASTEXITCODE -ne 0) {
    throw "Falha na geração do cliente TypeScript."
}

Write-Host "Cliente TypeScript gerado com sucesso!"