# CNAB - Importador de Transações Financeiras

Uma aplicação web moderna em .NET Core para importar, processar e visualizar transações financeiras no formato CNAB (Código de Normatização e Técnica Bancária).

## 🎯 Funcionalidades

- ✅ Upload e parsing de arquivos CNAB
- ✅ Armazenamento em banco de dados PostgreSQL
- ✅ Normalização automática de dados
- ✅ Cálculo de saldo por loja
- ✅ Visualização de transações por loja
- ✅ API RESTful completa
- ✅ Interface web responsiva (sem frameworks CSS)
- ✅ Testes unitários automatizados
- ✅ Docker Compose para ambiente completo

## 📋 Pré-requisitos

- .NET 9.0 SDK
- PostgreSQL 16+ (ou Docker)
- Docker e Docker Compose (opcional, para ambiente containerizado)

## 🚀 Instalação e Execução

### Opção 1: Execução Local

#### 1. Clonar o repositório

```bash
git clone <seu-repositorio>
cd Cnab.documentation
```

#### 2. Configurar o banco de dados

Certifique-se de que PostgreSQL está rodando em `localhost:5432` com as seguintes credenciais padrão:
- **Usuário**: postgres
- **Senha**: postgres
- **Banco**: cnab

Ou atualize a string de conexão em `src/Cnab/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=seu_host;Port=5432;Database=cnab;Username=seu_usuario;Password=sua_senha"
  }
}
```

#### 3. Aplicar migrations

```bash
cd src/Cnab
dotnet ef database update -p ../Cnab.Database -s .
cd ../..
```

#### 4. Executar a aplicação

```bash
dotnet run --project src/Cnab/Cnab.csproj
```

A aplicação estará disponível em `http://localhost:5000`

### Opção 2: Execução com Docker Compose

```bash
docker-compose up -d
```

A aplicação estará disponível em `http://localhost:5000`

Para parar os containers:

```bash
docker-compose down
```

## 📁 Estrutura do Projeto

```
.
├── src/
│   ├── Cnab/                          # Projeto principal (ASP.NET Core)
│   │   ├── Program.cs                 # Configuração da aplicação
│   │   ├── appsettings.json          # Configurações
│   │   └── wwwroot/                   # Arquivos estáticos (HTML, CSS, JS)
│   ├── Cnab.Api.Contracts/            # DTOs de requisição/resposta
│   ├── Cnab.Api.Controllers/          # Controllers da API
│   ├── Cnab.Business/                 # Lógica de negócio
│   ├── Cnab.Business.Contracts/       # Interfaces e DTOs do negócio
│   ├── Cnab.Database/                 # Entity Framework DbContext
│   └── Cnab.Database.Contracts/       # Entidades do banco
├── tests/
│   └── Cnab.Tests/                    # Testes unitários (xUnit)
├── Dockerfile                          # Dockerfile para containerização
├── compose.yaml                        # Docker Compose configuration
├── init.sql                            # Script SQL inicial
└── Cnab.sln                           # Arquivo de solução
```

## 🔌 API Endpoints

### 1. Importar Arquivo CNAB

**POST** `/api/cnab/import`

Realiza o upload e importação de um arquivo CNAB.

**Request:**
```
Content-Type: multipart/form-data

Body:
- file: <arquivo CNAB .txt ou .cnab>
```

**Response (200 OK):**
```json
{
  "success": true,
  "transactionsImported": 150,
  "message": "Successfully imported 150 transactions"
}
```

**Response (400 Bad Request):**
```json
{
  "success": false,
  "transactionsImported": 0,
  "message": "Error importing file: [erro específico]"
}
```

### 2. Listar Lojas com Saldos

**GET** `/api/stores`

Retorna lista de todas as lojas com seus saldos atualizados.

**Response (200 OK):**
```json
{
  "stores": [
    {
      "id": 1,
      "name": "LOJA A",
      "ownerName": "JOÃO DA SILVA",
      "balance": 5000.50,
      "transactionCount": 25
    },
    {
      "id": 2,
      "name": "LOJA B",
      "ownerName": "MARIA DOS SANTOS",
      "balance": -1200.30,
      "transactionCount": 18
    }
  ]
}
```

### 3. Detalhes de Loja e Transações

**GET** `/api/stores/{id}`

Retorna detalhes completos de uma loja incluindo todas as suas transações.

**Response (200 OK):**
```json
{
  "id": 1,
  "name": "LOJA A",
  "ownerName": "JOÃO DA SILVA",
  "balance": 5000.50,
  "transactions": [
    {
      "id": 1,
      "type": 1,
      "date": "2025-01-03T00:00:00Z",
      "amount": 1500.00,
      "cpf": "12345678901",
      "card": "1234567890123",
      "time": "12:02:00",
      "transactionTypeDescription": "Débito",
      "sign": "+"
    }
  ]
}
```

**Response (404 Not Found):**
```
Loja não encontrada
```

## 📊 Formato do Arquivo CNAB

O arquivo CNAB deve conter uma transação por linha com os seguintes campos de posição fixa:

