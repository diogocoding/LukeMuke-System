# Luke Muke System

Sistema web de gestão para um atelier de moda masculina. O projeto reúne uma interface administrativa, módulo de produtos e estoque, ponto de venda e vitrine pública.

Aplicação full stack construída com **ASP.NET Core 8, C#, Entity Framework Core, PostgreSQL, React 19 e Vite**. O foco é demonstrar organização de código, integração entre frontend e API REST, modelagem relacional, autenticação JWT e evolução de requisitos.

> **Estado do projeto:** este repositório é mantido como projeto de portfólio e demonstração técnica. A infraestrutura de hospedagem e o banco remoto não fazem parte de uma demonstração permanente. Algumas telas e fluxos são parciais ou demonstrativos. Consulte as limitações abaixo.

## Visão geral

O Luke Muke foi pensado para apoiar a rotina de um pequeno negócio de moda masculina, conectando a administração interna à experiência de consulta de produtos pelo cliente.

## Prévia das interfaces

As imagens são **representações ilustrativas da interface**, preparadas para documentar a proposta visual. Os dados exibidos são fictícios e não representam uma sessão real.

### Dashboard administrativo

![Prévia ilustrativa do dashboard](docs/images/01-dashboard-preview.svg)

### Ponto de venda

![Prévia ilustrativa do ponto de venda](docs/images/02-pdv-preview.svg)

### Vitrine pública

![Prévia ilustrativa da vitrine](docs/images/03-vitrine-preview.svg)

## Funcionalidades e módulos

| Módulo | O que o código apresenta | Situação |
|---|---|---|
| Autenticação | Login, geração e validação de JWT, cadastro inicial protegido por chave de bootstrap e hash de senha | Implementado na API, depende de banco configurado |
| Dashboard | Indicadores, gráficos e área de vendas recentes | Interface presente, parte dos dados é simulada |
| Produtos | Listagem, cadastro e edição de produtos | API possui leitura pública e criação/edição autenticadas |
| Variantes e estoque | Grade por tamanho, cor e quantidade | Modelagem e relacionamento presentes |
| Ponto de venda | Busca de produtos, carrinho e cálculo de total | Interface presente, finalização integrada não implementada |
| Vitrine | Catálogo, filtros, carrinho e encaminhamento de pedido pelo WhatsApp | Interface presente, catálogo depende da API |

## Arquitetura

A solução está dividida em duas aplicações independentes.

### Backend, StoreManagerApi

API REST em C# com ASP.NET Core 8.

- **Controllers:** endpoints HTTP de autenticação e produtos.
- **Data:** AppDbContext, responsável pelo mapeamento entre entidades e banco.
- **Models:** entidades Produto, Variante, Venda e Usuario.
- **Migrations:** histórico de evolução do esquema com Entity Framework Core.
- **Program.cs:** injeção de dependências, PostgreSQL, autenticação JWT, autorização, CORS e pipeline HTTP.
- **Dockerfile:** construção da API em contêiner.

A persistência utiliza Entity Framework Core com o provedor Npgsql para PostgreSQL. As migrations versionadas descrevem a evolução das tabelas, incluindo produtos, variantes, vendas, usuários e campos de imagens dos produtos.

### Frontend, store-manager-web

Aplicação SPA construída com React 19 e Vite.

- **components/layout:** componentes estruturais, como menu lateral e layout administrativo.
- **pages/Auth:** interface de login.
- **pages/Dashboard:** painel de indicadores.
- **pages/Products:** listagem e formulário de produtos.
- **pages/Sales:** interface de ponto de venda.
- **pages/Shop:** vitrine pública.
- **routes:** configuração de rotas.
- **services:** cliente HTTP Axios e interceptor para envio do token JWT.

### Fluxo de comunicação

~~~text
┌──────────────────────────────────────────────┐
│              React 19 + Vite                 │
│                                              │
│  Login  Dashboard  Produtos  PDV  Vitrine    │
│                 │                            │
│          Axios + JWT Bearer                  │
└──────────────────────┬───────────────────────┘
                       │ HTTP / JSON
                       ▼
┌──────────────────────────────────────────────┐
│             ASP.NET Core 8 API               │
│                                              │
│       AuthController  ProdutosController     │
│                    │                         │
│                AppDbContext                  │
│                    │                         │
│          Entity Framework Core               │
└──────────────────────┬───────────────────────┘
                       │ Npgsql
                       ▼
┌──────────────────────────────────────────────┐
│                 PostgreSQL                   │
│                                              │
│ Produtos  Variantes  Vendas  Usuarios        │
└──────────────────────────────────────────────┘
~~~

O diagrama representa a arquitetura prevista pelo código. Não significa que os serviços externos estejam atualmente provisionados ou disponíveis.

## Tecnologias

| Área | Tecnologias |
|---|---|
| Linguagem backend | C# |
| Framework backend | ASP.NET Core 8 |
| API | Controllers REST, JSON |
| ORM | Entity Framework Core 8 |
| Banco relacional | PostgreSQL |
| Driver PostgreSQL | Npgsql |
| Autenticação | JWT Bearer |
| Hash de senhas | ASP.NET Core PasswordHasher |
| Frontend | React 19 |
| Build e desenvolvimento | Vite 7 |
| Rotas | React Router |
| Requisições HTTP | Axios |
| Formulários | React Hook Form |
| Gráficos | Recharts |
| Estilização | Tailwind CSS |
| Ícones | Lucide React |
| Qualidade de código | ESLint |
| Automação | GitHub Actions |
| Contêiner | Docker |

