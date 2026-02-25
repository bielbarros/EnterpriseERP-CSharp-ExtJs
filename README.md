Kripton ERP
===========

Visão geral
-----------
Kripton ERP é uma aplicação modular (backend em ASP.NET Core + frontend ExtJS 3.x) que implementa módulos básicos de ERP: Produtos, Empresas, Clientes, Pedidos, Estoque, Financeiro, Usuários e Relatórios. O frontend está servido como arquivos estáticos em `src/Backend/Api/wwwroot` e o backend expõe uma API REST em `/api/v1`.

Screenshots
-----------
Imagens dos módulos (exibidas abaixo). As imagens estão no diretório `img/` no root do repositório.

Produtos
![Produtos](img/produtos.png)

Dashboard
![Dashboard](img/dashboard.png)

Empresas
![Empresas](img/empresas.png)

Clientes
![Clientes](img/cliente.png)

Pedidos
![Pedidos](img/pedido.png)

Estoque
![Estoque](img/estoque.png)

Financeiro
![Financeiro](img/financeiro.png)

Relatórios
![Relatórios](img/relatorios.png)

Pré-requisitos
--------------
- .NET SDK 8.0+ instalado
- SQL Server acessível (local ou remoto)
- Node/npm apenas se for editar/compilar assets front-end (não necessário para rodar estático)
- PowerShell (Windows) recomendado para scripts auxiliares

Estrutura principal
-------------------
- src/Backend/Api/                      — projeto ASP.NET Core que serve a API e o frontend estático
- src/Backend/Modules.*/                — módulos por domínio (Products, Clients, Orders, Finance, Inventory, Auth, Companies, etc.)
- src/Backend/Api/wwwroot/              — frontend ExtJS (apps, views, stores, index.html)
- scripts/                              — scripts úteis (migrações, seeds, helpers)
- imgs/                                 — screenshots dos módulos (usadas no README e documentação)

Execução rápida (desenvolvimento)
---------------------------------
1) Ajuste a string de conexão em `src/Backend/Api/appsettings.Development.json` ou use a variável de ambiente `ConnectionStrings__DefaultConnection`.
2) Configure a chave JWT (apenas em desenvolvimento): adicione `Jwt:Key`, `Jwt:Issuer` e `Jwt:Audience` em `src/Backend/Api/appsettings.Development.json` ou use User Secrets.
3) Rodar migrações e popular o banco (opcional):
   - Scripts de migração estão em `src/Backend/Api/src/**/Infra/Data/Migrations/` e há helpers em `scripts/run_migrations.ps1`.
   - Seeds SQL de exemplo estão em `src/Backend/Modules.*/*/Sql/` e também foram gerados scripts auxiliares no repositório (`scripts/`).
4) Iniciar a aplicação em modo Development:
   - PowerShell (recomendado):
     PS> .\run-dev.ps1
   - ou usando dotnet:
     PS> $Env:ASPNETCORE_ENVIRONMENT = "Development"
     PS> dotnet run --project .\src\Backend\Api\Api.csproj
5) Abrir o navegador em http://localhost:5000/index.html (o Program.cs em Development tenta abrir automaticamente).

Frontend (ExtJS)
----------------
- Os arquivos estáticos do frontend ficam em `src/Backend/Api/wwwroot/`.
- O arquivo de entrada é `index.html` que faz include das dependências ExtJS e dos arquivos `app/*`.
- Para alterar visual ou compor novos componentes edite `wwwroot/app/view/*` e `wwwroot/app/store/*`.
- Observação: usamos ExtJS 3.x (legacy). Muitos componentes seguem patterns antigos (tpl, Ext.Panel, Ext.Viewport).

Endpoints principais (visão rápida)
----------------------------------
- Auth
  - POST /api/v1/auth/login
  - POST /api/v1/auth/register
- Products
  - GET /api/v1/Products/tenant/{tenantId}
  - GET /api/v1/Products/{id}
  - POST /api/v1/Products
  - PUT /api/v1/Products/{id}
  - POST /api/v1/Products/{id}/upload-logo
- Companies
  - GET /api/v1/Companies/tenant/{tenantId}
  - POST /api/v1/Companies
  - PUT /api/v1/Companies/{id}
  - POST /api/v1/Companies/{id}/upload-logo
- Clients
  - GET /api/v1/Clients/tenant/{tenantId}
  - POST /api/v1/Clients
  - PUT /api/v1/Clients/{id}
  - GET /api/v1/Clients/{id}/purchases
- Orders
  - GET /api/v1/Orders/{id}
  - POST /api/v1/Orders
  - GET /api/v1/Orders/tenant/{tenantId}
  - POST /api/v1/Orders/{id}/confirm
  - POST /api/v1/Orders/{id}/cancel
- Inventory / Stock
  - GET /api/v1/Stock/movements
  - POST /api/v1/Stock/movements
  - GET /api/v1/Stock/products/{productId}/company/{companyId}/balance
- Finance
  - GET /api/v1/Finance/accounts/company/{companyId}
  - POST /api/v1/Finance/accounts/{id}/pay
- Users (Admin only)
  - GET /api/v1/Users/tenant/{tenantId}  (requer role Admin)
  - POST /api/v1/Users
  - PUT /api/v1/Users/{id}
- Reports
  - GET /api/v1/reports/sales?from=&to=&companyId=
  - GET /api/v1/reports/top-products?top=10&companyId=
  - GET /api/v1/reports/accounts-summary?companyId=

Verificações e troubleshooting rápido
-------------------------------------
- Se ver 403 em /Users/tenant it's because that endpoint requires Admin role. Use conta Admin ou ajuste permissões.
- Se ver 404 em arquivos ExtJS (ext-all.js, ext-all.css ou imagens) verifique `wwwroot/ext/*` e cache do navegador.
- JWT: se receber erro "Jwt:Key is not configured", configure `Jwt:Key` em appsettings.Development.json (ou use User Secrets).
- Porta em uso: caso Kestrel não inicie por porta ocupada, use `--urls` ou altere `ASPNETCORE_URLS`.
- Logs: Backend escreve no console; frontend use DevTools (Console + Network) para depurar requests e scripts.

Populando dados de desenvolvimento
----------------------------------
- Há scripts SQL e seeds no projeto para popular tenants de teste. Exemplo:
  - scripts/seed_tenant.sql (ou similar) — contém instruções para inserir Companies, Clients, Products, Orders e Users de teste.
- Também está disponível o arquivo `src/Backend/Modules.Auth/Sql/auth_schema.sql` que descreve a tabela de Users/Roles.


Notas finais
------------
- Este README é um guia rápido para desenvolvimento e testes locais. Para produção, garanta configuração segura de JWT, HTTPS e um reverse proxy apropriado.
- As imagens dos módulos estão em `img/` — use-as na documentação ou no README estendido.



