# Instalação do Frontend Angular - Sales Manager

## Pré-requisitos

- Node.js 18+ instalado
- npm ou yarn

## Passos para Instalação

1. **Instalar o Angular CLI globalmente (se ainda não tiver):**
```bash
npm install -g @angular/cli
```

2. **Navegar para a pasta frontend:**
```bash
cd frontend
```

3. **Instalar as dependências:**
```bash
npm install
```

4. **Configurar a URL da API:**
   - Edite o arquivo `src/app/core/config/api.config.ts`
   - Ajuste a `baseUrl` se sua API estiver em uma porta diferente
   - Por padrão: `http://localhost:5000/api`

5. **Iniciar o servidor de desenvolvimento:**
```bash
npm start
```

6. **Acessar a aplicação:**
   - Abra o navegador em `http://localhost:4200`

## Credenciais Padrão

- **Usuário:** darleidhein
- **Senha:** 123

## Estrutura do Projeto

```
frontend/
├── src/
│   ├── app/
│   │   ├── core/           # Serviços, guards, interceptors
│   │   ├── features/        # Módulos de funcionalidades
│   │   │   ├── auth/        # Autenticação
│   │   │   ├── customers/   # Clientes
│   │   │   ├── products/    # Produtos
│   │   │   ├── sales/       # Vendas
│   │   │   └── users/       # Usuários
│   │   ├── shared/          # Componentes compartilhados
│   │   └── app.component.ts
│   ├── index.html
│   ├── main.ts
│   └── styles.css
├── angular.json
├── package.json
└── tsconfig.json
```

## Build para Produção

```bash
npm run build
```

Os arquivos serão gerados na pasta `dist/sales-manager-frontend`

## Funcionalidades Implementadas

✅ Autenticação com JWT
✅ CRUD de Clientes
✅ CRUD de Produtos
✅ CRUD de Vendas
✅ Listagem de Usuários
✅ Dashboard com estatísticas
✅ Guards de autenticação
✅ Interceptor para JWT
✅ Layout responsivo

## Troubleshooting

### Erro de CORS
Se encontrar erros de CORS, verifique se a API está configurada para aceitar requisições do frontend. A configuração está em `src/SalesManager.Api/Configuration/CorsConfiguration.cs`

### Erro ao conectar com a API
Verifique se:
1. A API está rodando
2. A URL no `api.config.ts` está correta
3. A porta da API está correta (padrão: 5000)
