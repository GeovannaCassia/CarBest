# Sistema de Gerenciamento de Estacionamento - Frontend

Este é o frontend do sistema de gerenciamento de estacionamento, desenvolvido como parte do Trabalho 1 da disciplina de TADS (Tecnologia em Análise e Desenvolvimento de Sistemas). A aplicação permite gerenciar aluguéis de vagas, clientes, veículos, fabricantes e funcionários de forma intuitiva e responsiva.

## Figma
- ## 🔗Segue Link do figma: [FIGMA CARBEST](https://www.figma.com/proto/vsSapIRsKJYBcjBz3JuoB3/Carbest?node-id=0-1&t=OzDMa7QEHz109rYL-1)

## Tecnologias Utilizadas

- **Nuxt 4**: Framework Vue.js para desenvolvimento de aplicações universais (SSR/SSG).
- **Vue 3**: Framework JavaScript progressivo para construção de interfaces de usuário.
- **TypeScript**: Superset do JavaScript que adiciona tipagem estática.
- **Tailwind CSS**: Framework CSS utilitário para estilização rápida e responsiva.
- **@nuxt/image**: Módulo Nuxt para otimização de imagens.
- **@vueuse/core**: Coleção de composables Vue.js para funcionalidades comuns.

## Pré-requisitos

Antes de iniciar, certifique-se de que você tem os seguintes softwares instalados:

- **Node.js** (versão 18 ou superior)
- **npm** ou **yarn** (gerenciador de pacotes)

## Instalação

1. Clone o repositório ou navegue até a pasta do frontend:
   ```bash
   cd Estacionamento-Trabalho1-TADS/frontend
   ```

2. Instale as dependências:
   ```bash
   npm install
   ```

## Desenvolvimento

Para iniciar o servidor de desenvolvimento:

```bash
npm run dev
```

A aplicação estará disponível em `http://localhost:3000`.

### Scripts Disponíveis

- `npm run dev`: Inicia o servidor de desenvolvimento.
- `npm run build`: Compila a aplicação para produção.
- `npm run preview`: Visualiza a build de produção localmente.
- `npm run generate`: Gera arquivos estáticos (SSG).

## Estrutura do Projeto

```
frontend/
├── assets/          # Arquivos estáticos (CSS, imagens, etc.)
├── components/      # Componentes Vue reutilizáveis
│   ├── Cards.vue
│   ├── CardsConsultas.vue
│   ├── CardsFiltros.vue
│   └── ...
├── composables/     # Composables Vue para lógica reutilizável
│   └── useAPI.ts    # Integração com a API backend
├── layouts/         # Layouts da aplicação
├── pages/           # Páginas da aplicação (rotas automáticas)
│   ├── consultas/
│   │   ├── [name].vue       # Página de consulta genérica
│   │   └── [entity]/
│   │       └── detalhes/
│   │           └── [id].vue # Detalhes de entidade
│   └── ...
├── public/          # Arquivos públicos (imagens, ícones)
├── app.vue          # Componente raiz da aplicação
├── nuxt.config.ts   # Configuração do Nuxt
├── package.json     # Dependências e scripts
└── tsconfig.json    # Configuração TypeScript
```

## Como o Projeto Foi Desenvolvido

### Início do Projeto
O projeto foi iniciado utilizando o template minimal do Nuxt 4, que fornece uma base sólida para aplicações Vue.js com renderização do lado do servidor (SSR). O comando `npx nuxi@latest init frontend` foi usado para criar a estrutura inicial.

### Configuração Inicial
1. **TypeScript**: Integrado para adicionar tipagem estática, melhorando a manutenção e reduzindo erros em tempo de execução.
2. **Tailwind CSS**: Adicionado via módulo `@nuxtjs/tailwindcss` para estilização rápida e consistente. Um arquivo customizado `assets/css/font.css` foi criado para fontes específicas.
3. **@nuxt/image**: Configurado para otimização automática de imagens, melhorando o desempenho da aplicação.

### Desenvolvimento das Funcionalidades
1. **Estrutura de Páginas**: Utilizando o sistema de roteamento automático do Nuxt, foram criadas páginas dinâmicas para consultas de entidades (`consultas/[name].vue`) e detalhes (`consultas/[entity]/detalhes/[id].vue`).
2. **Componentes**: Desenvolvidos componentes reutilizáveis como `CardsConsultas.vue` para exibir itens em formato de cartão, facilitando a visualização e interação com os dados.
3. **Integração com Backend**: Criado o composable `useAPI.ts` para centralizar as chamadas à API REST do backend .NET. Este composable utiliza `fetch` para operações CRUD (Create, Read, Update, Delete) em entidades como Veículo, Cliente, Fabricante, Funcionário e Aluguel.
4. **Estado Global**: Implementado um barramento global (`useGlobalBus`) para comunicação entre componentes, permitindo atualizações em tempo real após operações como exclusão de itens.
5. **Mapeamento de Dados**: Para cada entidade, foi implementado um mapeamento específico dos dados da API para o formato esperado pelos componentes, garantindo consistência na apresentação.

### Design e UX
- **Paleta de Cores**: Definida uma paleta consistente com tons de rosa (#BC4EA7, #DD97D0) para identidade visual.
- **Navegação Intuitiva**: Links e botões para adicionar, editar, excluir e visualizar detalhes de cada entidade.

### Funcionalidades Principais
- **Consulta de Entidades**: Listagem paginada e filtrável de veículos, clientes, fabricantes, funcionários e aluguéis.
- **CRUD Completo**: Capacidade de criar, ler, atualizar e deletar registros para todas as entidades.
- **Detalhes Expandidos**: Páginas dedicadas para visualização detalhada de cada item.
- **Integração com API**: Comunicação seamless com o backend .NET via endpoints REST.

## Integração com Backend

O frontend se conecta a um backend desenvolvido em .NET (localizado em `../backend`), que fornece APIs REST para:

- `/api/Veiculo`
- `/api/Cliente`
- `/api/Fabricante`
- `/api/Funcionario`
- `/api/Aluguel`

Certifique-se de que o backend esteja rodando antes de iniciar o frontend para desenvolvimento.

## Deploy

Para deploy em produção:

1. Execute o build:
   ```bash
   npm run build
   ```

2. Para visualização local da build:
   ```bash
   npm run preview
   ```

Para deploy em servidores, consulte a [documentação de deployment do Nuxt](https://nuxt.com/docs/getting-started/deployment).
