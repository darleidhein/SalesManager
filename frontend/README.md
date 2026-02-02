# Sales Manager - Frontend Angular

Frontend da aplicação Sales Manager desenvolvido em Angular 18.

## Instalação

```bash
npm install
```

## Desenvolvimento

```bash
npm start
```

A aplicação estará disponível em `http://localhost:4200`

## Build

```bash
npm run build
```

## Estrutura do Projeto

- `src/app/core` - Serviços core, guards, interceptors
- `src/app/features` - Módulos de funcionalidades (customers, products, sales, users)
- `src/app/shared` - Componentes compartilhados
- `src/app/auth` - Módulo de autenticação

## Configuração da API

A URL da API está configurada em `src/app/core/config/api.config.ts`. Por padrão, aponta para `http://localhost:5000/api`.
