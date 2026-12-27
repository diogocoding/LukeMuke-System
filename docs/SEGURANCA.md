# Configuracao de seguranca

Esta versao exige configuracao por variaveis de ambiente. Nenhum segredo deve ser colocado em `appsettings.json`, no frontend ou no Git.

## Variaveis obrigatorias da API

Configure no ambiente de hospedagem do backend:

| Variavel | Finalidade |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | String de conexao PostgreSQL do Supabase. |
| `Jwt__Key` | Chave aleatoria exclusiva para assinar JWT, com pelo menos 32 bytes. Nao reutilize a Service Role Key do Supabase. |
| `Jwt__Issuer` | Emissor esperado dos tokens. |
| `Jwt__Audience` | Destinatario esperado dos tokens. |
| `AllowedOrigins__0` | `https://luke-muke-systemdt.vercel.app`, domínio de produção verificado no projeto Vercel. |

Em desenvolvimento, se `AllowedOrigins` nao estiver definido, sao permitidas apenas as origens locais `http://localhost:5173` e `http://localhost:4173`.

Gere uma chave JWT forte fora do repositorio, por exemplo com um gerador criptograficamente seguro. Guarde-a somente no gerenciador de variaveis/segredos do provedor.

## Criacao do primeiro administrador

O cadastro publico foi desativado. Para criar a primeira conta:

1. Defina temporariamente a variavel secreta `LUKE_REGISTRATION_KEY` no backend.
2. Envie uma requisicao `POST /api/auth/register` com JSON contendo `email` e `senha`.
3. Envie o mesmo segredo no cabecalho `X-Bootstrap-Key`.
4. Use uma senha com pelo menos 12 caracteres.
5. Depois que a primeira conta for criada, remova `LUKE_REGISTRATION_KEY` do ambiente.

O endpoint tambem verifica se ja existe uma conta. Depois do primeiro cadastro, novas tentativas sao recusadas.

## Senhas existentes

No primeiro login bem-sucedido apos esta atualizacao, uma senha legada em texto puro e convertida automaticamente para um hash seguro usando `PasswordHasher` do ASP.NET Core. O campo existente `Usuarios.Senha` e reutilizado, portanto nao e necessaria uma migracao destrutiva nem a redefinicao imediata de todas as contas.

A conversao ocorre individualmente no login. Ate que cada conta faca login, sua senha antiga permanece armazenada no formato anterior. Por isso, mantenha o acesso ao banco restrito e priorize o login de cada conta para concluir a conversao.

## Protecao das rotas

- `GET /api/produtos` e `GET /api/produtos/{id}` permanecem publicos para a vitrine.
- `POST /api/produtos` e `PUT /api/produtos/{id}` exigem JWT valido.
- O JWT valida assinatura, emissor, audiencia e expiracao.
- A API nao registra a string de conexao nos logs.

## Antes de publicar

Configure as variaveis acima no provedor de hospedagem. Para o frontend atualmente associado ao projeto Vercel `luke-muke-system`, use `https://luke-muke-systemdt.vercel.app` em `AllowedOrigins__0`. Sem esses valores, a API encerra a inicializacao em vez de usar chaves ou conexoes padrao inseguras.
