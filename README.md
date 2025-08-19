# GestaoMotos - Sistema de Gerenciamento de Motos e Locações

Sistema completo para gerenciamento de motos, entregadores e locações, desenvolvido em .NET 8 com PostgreSQL, Kafka e Docker.

## 🚀 Tecnologias Utilizadas

- **.NET 8** - Framework principal
- **ASP.NET Core Web API** - API RESTful
- **Entity Framework Core** - ORM para acesso a dados
- **PostgreSQL** - Banco de dados relacional
- **Apache Kafka** - Sistema de mensageria
- **Docker & Docker Compose** - Containerização
- **Swagger/OpenAPI** - Documentação da API

## 📋 Funcionalidades

### Gerenciamento de Motos
- ✅ Cadastrar nova moto
- ✅ Consultar motos existentes (com filtro por placa)
- ✅ Consultar moto por ID
- ✅ Modificar placa de uma moto
- ✅ Remover moto (apenas se não tiver locações)
- ✅ Evento Kafka quando moto é cadastrada
- ✅ Notificação automática para motos do ano 2024

### Gerenciamento de Entregadores
- ✅ Cadastrar entregador
- ✅ Upload de foto da CNH (formatos PNG/BMP)
- ✅ Validação de CNPJ único
- ✅ Validação de número da CNH único
- ✅ Tipos de CNH suportados: A, B, A+B

### Sistema de Locações
- ✅ Alugar moto (apenas entregadores com CNH tipo A)
- ✅ Consultar locação por ID
- ✅ Informar data de devolução
- ✅ Cálculo automático de valores e multas
- ✅ Planos disponíveis: 7, 15, 30, 45, 50 dias
- ✅ Multas por devolução antecipada
- ✅ Taxa adicional por devolução tardia

## 🏗️ Arquitetura do Projeto

```
GestaoMotos/
├── GestaoMotos.Api/              # Camada de apresentação (Controllers, DTOs)
├── GestaoMotos.Application/      # Camada de aplicação (Services, Use Cases)
├── GestaoMotos.Domain/           # Camada de domínio (Entities, Enums)
├── GestaoMotos.Infrastructure/   # Camada de infraestrutura (Data, Kafka)
├── docker-compose.yml            # Orquestração dos containers
├── Dockerfile                    # Imagem da aplicação
└── README.md                     # Documentação
```

## 🐳 Executando com Docker

### Pré-requisitos
- Docker
- Docker Compose

### Passos para execução

1. **Clone o repositório**
```bash
git clone <repository-url>
cd GestaoMotos
```

2. **Execute o ambiente completo**
```bash
docker-compose up -d
```

Este comando irá inicializar:
- **PostgreSQL** na porta 5432
- **Kafka** na porta 9092
- **Zookeeper** na porta 2181
- **API .NET** na porta 8080

3. **Acesse a documentação da API**
```
http://localhost:8080/swagger
```

### Parando os serviços
```bash
docker-compose down
```

## 📊 Planos de Locação

| Plano | Dias | Valor Diário |
|-------|------|--------------|
| 7     | 7    | R$ 30,00     |
| 15    | 15   | R$ 28,00     |
| 30    | 30   | R$ 22,00     |
| 45    | 45   | R$ 20,00     |
| 50    | 50   | R$ 18,00     |

### Regras de Multa

**Devolução Antecipada:**
- Plano 7 dias: 20% sobre diárias não utilizadas
- Plano 15 dias: 40% sobre diárias não utilizadas
- Outros planos: 20% sobre diárias não utilizadas

**Devolução Tardia:**
- R$ 50,00 por dia adicional

## 🔧 Configuração Local (Desenvolvimento)

### Pré-requisitos
- .NET 8 SDK
- PostgreSQL
- Apache Kafka

### Configuração do Banco de Dados
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=gestao_motos;Username=postgres;Password=postgres123"
  }
}
```

### Configuração do Kafka
```json
{
  "Kafka": {
    "BootstrapServers": "localhost:9092",
    "GroupId": "gestao-motos-consumer",
    "TopicName": "moto-cadastrada"
  }
}
```

### Executando localmente
```bash
dotnet restore
dotnet build
dotnet run --project GestaoMotos.Api
```

## 📝 Exemplos de Uso da API

### Cadastrar Moto
```http
POST /motos
Content-Type: application/json

{
  "identificador": "moto001",
  "ano": 2024,
  "modelo": "Moto 1",
  "placa": "ABC-1234"
}
```

### Cadastrar Entregador
```http
POST /entregadores
Content-Type: application/json

{
  "identificador": "entregador001",
  "nome": "João Silva",
  "cnpj": "12345678901234",
  "data_nascimento": "1990-01-01T00:00:00Z",
  "numero_cnh": "12345678900",
  "tipo_cnh": "A",
  "imagem_cnh": "base64string"
}
```

### Alugar Moto
```http
POST /locacao
Content-Type: application/json

{
  "entregador_id": "entregador001",
  "moto_id": "moto001",
  "data_inicio": "2024-01-02T00:00:00Z",
  "data_termino": "2024-01-08T23:59:59Z",
  "data_previsao_termino": "2024-01-08T23:59:59Z",
  "plano": 7
}
```

## 🔍 Monitoramento e Logs

### Kafka Consumer
O sistema monitora automaticamente eventos de motos cadastradas e gera notificações para motos do ano 2024.

### Logs da Aplicação
Os logs são exibidos no console da aplicação e incluem:
- Eventos Kafka publicados/consumidos
- Erros de validação
- Operações de banco de dados

## 🧪 Testes

### Testando Endpoints
Use o Swagger UI em `http://localhost:8080/swagger` para testar todos os endpoints interativamente.

### Validação de Regras de Negócio
- Placa única para motos
- CNPJ e CNH únicos para entregadores
- Apenas CNH tipo A pode alugar motos
- Cálculos corretos de multas e valores

## 🚨 Tratamento de Erros

A API retorna respostas padronizadas para erros:

```json
{
  "mensagem": "Dados inválidos"
}
```

### Códigos de Status HTTP
- `200` - Sucesso
- `201` - Criado com sucesso
- `400` - Dados inválidos
- `404` - Recurso não encontrado

## 📁 Estrutura de Arquivos

### Uploads
Imagens da CNH são armazenadas em:
```
/app/uploads/cnh/
```

### Banco de Dados
Tabelas criadas automaticamente:
- `Motos`
- `Entregadores`
- `Locacoes`
- `Notificacoes`

## 🔒 Segurança

- Validação rigorosa de entrada
- Sanitização de dados
- Validação de formatos de arquivo
- Prevenção de duplicatas

## 🤝 Contribuição

1. Fork o projeto
2. Crie uma branch para sua feature
3. Commit suas mudanças
4. Push para a branch
5. Abra um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo LICENSE para mais detalhes.

---

**Desenvolvido com ❤️ usando .NET 8**

