# Luke Muke System

Sistema de gestão para um atelier de moda masculina, com área administrativa, ponto de venda e vitrine pública. O projeto combina uma API em ASP.NET Core com uma aplicação web em React.

## Visão geral

O Luke Muke System foi desenvolvido para organizar produtos, variantes de tamanho e cor, estoque e vendas. Também possui uma vitrine pública na qual clientes podem consultar produtos, montar um carrinho e encaminhar o pedido pelo WhatsApp.

## Prévia das telas

As imagens desta seção são **pré-visualizações ilustrativas**, compostas a partir da estrutura, dos componentes e do tema presentes no código-fonte. Os valores e produtos exibidos são fictícios. Não são capturas de uma sessão real nem comprovam que o ambiente publicado esteja operacional.

### Dashboard administrativo

![Prévia ilustrativa do dashboard](docs/images/01-dashboard-preview.svg)

### Ponto de venda

![Prévia ilustrativa do ponto de venda](docs/images/02-pdv-preview.svg)

### Vitrine pública

![Prévia ilustrativa da vitrine](docs/images/03-vitrine-preview.svg)

## Funcionalidades identificadas no código

### Área administrativa

- Dashboard com indicadores de valor em estoque, produtos ativos e vendas do dia.
- Gráfico de desempenho semanal.
- Lista de vendas recentes apresentada no painel.
- Cadastro, consulta, edição e exclusão de produtos.
- Cadastro de informações e variantes de produtos.
- Navegação entre visão geral, produtos e ponto de venda.
- Acesso à vitrine pública.

### Ponto de venda

- Consulta e pesquisa de produtos.
- Inclusão e remoção de itens no carrinho.
- Cálculo do total do pedido.
- Finalização da venda por meio da API, com atualização do estoque conforme a implementação do backend.

### Vitrine pública

- Catálogo de produtos.
- Filtros por categoria.
- Carrinho de compras.
- Montagem de mensagem de pedido e encaminhamento para o WhatsApp.
- Links para o Instagram do atelier.

## Tecnologias

| Camada | Tecnologias |
|---|---|
| Backend | C#, ASP.NET Core 8 |
| Persistência | Entity Framework Core |
| Banco de dados | PostgreSQL, com configuração para Supabase |
| Frontend | React 19 e Vite |
| Estilização | Tailwind CSS |
| Gráficos | Recharts |
| Navegação | React Router |
| Requisições HTTP | Axios |
| Autenticação implementada | JWT |

O repositório contém uma API organizada em controladores, modelos e contexto de dados, além de uma aplicação React separada. A documentação não classifica a estrutura como Clean Architecture, pois essa arquitetura não está demonstrada de forma completa na organização atual do código.

## Executar localmente

### Requisitos

- .NET SDK 8.
- Node.js e npm.
- Uma instância PostgreSQL acessível.
- Configuração de conexão e chave JWT próprias para o ambiente local.

### Backend

```bash
cd StoreManagerApi
dotnet restore
dotnet run
```

Configure a conexão chamada `ConexaoSupabase` na configuração do ASP.NET Core. A aplicação executa as migrações do Entity Framework Core durante a inicialização.

### Frontend

Em outro terminal:

```bash
cd store-manager-web
npm install
npm run dev
```

O cliente HTTP está configurado em `src/services/api.js`. Revise a propriedade `baseURL` para apontar para a API local antes de testar a aplicação em desenvolvimento.

## Pontos de atenção de segurança

O código atual deve passar por uma revisão de segurança antes de ser utilizado com usuários, senhas ou dados reais. Entre os pontos identificados estão comparação e armazenamento de senhas em texto puro, endpoint de registro sem proteção adicional, chave JWT alternativa definida no código, política CORS permissiva e registro da string de conexão no console durante a inicialização.

Há também um ponto crítico na configuração: a variável chamada `CHAVE_SECRETA_DO_BANCO` é descrita no próprio código como uma Service Role Key do Supabase, mas é utilizada para assinar tokens JWT. Uma chave administrativa do banco não deve ser reutilizada como segredo de assinatura de sessão. Separe os segredos e limite as permissões de cada credencial.

Não reutilize credenciais reais no repositório. Utilize variáveis de ambiente ou mecanismos próprios de gerenciamento de segredos e corrija esses pontos antes de qualquer implantação com dados reais.

O arquivo `RELATORIO_COMPLETO_PROJETO.md` é um registro histórico datado de 8 de dezembro de 2025, produzido durante uma investigação de problemas de implantação. As observações daquele documento descrevem o contexto da época e não devem ser interpretadas como confirmação do estado atual dos serviços.

## Estrutura principal

```text
.
├── StoreManagerApi/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   └── Models/
└── store-manager-web/
    └── src/
        ├── components/
        ├── pages/
        ├── routes/
        └── services/
```

## Autor

**Diogo Nascimento**

- GitHub: https://github.com/diogocoding
- Repositório: https://github.com/diogocoding/LukeMuke-System
