# Store Manager Web

Frontend do Luke Muke System, uma aplicação de gestão para atelier de moda masculina.

## Tecnologias

- React 19
- Vite
- React Router
- Axios
- React Hook Form
- Recharts
- Tailwind CSS
- Lucide React

## Organização do código

- src/components/layout: componentes de estrutura e navegação.
- src/pages/Auth: interface de login.
- src/pages/Dashboard: painel administrativo.
- src/pages/Products: listagem, cadastro e edição de produtos.
- src/pages/Sales: interface de ponto de venda.
- src/pages/Shop: vitrine pública.
- src/routes: rotas da aplicação.
- src/services/api.js: cliente Axios e interceptor para envio do token JWT.

## Executar localmente

Requer Node.js e npm.

~~~bash
npm install
npm run dev
~~~

Para gerar a versão de produção:

~~~bash
npm run build
~~~

Para verificar padrões de código:

~~~bash
npm run lint
~~~

A URL da API está configurada em src/services/api.js. Ajuste o baseURL para a API local antes de testar a integração.

## Estado

Este frontend integra um projeto de portfólio. Algumas telas são demonstrativas e alguns fluxos dependem de endpoints que ainda não existem na API. Consulte o README principal para conhecer o escopo e as limitações.