## Estrutura do repositório

~~~text
LukeMuke-System/
├── .github/
│   └── workflows/
│       └── validacao.yml
├── docs/
│   ├── images/
│   │   ├── 01-dashboard-preview.svg
│   │   ├── 02-pdv-preview.svg
│   │   └── 03-vitrine-preview.svg
│   ├── ARQUITETURA.md
│   └── SEGURANCA.md
├── StoreManagerApi/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   └── ProdutosController.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Migrations/
│   ├── Models/
│   │   ├── Produto.cs
│   │   ├── Usuario.cs
│   │   ├── Variantes.cs
│   │   └── Venda.cs
│   ├── Properties/
│   ├── Dockerfile
│   ├── Program.cs
│   └── StoreManagerApi.csproj
├── store-manager-web/
│   ├── public/
│   ├── src/
│   │   ├── components/layout/
│   │   ├── pages/
│   │   │   ├── Auth/
│   │   │   ├── Dashboard/
│   │   │   ├── Products/
│   │   │   ├── Sales/
│   │   │   └── Shop/
│   │   ├── routes/
│   │   ├── services/
│   │   ├── App.jsx
│   │   ├── index.css
│   │   └── main.jsx
│   ├── package.json
│   └── vite.config.js
├── .gitignore
├── SistemadeVendaDT.sln
└── readme.md
~~~

## Decisões técnicas e segurança

A revisão de segurança introduziu ou consolidou as seguintes práticas no backend:

- Senhas novas são armazenadas com hash por meio de PasswordHasher<Usuario>.
- Senhas legadas em texto puro podem ser convertidas para hash após autenticação bem-sucedida.
- O cadastro inicial exige uma chave temporária enviada no cabeçalho X-Bootstrap-Key e só funciona enquanto não existir usuário cadastrado.
- A chave JWT, emissor e audiência são obtidos da configuração do ambiente, sem segredo fixo alternativo no código.
- A API valida assinatura, emissor, audiência e validade temporal do JWT.
- A origem CORS é configurada explicitamente.
- A string de conexão não é registrada nos logs.
- A leitura de produtos permanece pública para a vitrine. Criação e edição exigem autenticação.
- Arquivos de build e configurações locais sensíveis são ignorados pelo Git.

Essas medidas representam o estado do código, não uma certificação de segurança. Consulte [docs/SEGURANCA.md](docs/SEGURANCA.md).

## Limitações conhecidas

O repositório não deve ser apresentado como um ERP comercial completo ou como uma aplicação atualmente disponível para operação.

- O dashboard contém indicadores e visualizações com dados demonstrativos no frontend. A chamada GET /produtos/dashboard não possui endpoint correspondente na API.
- A interface de produtos apresenta ação de exclusão, mas não existe endpoint DELETE /api/produtos/{id} no controller atual.
- O ponto de venda chama POST /produtos/checkout, mas a API não implementa esse endpoint. Portanto, a conclusão integrada da venda e a baixa de estoque não estão disponíveis.
- A entidade e a tabela de vendas existem no modelo e nas migrations, mas isso não equivale a um processo de vendas completo.
- As rotas administrativas do frontend não possuem um guard de navegação próprio. A proteção de operações deve ser aplicada e validada no backend.
- O cadastro e a edição de produtos estão implementados no controller, mas não há cobertura de testes automatizados de integração demonstrando todos os cenários.
- O banco remoto e os serviços de hospedagem não são dependências permanentes deste repositório.

## Executar o código localmente

A execução local é opcional e requer configuração própria. Não há banco remoto de demonstração garantido.

### Pré-requisitos

- .NET SDK 8.
- Node.js compatível com Vite 7.
- npm.
- Uma instância PostgreSQL acessível.

### API

Configure ConnectionStrings:DefaultConnection e os parâmetros Jwt:Key, Jwt:Issuer, Jwt:Audience e AllowedOrigins:0 usando User Secrets ou variáveis de ambiente. Não adicione credenciais ao Git.

~~~bash
cd StoreManagerApi
dotnet restore
dotnet run
~~~

A API executa as migrations pendentes na inicialização. Isso exige que o PostgreSQL esteja acessível e que a conta configurada tenha as permissões necessárias.

### Frontend

Em outro terminal:

~~~bash
cd store-manager-web
npm install
npm run dev
~~~

O endereço da API está definido em src/services/api.js. Para executar localmente, revise o baseURL para apontar para a instância local.

### Validação automatizada

O workflow em .github/workflows/validacao.yml automatiza validações de build do backend e frontend, além de lint do frontend. A aprovação confirma essas etapas de compilação e análise estática, não a disponibilidade de banco remoto nem a conclusão de todos os fluxos de negócio.

## Documentação complementar

- [Arquitetura e organização do código](docs/ARQUITETURA.md)
- [Configuração e decisões de segurança](docs/SEGURANCA.md)
- [Workflow de validação](.github/workflows/validacao.yml)

## Autor

**Diogo Nascimento**

- GitHub: [@diogocoding](https://github.com/diogocoding)
- Projeto: [LukeMuke-System](https://github.com/diogocoding/LukeMuke-System)
