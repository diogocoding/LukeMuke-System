# Segurança e configuração

Este documento descreve as práticas de segurança presentes no código do Luke Muke System e os parâmetros necessários para uma eventual execução local. O repositório é um projeto de portfólio, não um serviço de produção com infraestrutura garantida.

## Princípios adotados

- Nenhum segredo real deve ser versionado.
- A chave JWT é obrigatória e deve vir da configuração do ambiente.
- A chave JWT deve ser exclusiva da aplicação e não pode ser substituída por uma chave administrativa do banco.
- Senhas novas são armazenadas com PasswordHasher<Usuario>.
- O cadastro inicial exige uma chave de bootstrap temporária.
- CORS deve aceitar apenas origens explicitamente autorizadas.
- A string de conexão não deve aparecer em logs.
- A API mantém leitura pública do catálogo e exige JWT para criação e edição de produtos.

## Configuração para execução local

Configure os seguintes valores usando User Secrets ou variáveis de ambiente:

| Chave de configuração | Finalidade |
|---|---|
| ConnectionStrings:DefaultConnection | Conexão com PostgreSQL |
| Jwt:Key | Segredo aleatório e exclusivo para assinatura de JWT, com pelo menos 32 bytes |
| Jwt:Issuer | Emissor esperado dos tokens |
| Jwt:Audience | Audiência esperada dos tokens |
| AllowedOrigins:0 | Origem autorizada do frontend local |

Em variáveis de ambiente do ASP.NET Core, use dois sublinhados para representar níveis, por exemplo Jwt__Key e ConnectionStrings__DefaultConnection.

Não copie valores de produção ou credenciais antigas para o repositório.

## Cadastro inicial

O endpoint POST /api/auth/register só permite a criação inicial quando:

1. A variável LUKE_REGISTRATION_KEY está configurada no backend.
2. A requisição envia a mesma chave no cabeçalho X-Bootstrap-Key.
3. Ainda não existe usuário cadastrado.
4. O email e a senha atendem às validações da API.

A senha inicial deve ter pelo menos 12 caracteres. Após a criação do primeiro usuário, remova a chave de bootstrap do ambiente.

## Senhas legadas

O login contém compatibilidade para senhas antigas em texto puro. Quando uma autenticação legada é bem-sucedida, o valor é substituído por um hash gerado pelo PasswordHasher<Usuario>. Essa compatibilidade não torna apropriado manter senhas em texto puro, por isso a conversão deve ocorrer o quanto antes em qualquer ambiente com dados reais.

## Autorização

- GET /api/produtos e GET /api/produtos/{id} são públicos.
- POST /api/produtos exige JWT.
- PUT /api/produtos/{id} exige JWT.
- O controller atual não implementa endpoint DELETE nem checkout.

O frontend envia o JWT quando existe um token salvo, mas a autorização efetiva deve sempre ser validada pela API.

## Limitações e observações

As práticas descritas refletem o código revisado, mas não constituem auditoria formal, pentest ou certificação. O projeto não deve receber dados pessoais ou comerciais reais sem nova revisão de segurança, testes de integração e configuração operacional adequada.
