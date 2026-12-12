# Frota — Sistema de Gestão de Frotas

[![CI](https://github.com/wesleiMoreira/primefrota/actions/workflows/ci.yml/badge.svg)](https://github.com/wesleiMoreira/primefrota/actions/workflows/ci.yml)

Sistema multi-tenant de gestão de frotas desenvolvido em **.NET 10** com **Clean Architecture**, API REST, Blazor Server e .NET MAUI Blazor Hybrid.

## Stack Tecnológica

| Componente | Tecnologia |
|---|---|
| **Backend** | ASP.NET Core 10.0 Web API |
| **Frontends** | Blazor Server (`Web.Browser`) · .NET MAUI Blazor Hybrid (`Web`) |
| **UI** | MudBlazor 8.5 |
| **ORM / DB** | Entity Framework Core 10 + PostgreSQL 16 (Npgsql) |
| **Queries** | Dapper (relatórios e consultas otimizadas) |
| **Autenticação** | ASP.NET Identity + JWT Bearer |
| **Real-time** | SignalR (`/hubs/alertas`, `/hubs/rastreamento`) |
| **Logs** | Serilog (console + arquivo rotativo) |
| **Exportação** | ClosedXML (Excel) · QuestPDF (PDF) |
| **Email / SMS** | MailKit (SMTP) · Mobizon HTTP API |
| **APIs externas** | FIPE (tabela de preços) · Open-Meteo (clima) · Nominatim/OSM (geocoding) |
| **Infra** | Docker · Nginx (reverse proxy + TLS)  |

## Arquitetura e Projetos

```
Frota.sln
├── Domain/           # Entidades, enums, value objects, exceções de domínio
├── Application/      # DTOs, interfaces de serviço e serviços de aplicação
├── Infrastructure/   # EF Core, Dapper, Identity, integrações HTTP, DI
├── API/              # Controllers, middlewares, hubs SignalR, background services
├── Web.Shared/       # Componentes Blazor, serviços HTTP e auth (compartilhado)
├── Web.Browser/      # Blazor Server (deploy web via Docker)
├── Web/              # .NET MAUI Blazor Hybrid (desktop Windows / mobile)
├── nginx/            # nginx.conf (reverse proxy + TLS)
└── docker-compose.yml
```

**Dependências entre camadas:**

```
Domain ← Application ← Infrastructure ← API
                  ↑                        ↑
             Web.Shared              (HTTP / JWT)
            ↗         ↖
   Web.Browser         Web
```

## Funcionalidades

### Cadastro e Operação
- **Veículos** — cadastro, status (ativo / em manutenção / inativo), quilometragem, documentos (IPVA, licenciamento, seguro) e rastreamento GPS.
- **Motoristas** — cadastro, CNH (validação de categoria e vencimento), pontuação acumulada.
- **Viagens** — criação, finalização com km, cancelamento, coordenadas de origem/destino, distância GPS.
- **Manutenções** — registro, agendamentos periódicos com execução.
- **Abastecimentos** — registro com cálculo de consumo médio.
- **Multas** — registro vinculado a motorista e veículo.
- **Pneus** — cadastro, instalação em veículos, rodízio.
- **Checklists** — criação e respostas para inspeções veiculares.

### Relatórios e Exportação
- Resumo da frota, custo por veículo, consumo médio, documentos vencendo, multas por motorista.
- Exportação para **Excel** (ClosedXML) e **PDF** (QuestPDF).
- Importação de dados via planilha.

### Inteligência e Integrações
- **Tabela FIPE** — consulta de marcas, modelos, anos e valores.
- **Previsão do tempo** — Open-Meteo (5 dias).
- **Geocoding** — Nominatim/OpenStreetMap (direto e reverso).
- **Score de viagem** — pontuação por comportamento do motorista.

### Alertas e Tempo Real
- Background service que verifica periodicamente: documentos vencendo, CNH próxima do vencimento, agendamentos de manutenção e pneus.
- Notificação em tempo real via **SignalR** (`/hubs/alertas`).
- Rastreamento GPS ao vivo via **SignalR** (`/hubs/rastreamento`).
- Envio de alertas por **e-mail** e **SMS**.

### Multi-tenant e Segurança
- Isolamento de dados por empresa (`EmpresaId`) com filtro global no EF Core.
- Auditoria automática de alterações (AuditLog) para entidades críticas.
- Planos com limites: **Trial** (3 veículos / 2 usuários), **Essencial** (20 / 10), **Profissional** (ilimitado).
- Autorização por plano via policy provider dinâmico.
- JWT (access token + refresh token) com lockout e rate limiting.
- Roles: `Admin`, `Administrativo`, `Motorista`.

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL 16+](https://www.postgresql.org/download/)
- (Opcional) [Docker](https://docs.docker.com/get-docker/) para deploy via containers
- (Opcional) .NET MAUI workload para o projeto `Web`

## Configuração

| Arquivo | Variáveis principais |
|---|---|
| `API/appsettings.Development.json` | `ConnectionStrings:DefaultConnection`, `Jwt:Key` (mín. 32 chars) |
| `API/appsettings.json` | `Jwt:Issuer`, `Jwt:Audience`, `Alertas`, `SeedAdmin` |
| `API/appsettings.Production.json` | `Cors:AllowedOrigins` |
| `Web.Browser/appsettings.json` | `Api:BaseUrl` |
| `Web/MauiProgram.cs` | `baseUrl` (produção) |

## Como Executar (desenvolvimento)

### 1. Configurar JWT Key (user-secrets)

```bash
cd API
dotnet user-secrets set "Jwt:Key" "SuaChaveSecretaComPeloMenos32Caracteres!"
```

### 2. Iniciar a API

```bash
dotnet run --project API
```

Swagger disponível em `http://localhost:5018/swagger`.

### 3. Blazor Server (opcional)

```bash
dotnet run --project Web.Browser
```

### 4. MAUI — desktop/mobile (opcional)

```bash
dotnet workload install maui
dotnet run --project Web
```

## Deploy (Docker + Nginx)

A infraestrutura de produção utiliza **Docker Compose** com quatro serviços:

| Serviço | Porta interna | Descrição |
|---|---|---|
| `api` | 8080 | ASP.NET Core Web API |
| `web` | 8081 | Blazor Server |
| `postgres` | 5432 | PostgreSQL 16 Alpine |
| `nginx` | 80 / 443 | Reverse proxy com TLS (Let's Encrypt) |

```bash
# No servidor, crie .env com as variáveis necessárias e execute:
docker compose up -d
```

Domínios configurados no Nginx:
- `api.primefrota.com.br` → API
- `app.primefrota.com.br` → Blazor Server

## CI (GitHub Actions)

CI ativo: build da API e do Web.Browser e testes de domínio a cada push/PR na main. Deploy/CD ainda não está ativo; a tabela abaixo descreve o desenho pretendido para publicação de imagens.

| Workflow | Trigger | Descrição |
|---|---|---|
| **Build & Test** | Push em `main`/`develop`, PR em `main` | Restore, build Release, push imagens Docker para `ghcr.io` |
| **Deploy to Production** | `workflow_dispatch` (manual) | SSH no VPS, pull das imagens, `docker compose up -d`, health check |

## Banco de Dados

- **PostgreSQL** via EF Core com migrations automáticas no startup da API.
- Consultas de relatórios otimizadas via **Dapper** (`DapperFrotaQueryRepository`).
- Seed automático de empresa e usuário admin configurável via `SeedAdmin`.

## Segurança

- **JWT** — access token (60 min) + refresh token (7 dias).
- **Rate limiting** — 100 req/min (global), 10 req/min (login), 30 req/min (refresh).
- **Lockout** — 5 tentativas falhas → bloqueio de 5 minutos.
- **Password policy** — mín. 8 chars, maiúscula, minúscula, dígito e caractere especial.
- **HTTPS** forçado em produção com headers de segurança (HSTS, X-Frame-Options, CSP).

## Observabilidade

- Logs estruturados via **Serilog** (console + arquivo rotativo em `logs/`).
- Health check endpoint: `GET /health`.
- Audit log automático para entidades críticas (veículos, motoristas, manutenções, multas, pneus, viagens, agendamentos, empresas, pagamentos).