| Campo | Início | Fim | Tamanho | Tipo |
|-------|--------|-----|---------|------|
| Tipo | 1 | 1 | 1 | Número |
| Data | 2 | 9 | 8 | YYYYMMDD |
| Valor | 10 | 19 | 10 | Número (divide por 100) |
| CPF | 20 | 30 | 11 | String |
| Cartão | 31 | 42 | 12 | String |
| Hora | 43 | 48 | 6 | HHmmss |
| Dono Loja | 49 | 62 | 14 | String |
| Nome Loja | 63 | 81 | 19 | String |

### Tipos de Transação

| Código | Descrição | Natureza | Sinal |
|--------|-----------|----------|-------|
| 1 | Débito | Entrada | + |
| 2 | Boleto | Saída | - |
| 3 | Financiamento | Saída | - |
| 4 | Crédito | Entrada | + |
| 5 | Recebimento Empréstimo | Entrada | + |
| 6 | Vendas | Entrada | + |
| 7 | Recebimento TED | Entrada | + |
| 8 | Recebimento DOC | Entrada | + |
| 9 | Aluguel | Saída | - |

### Exemplo de Arquivo CNAB

```
1202501031500000200012345678901234567890123451202 JOÃO DA SILVA      LOJA A
2202501051200000150112345678901234567890123451202 JOÃO DA SILVA      LOJA A
4202501091000000250011234567890134567890123451202 JOÃO DA SILVA      LOJA A
```

Um exemplo completo está disponível em `sample.txt`.

## 🧪 Testes Unitários

Executar todos os testes:

```bash
dotnet test tests/Cnab.Tests/
```

Executar testes com cobertura:

```bash
dotnet test tests/Cnab.Tests/ /p:CollectCoverageMetrics=True
```

Os testes cobrem:
- Parsing de linhas CNAB
- Tratamento de múltiplas linhas
- Normalização de valores
- Extração de data e hora
- Validação de tipos de transação
- Tratamento de linhas inválidas

## 🗄️ Banco de Dados

### Schema

O banco de dados é criado automaticamente via Entity Framework Migrations com as seguintes tabelas:

#### Stores
```sql
CREATE TABLE stores (
  id SERIAL PRIMARY KEY,
  name VARCHAR(19) NOT NULL,
  owner_name VARCHAR(14) NOT NULL,
  balance NUMERIC(15,2) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

#### Transactions
```sql
CREATE TABLE transactions (
  id SERIAL PRIMARY KEY,
  store_id INTEGER NOT NULL,
  type INTEGER NOT NULL,
  date DATE NOT NULL,
  amount NUMERIC(15,2) NOT NULL,
  cpf VARCHAR(11) NOT NULL,
  card VARCHAR(12) NOT NULL,
  time TIME NOT NULL,
  transaction_type_description VARCHAR(30) NOT NULL,
  sign CHAR(1) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (store_id) REFERENCES stores(id) ON DELETE CASCADE
);
```

### Backup e Restauração

Fazer backup:

```bash
docker exec cnab-postgres pg_dump -U postgres cnab > backup.sql
```

Restaurar:

```bash
docker exec -i cnab-postgres psql -U postgres cnab < backup.sql
```

## 🛠️ Desenvolvimento

### Adicionar Nova Migration

```bash
cd src/Cnab
dotnet ef migrations add NomeMigration -p ../Cnab.Database -s .
cd ../..
```

### Desfazer Última Migration

```bash
cd src/Cnab
dotnet ef migrations remove -p ../Cnab.Database -s .
cd ../..
```

### Compilar Projeto

```bash
dotnet build
```

### Publicar Aplicação

```bash
dotnet publish -c Release -o ./publish
```

## 📝 Commits

Este projeto segue o padrão de commits atômicos e bem descritos:

```bash
# Exemplo de bom commit
git commit -m "feat: add CNAB parser with transaction type support"
git commit -m "test: add unit tests for CNAB parser"
git commit -m "docs: update API documentation"
```

## 🔒 Segurança

- Validação de entrada em todos os endpoints
- Prevenção de SQL injection via Entity Framework
- CORS configurado para aceitar requisições de qualquer origem (em produção, configurar corretamente)
- Strings de conexão sensíveis não devem estar no repositório

## 📈 Performance

- Queries otimizadas com índices no banco de dados
- Lazy loading desabilitado para evitar N+1 queries
- Caching possível implementação futura

## 🐛 Troubleshooting

### Erro: "Connection refused" no banco de dados

Verifique se PostgreSQL está rodando:

```bash
# Linux/Mac
ps aux | grep postgres

# Ou verifique a porta
netstat -an | grep 5432
```

### Erro: "No migrations found"

Certifique-se de executar o comando na pasta correta e com as flags corretas:

```bash
cd src/Cnab
dotnet ef database update -p ../Cnab.Database -s .
```

### Erro: "File not found" ao fazer upload

Verifique as permissões da pasta `wwwroot` e o tamanho máximo de upload em `Program.cs`.

## 📞 Suporte

Para reportar problemas ou sugestões, abra uma issue no repositório.

## 📄 Licença

Este projeto é fornecido como está para propósitos educacionais e de avaliação.

## 👨‍💻 Autor

Desenvolvido como solução para desafio de programação - Vaga de Desenvolvedor.

---

**Última atualização**: Dezembro 2025
