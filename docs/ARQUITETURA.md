# Arquitetura do Luke Muke System

## Objetivo

Projeto full stack de gestão para um atelier de moda masculina. A proposta é organizar catálogo, variantes de produtos, estoque e rotinas administrativas, além de disponibilizar uma vitrine pública.

Este documento descreve a arquitetura representada pelo código versionado. Não pressupõe infraestrutura remota ativa.

## Visão em camadas

~~~text
Cliente / Navegador
       |
       v
React SPA (Vite)
       |
       | HTTP + JSON, Axios
       | Authorization: Bearer JWT, quando disponível
       v
ASP.NET Core Web API
       |
       +--> AuthController
       +--> ProdutosController
       |
       v
AppDbContext (Entity Framework Core)
       |
       v
Npgsql
       |
       v
PostgreSQL
~~~

## Backend, StoreManagerApi

### Controllers

- AuthController.cs: cadastro inicial controlado e autenticação. O login valida a senha, atualiza credenciais legadas para hash quando aplicável e emite JWT.
- ProdutosController.cs: consulta pública de produtos e variantes, criação e atualização protegidas por autorização.

### Data

- AppDbContext.cs: registra os conjuntos de entidades Produtos, Variantes, Vendas e Usuarios.

### Models

| Entidade | Responsabilidade |
|---|---|
| Produto | Dados do produto, categoria, preços e até quatro URLs de imagem |
| Variante | Tamanho, cor, quantidade em estoque e vínculo com produto |
| Venda | Estrutura básica para data e valor total de uma venda |
| Usuario | Identidade de acesso e armazenamento do hash da senha |

### Migrations

O histórico de migrations registra a criação e evolução do esquema relacional. As migrations são executadas pelo Entity Framework Core durante a inicialização da API.

## Frontend, store-manager-web

| Diretório | Responsabilidade |
|---|---|
| src/components/layout | Componentes de estrutura e navegação |
| src/pages/Auth | Interface de login |
| src/pages/Dashboard | Painel e indicadores |
| src/pages/Products | Consulta e formulário de produtos |
| src/pages/Sales | Interface de ponto de venda |
| src/pages/Shop | Vitrine pública |
| src/routes | Mapeamento de URLs para páginas |
| src/services | Cliente Axios e inclusão do JWT nas requisições |

O interceptor do Axios procura o token luke_token no armazenamento local do navegador e o envia no cabeçalho Authorization. Isso facilita o transporte do token, mas não substitui a autorização aplicada pela API.

## Persistência e relacionamentos

- Um produto pode possuir várias variantes.
- Cada variante pertence a um produto por meio de ProdutoId.
- O relacionamento configurado permite propagar a exclusão do produto para suas variantes.
- Produtos possuem campos de URL para até quatro imagens.
- Vendas e usuários possuem entidades próprias.

A estrutura de dados é descrita pelas classes de modelo e pelas migrations em StoreManagerApi/Migrations.

## Segurança implementada no código

- JWT Bearer com validação de assinatura, emissor, audiência e expiração.
- Segredo JWT obrigatório por configuração externa.
- Hash de senha com PasswordHasher<Usuario>.
- Cadastro inicial condicionado a uma chave de bootstrap.
- CORS baseado em origens configuradas.
- Leituras públicas de catálogo e operações de escrita de produtos protegidas por autorização.
- Não registrar connection strings nos logs.

Consulte SEGURANCA.md para detalhes de configuração.

## Limitações funcionais

- O dashboard ainda usa dados demonstrativos em partes da interface e consulta um endpoint que não existe no controller.
- O frontend apresenta ação de exclusão de produto, mas a API não possui endpoint DELETE.
- A tela de vendas possui carrinho e cálculo visual, mas o endpoint de checkout não está implementado.
- A entidade Venda não representa, por si só, um fluxo de checkout, pagamento ou movimentação de estoque.
- As rotas administrativas do React não possuem proteção de navegação dedicada.
- O projeto não inclui testes de integração que comprovem os fluxos completos com banco de dados.

Essas limitações devem ser consideradas ao avaliar o escopo do projeto.

## Infraestrutura

O código possui configurações e arquivos que permitem preparar execução local e implantação, incluindo Dockerfile, workflow de CI e integração com PostgreSQL. A existência desses arquivos não significa que os serviços externos estejam ativos. O repositório é mantido como portfólio e referência de código, sem compromisso de disponibilidade contínua de infraestrutura.
