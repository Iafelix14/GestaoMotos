# Exemplos de Uso da API GestaoMotos

Este arquivo contém exemplos práticos de como usar todos os endpoints da API.

## 🏍️ Endpoints de Motos

### 1. Cadastrar Moto
```http
POST http://localhost:8080/motos
Content-Type: application/json

{
  "identificador": "moto001",
  "ano": 2024,
  "modelo": "Moto 1",
  "placa": "ABC-1234"
}
```

### 2. Listar Todas as Motos
```http
GET http://localhost:8080/motos
```

### 3. Filtrar Moto por Placa
```http
GET http://localhost:8080/motos?placa=ABC-1234
```

### 4. Consultar Moto por ID
```http
GET http://localhost:8080/motos/moto001
```

### 5. Modificar Placa da Moto
```http
PUT http://localhost:8080/motos/moto001/placa
Content-Type: application/json

{
  "placa": "XYZ-9876"
}
```

### 6. Remover Moto
```http
DELETE http://localhost:8080/motos/moto001
```

## 👤 Endpoints de Entregadores

### 1. Cadastrar Entregador
```http
POST http://localhost:8080/entregadores
Content-Type: application/json

{
  "identificador": "entregador001",
  "nome": "João Silva",
  "cnpj": "12345678901234",
  "data_nascimento": "1990-01-01T00:00:00Z",
  "numero_cnh": "12345678900",
  "tipo_cnh": "A",
  "imagem_cnh": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8/5+hHgAHggJ/PchI7wAAAABJRU5ErkJggg=="
}
```

### 2. Upload de Foto da CNH
```http
POST http://localhost:8080/entregadores/entregador001/cnh
Content-Type: application/json

{
  "imagem_cnh": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8/5+hHgAHggJ/PchI7wAAAABJRU5ErkJggg=="
}
```

## 🚗 Endpoints de Locação

### 1. Alugar Moto
```http
POST http://localhost:8080/locacao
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

### 2. Consultar Locação
```http
GET http://localhost:8080/locacao/{id_da_locacao}
```

### 3. Informar Devolução
```http
PUT http://localhost:8080/locacao/{id_da_locacao}/devolucao
Content-Type: application/json

{
  "data_devolucao": "2024-01-07T18:00:00Z"
}
```

## 📋 Cenários de Teste Completos

### Cenário 1: Fluxo Completo de Locação

1. **Cadastrar Moto do Ano 2024** (gerará notificação via Kafka)
```http
POST http://localhost:8080/motos
Content-Type: application/json

{
  "identificador": "moto2024",
  "ano": 2024,
  "modelo": "Moto 2",
  "placa": "DEF-5678"
}
```

2. **Cadastrar Entregador com CNH Tipo A**
```http
POST http://localhost:8080/entregadores
Content-Type: application/json

{
  "identificador": "entregador2024",
  "nome": "Maria Santos",
  "cnpj": "98765432101234",
  "data_nascimento": "1985-05-15T00:00:00Z",
  "numero_cnh": "98765432100",
  "tipo_cnh": "A"
}
```

3. **Alugar Moto por 7 Dias**
```http
POST http://localhost:8080/locacao
Content-Type: application/json

{
  "entregador_id": "entregador2024",
  "moto_id": "moto2024",
  "data_inicio": "2024-01-02T00:00:00Z",
  "data_termino": "2024-01-08T23:59:59Z",
  "data_previsao_termino": "2024-01-08T23:59:59Z",
  "plano": 7
}
```

4. **Devolver Antecipadamente** (com multa de 20%)
```http
PUT http://localhost:8080/locacao/{id_locacao}/devolucao
Content-Type: application/json

{
  "data_devolucao": "2024-01-05T18:00:00Z"
}
```

### Cenário 2: Teste de Validações

1. **Tentar Cadastrar Moto com Placa Duplicada**
```http
POST http://localhost:8080/motos
Content-Type: application/json

{
  "identificador": "moto002",
  "ano": 2023,
  "modelo": "Moto 3",
  "placa": "ABC-1234"
}
```
*Resultado esperado: 400 - Dados inválidos*

2. **Tentar Alugar com Entregador CNH Tipo B**
```http
POST http://localhost:8080/entregadores
Content-Type: application/json

{
  "identificador": "entregador_b",
  "nome": "Pedro Costa",
  "cnpj": "11111111111111",
  "data_nascimento": "1992-03-10T00:00:00Z",
  "numero_cnh": "11111111111",
  "tipo_cnh": "B"
}
```

```http
POST http://localhost:8080/locacao
Content-Type: application/json

{
  "entregador_id": "entregador_b",
  "moto_id": "moto001",
  "data_inicio": "2024-01-02T00:00:00Z",
  "data_termino": "2024-01-08T23:59:59Z",
  "data_previsao_termino": "2024-01-08T23:59:59Z",
  "plano": 7
}
```
*Resultado esperado: 400 - Dados inválidos*

## 💰 Cálculos de Valores

### Exemplo 1: Devolução no Prazo
- Plano: 7 dias
- Valor diário: R$ 30,00
- Total: R$ 210,00

### Exemplo 2: Devolução Antecipada (Plano 7 dias)
- Dias utilizados: 4
- Dias não utilizados: 3
- Valor dias utilizados: R$ 120,00
- Multa (20% sobre dias não utilizados): R$ 18,00
- Total: R$ 138,00

### Exemplo 3: Devolução Tardia
- Plano: 7 dias (R$ 210,00)
- Dias adicionais: 2
- Taxa adicional: R$ 100,00 (2 × R$ 50,00)
- Total: R$ 310,00

## 🔍 Verificando Notificações Kafka

Para verificar se as notificações estão sendo geradas para motos do ano 2024, consulte os logs da aplicação ou verifique a tabela `Notificacoes` no banco de dados.

## 📝 Notas Importantes

1. **Formatos de Data**: Use sempre o formato ISO 8601 (YYYY-MM-DDTHH:mm:ssZ)
2. **Imagens CNH**: Devem ser em formato PNG ou BMP, codificadas em base64
3. **Planos Válidos**: 7, 15, 30, 45, 50 dias
4. **CNH para Locação**: Apenas tipos A ou A+B podem alugar motos
5. **Data de Início**: Sempre deve ser o dia seguinte à criação da locação

