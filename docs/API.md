# Frota API - Referencia Completa

Base URL: `http://localhost:5018/api`

## Autenticação

A API usa **JWT Bearer Token**. Todas as rotas (exceto login e reset de senha) exigem autenticação.

### Obtendo um token

```http
POST /api/Auth/login
Content-Type: application/json

{
  "email": "admin@frota.com",
  "password": "Admin@Dev123!"
}
```

**Resposta 200:**
```json
{
  "accessToken": "eyJhbGciOi...",
  "refreshToken": "a1b2c3d4..."
}
```

### Usando o token

Inclua em todas as requisições:
```
Authorization: Bearer eyJhbGciOi...
```

### Renovando o token

```http
POST /api/Auth/refresh
Content-Type: application/json

{
  "accessToken": "token-expirado",
  "refreshToken": "refresh-token-ativo"
}
```

### Revogando tokens

```http
POST /api/Auth/revoke
Authorization: Bearer {token}
```

### Reset de senha

```http
POST /api/Auth/forgot-password
Content-Type: application/json

{ "email": "usuario@email.com" }
```

```http
POST /api/Auth/reset-password
Content-Type: application/json

{
  "email": "usuario@email.com",
  "code": "123456",
  "newPassword": "NovaSenha@123"
}
```

### Cadastrar usuario (Admin)

```http
POST /api/Auth/register
Authorization: Bearer {admin-token}
Content-Type: application/json

{
  "email": "operador@email.com",
  "password": "Senha@123!",
  "role": "Operador"
}
```

> Roles disponiveis: `Admin`, `Operador`

### Rate Limiting

Endpoints de auth tem limite de **10 requisicoes por minuto**. Demais endpoints tem limite de **100 requisicoes por minuto**. Ao exceder, retorna `429 Too Many Requests`.

---

## Veiculos

### Listar todos
```http
GET /api/Veiculos
Authorization: Bearer {token}
```
**Roles:** Admin, Operador

**Resposta 200:**
```json
[
  {
    "id": "guid",
    "marca": "Toyota",
    "modelo": "Corolla",
    "anoFabricacao": 2022,
    "placa": "ABC1D23",
    "combustivel": "Flex",
    "categoriaMinimaCNH": "B",
    "quilometragem": 15000,
    "status": "Ativo",
    "vencimentoIPVA": "2026-06-15",
    "vencimentoLicenciamento": "2026-06-15",
    "vencimentoSeguro": "2026-06-15",
    "createdAt": "2026-01-01T00:00:00",
    "updatedAt": "2026-01-01T00:00:00"
  }
]
```

### Buscar por ID
```http
GET /api/Veiculos/{id}
```
**Roles:** Admin, Operador

### Criar veiculo
```http
POST /api/Veiculos
Authorization: Bearer {admin-token}
Content-Type: application/json

{
  "marca": "Fiat",
  "modelo": "Strada",
  "anoFabricacao": 2024,
  "placa": "GHI7J89",
  "combustivel": "Flex",
  "categoriaMinimaCNH": "B"
}
```
**Roles:** Admin | **Resposta:** 201 Created

**Combustivel:** `Gasolina`, `Alcool`, `Diesel`, `Flex`, `Eletrico`
**CategoriaCNH:** `A`, `B`, `C`, `D`, `E`

### Atualizar veiculo
```http
PUT /api/Veiculos/{id}
Content-Type: application/json

{
  "marca": "Fiat",
  "modelo": "Strada Adventure",
  "anoFabricacao": 2024,
  "placa": "GHI7J89",
  "combustivel": "Flex",
  "categoriaMinimaCNH": "B"
}
```
**Roles:** Admin | **Resposta:** 204 No Content

### Atualizar documentos
```http
PUT /api/Veiculos/{id}/documentos
Content-Type: application/json

{
  "vencimentoIPVA": "2027-03-15",
  "vencimentoLicenciamento": "2027-05-20",
  "vencimentoSeguro": "2027-01-10"
}
```
**Roles:** Admin | **Resposta:** 204 No Content

### Desativar veiculo
```http
DELETE /api/Veiculos/{id}
```
**Roles:** Admin | **Resposta:** 204 No Content

---

## Motoristas

### Listar todos
```http
GET /api/Motoristas
```
**Roles:** Admin, Operador

**Resposta 200:**
```json
[
  {
    "id": "guid",
    "nome": "Joao Silva",
    "cnh": "12345678901",
    "telefone": "11999990001",
    "email": "joao@email.com",
    "validadeCNH": "2029-01-01",
    "categoriaCNH": "E",
    "status": "Ativo",
    "pontosAcumulados": 0
  }
]
```

### Buscar por ID
```http
GET /api/Motoristas/{id}
```

### Criar motorista
```http
POST /api/Motoristas
Content-Type: application/json

{
  "nome": "Carlos Pereira",
  "cnh": "11122233344",
  "telefone": "11988887777",
  "email": "carlos@email.com",
  "validadeCNH": "2028-06-15",
  "categoriaCNH": "D"
}
```
**Roles:** Admin | **Resposta:** 201 Created

### Atualizar motorista
```http
PUT /api/Motoristas/{id}
Content-Type: application/json

{
  "nome": "Carlos Pereira",
  "cnh": "11122233344",
  "telefone": "11988887777",
  "email": "carlos.novo@email.com",
  "validadeCNH": "2028-06-15",
  "categoriaCNH": "D"
}
```
**Roles:** Admin | **Resposta:** 204 No Content

### Desativar motorista
```http
DELETE /api/Motoristas/{id}
```
**Roles:** Admin | **Resposta:** 204 No Content

---

## Manutencoes

### Listar todas
```http
GET /api/Manutencoes
```
**Roles:** Admin, Operador

### Buscar por ID
```http
GET /api/Manutencoes/{id}
```

### Criar manutencao
```http
POST /api/Manutencoes
Content-Type: application/json

{
  "veiculoId": "guid-do-veiculo",
  "tipo": "Corretiva",
  "descricao": "Troca de pastilhas de freio",
  "custoEstimado": 450.00
}
```
**Roles:** Admin | **Resposta:** 201 Created

**Tipo:** `Preventiva`, `Corretiva`

### Finalizar manutencao
```http
POST /api/Manutencoes/{id}/finalizar
Content-Type: application/json

{
  "dataSaida": "2026-02-16",
  "custoFinal": 420.00
}
```
**Roles:** Admin | **Resposta:** 204 No Content

### Excluir manutencao
```http
DELETE /api/Manutencoes/{id}
```
**Roles:** Admin | **Resposta:** 204 No Content

---

## Abastecimentos

### Listar todos
```http
GET /api/Abastecimentos
```
**Roles:** Admin, Operador

### Buscar por ID
```http
GET /api/Abastecimentos/{id}
```

### Criar abastecimento
```http
POST /api/Abastecimentos
Content-Type: application/json

{
  "veiculoId": "guid-do-veiculo",
  "motoristaId": "guid-do-motorista",
  "litros": 45.5,
  "valorTotal": 280.00,
  "quilometragem": 15500,
  "posto": "Posto Shell Centro"
}
```
**Roles:** Admin | **Resposta:** 201 Created

### Excluir abastecimento
```http
DELETE /api/Abastecimentos/{id}
```
**Roles:** Admin | **Resposta:** 204 No Content

---

## Multas

### Listar todas
```http
GET /api/Multas
```
**Roles:** Admin, Operador

### Buscar por ID
```http
GET /api/Multas/{id}
```

### Por motorista
```http
GET /api/Multas/motorista/{motoristaId}
```

### Por veiculo
```http
GET /api/Multas/veiculo/{veiculoId}
```

### Criar multa
```http
POST /api/Multas
Content-Type: application/json

{
  "veiculoId": "guid-do-veiculo",
  "motoristaId": "guid-do-motorista",
  "dataOcorrencia": "2026-02-10",
  "descricao": "Excesso de velocidade - 20% acima",
  "local": "Av. Paulista, 1000",
  "valor": 293.47,
  "pontos": 5
}
```
**Roles:** Admin | **Resposta:** 201 Created

### Pagar multa
```http
POST /api/Multas/{id}/pagar
```
**Roles:** Admin | **Resposta:** 204 No Content

### Excluir multa
```http
DELETE /api/Multas/{id}
```
**Roles:** Admin | **Resposta:** 204 No Content

---

## Viagens

### Listar todas
```http
GET /api/Viagens
```
**Roles:** Admin, Operador

### Buscar por ID
```http
GET /api/Viagens/{id}
```

### Criar viagem
```http
POST /api/Viagens
Content-Type: application/json

{
  "veiculoId": "guid-do-veiculo",
  "motoristaId": "guid-do-motorista",
  "origem": "Sao Paulo, SP",
  "destino": "Campinas, SP",
  "kmInicial": 15000
}
```
**Roles:** Admin, Operador | **Resposta:** 201 Created

### Finalizar viagem
```http
POST /api/Viagens/{id}/finalizar
Content-Type: application/json

{
  "kmFinal": 15100,
  "observacoes": "Viagem sem intercorrencias"
}
```
**Roles:** Admin, Operador | **Resposta:** 204 No Content

### Cancelar viagem
```http
POST /api/Viagens/{id}/cancelar
```
**Roles:** Admin, Operador | **Resposta:** 204 No Content

### Excluir viagem
```http
DELETE /api/Viagens/{id}
```
**Roles:** Admin | **Resposta:** 204 No Content

---

## Pneus

### Listar todos
```http
GET /api/Pneus
```
**Roles:** Admin, Operador

### Buscar por ID
```http
GET /api/Pneus/{id}
```

### Por veiculo
```http
GET /api/Pneus/veiculo/{veiculoId}
```

### Em estoque
```http
GET /api/Pneus/estoque
```

### Criar pneu
```http
POST /api/Pneus
Content-Type: application/json

{
  "marca": "Pirelli",
  "modelo": "Cinturato P1",
  "tamanho": "195/55R15",
  "dot": "2025"
}
```
**Roles:** Admin | **Resposta:** 201 Created

### Instalar pneu em veiculo
```http
POST /api/Pneus/{id}/instalar
Content-Type: application/json

{
  "veiculoId": "guid-do-veiculo",
  "posicao": "Dianteiro Esquerdo",
  "quilometragemInstalacao": 15000
}
```
**Roles:** Admin, Operador | **Resposta:** 204 No Content

### Remover pneu (volta ao estoque)
```http
POST /api/Pneus/{id}/remover
```
**Roles:** Admin, Operador | **Resposta:** 204 No Content

### Descartar pneu
```http
POST /api/Pneus/{id}/descartar
```
**Roles:** Admin | **Resposta:** 204 No Content

### Rodizio de pneus
```http
POST /api/Pneus/veiculo/{veiculoId}/rodizio
Content-Type: application/json

{
  "trocas": [
    { "pneuId": "guid-pneu-1", "novaPosicao": "Traseiro Direito" },
    { "pneuId": "guid-pneu-2", "novaPosicao": "Dianteiro Esquerdo" }
  ]
}
```
**Roles:** Admin, Operador | **Resposta:** 204 No Content

### Excluir pneu
```http
DELETE /api/Pneus/{id}
```
**Roles:** Admin | **Resposta:** 204 No Content

---

## Agendamentos de Manutencao

### Listar todos
```http
GET /api/Agendamentos
```
**Roles:** Admin, Operador

### Buscar por ID
```http
GET /api/Agendamentos/{id}
```

### Listar vencidos
```http
GET /api/Agendamentos/vencidos
```
**Roles:** Admin, Operador

### Criar agendamento
```http
POST /api/Agendamentos
Content-Type: application/json

{
  "veiculoId": "guid-do-veiculo",
  "tipo": "Preventiva",
  "descricao": "Troca de oleo",
  "intervaloKm": 10000,
  "intervaloDias": 180,
  "quilometragemUltimaExecucao": 15000,
  "dataUltimaExecucao": "2026-01-15"
}
```
**Roles:** Admin | **Resposta:** 201 Created

### Atualizar agendamento
```http
PUT /api/Agendamentos/{id}
Content-Type: application/json

{
  "tipo": "Preventiva",
  "descricao": "Troca de oleo e filtro",
  "intervaloKm": 10000,
  "intervaloDias": 180
}
```
**Roles:** Admin | **Resposta:** 204 No Content

### Ativar agendamento
```http
POST /api/Agendamentos/{id}/ativar
```
**Roles:** Admin | **Resposta:** 204 No Content

### Desativar agendamento
```http
POST /api/Agendamentos/{id}/desativar
```
**Roles:** Admin | **Resposta:** 204 No Content

### Registrar execucao
```http
POST /api/Agendamentos/{id}/registrar-execucao
Content-Type: application/json

{
  "quilometragem": 25000,
  "observacao": "Troca realizada no km 25000"
}
```
**Roles:** Admin, Operador | **Resposta:** 204 No Content

### Excluir agendamento
```http
DELETE /api/Agendamentos/{id}
```
**Roles:** Admin | **Resposta:** 204 No Content

---

## Checklists

### Listar todos
```http
GET /api/Checklists
```
**Roles:** Admin, Operador

### Buscar por ID
```http
GET /api/Checklists/{id}
```

### Por veiculo
```http
GET /api/Checklists/veiculo/{veiculoId}
```

### Por viagem
```http
GET /api/Checklists/viagem/{viagemId}
```

### Criar checklist
```http
POST /api/Checklists
Content-Type: application/json

{
  "veiculoId": "guid-do-veiculo",
  "viagemId": "guid-da-viagem",
  "tipo": "Saida",
  "observacoes": "Veiculo em bom estado",
  "respostas": [
    { "item": "Pneus", "conforme": true, "observacao": "" },
    { "item": "Freios", "conforme": true, "observacao": "" },
    { "item": "Farois", "conforme": false, "observacao": "Farol direito com lampada queimada" }
  ]
}
```
**Roles:** Admin, Operador | **Resposta:** 201 Created

**Tipo:** `Saida`, `Retorno`

### Excluir checklist
```http
DELETE /api/Checklists/{id}
```
**Roles:** Admin | **Resposta:** 204 No Content

---

## Alertas

### Listar pendentes (nao lidos)
```http
GET /api/Alertas
```
**Roles:** Admin, Operador

### Listar todos
```http
GET /api/Alertas/todos
```
**Roles:** Admin, Operador

### Por veiculo
```http
GET /api/Alertas/veiculo/{veiculoId}
```

### Por motorista
```http
GET /api/Alertas/motorista/{motoristaId}
```

### Marcar como lido
```http
POST /api/Alertas/{id}/lido
```
**Roles:** Admin, Operador | **Resposta:** 204 No Content

### Marcar todos como lidos
```http
POST /api/Alertas/marcar-todos-lidos
```
**Roles:** Admin, Operador | **Resposta:** 204 No Content

**Resposta de alerta:**
```json
{
  "id": "guid",
  "veiculoId": "guid",
  "motoristaId": null,
  "tipo": "DocumentoVencendo",
  "gravidade": "Atencao",
  "mensagem": "IPVA do veiculo ABC1D23 vence em 25 dias",
  "lido": false,
  "notificadoEm": "2026-02-16T08:00:00",
  "createdAt": "2026-02-16T08:00:00"
}
```

**Tipos:** `DocumentoVencendo`, `ManutencaoVencida`, `PneuDesgastado`, `CNHVencendo`
**Gravidades:** `Info`, `Atencao`, `Critico`

### SignalR (Tempo Real)

Conectar ao hub:
```
URL: /hubs/alertas
Transporte: WebSocket
Autenticacao: ?access_token={jwt}
```

O servidor envia evento `ReceberAlerta` com o objeto `AlertaResponseDto` quando um novo alerta e criado.

---

## Relatorios

### Custos por veiculo
```http
GET /api/Relatorios/custos-por-veiculo?dataInicio=2026-01-01&dataFim=2026-12-31
```
**Roles:** Admin, Operador

### Consumo medio
```http
GET /api/Relatorios/consumo-medio
```

### Multas por periodo
```http
GET /api/Relatorios/multas-por-periodo?dataInicio=2026-01-01&dataFim=2026-12-31
```

### Documentos vencendo
```http
GET /api/Relatorios/documentos-vencendo
```

### Resumo da frota
```http
GET /api/Relatorios/resumo-frota
```

**Resposta resumo:**
```json
{
  "totalVeiculos": 10,
  "veiculosAtivos": 8,
  "veiculosEmManutencao": 1,
  "veiculosDesativados": 1,
  "totalMotoristas": 5,
  "motoristasAtivos": 4,
  "motoristasInativos": 1,
  "viagensAtivas": 2,
  "manutencoesAtivas": 1
}
```

---

## Custos

### Custo detalhado por veiculo
```http
GET /api/Custos/veiculo/{id}?dataInicio=2026-01-01&dataFim=2026-12-31
```
**Roles:** Admin, Operador

**Resposta:**
```json
{
  "veiculoId": "guid",
  "placa": "ABC1D23",
  "modelo": "Corolla",
  "totalAbastecimentos": 2500.00,
  "totalManutencoes": 1200.00,
  "totalMultas": 293.47,
  "custoTotal": 3993.47,
  "detalhamento": [
    {
      "descricao": "Abastecimento - 45L",
      "data": "2026-02-01",
      "valor": 280.00,
      "categoria": "Abastecimento"
    }
  ]
}
```

### Custo total da frota
```http
GET /api/Custos/frota?dataInicio=2026-01-01&dataFim=2026-12-31
```

### Comparativo entre veiculos
```http
GET /api/Custos/comparativo?dataInicio=2026-01-01&dataFim=2026-12-31
```

---

## Exportacao

Todos os endpoints retornam download de arquivo.

### Excel (.xlsx)

| Endpoint | Descricao |
|----------|-----------|
| `GET /api/Export/custos-por-veiculo/excel?dataInicio&dataFim` | Custos por veiculo |
| `GET /api/Export/consumo-medio/excel` | Consumo medio |
| `GET /api/Export/multas-por-periodo/excel?dataInicio&dataFim` | Multas por periodo |
| `GET /api/Export/documentos-vencendo/excel` | Documentos vencendo |
| `GET /api/Export/resumo-frota/excel` | Resumo da frota |
| `GET /api/Export/custo-veiculo/{veiculoId}/excel?dataInicio&dataFim` | Custo detalhado |
| `GET /api/Export/comparativo/excel?dataInicio&dataFim` | Comparativo |

**Roles:** Admin, Operador

### PDF

| Endpoint | Descricao |
|----------|-----------|
| `GET /api/Export/resumo-frota/pdf` | Resumo da frota |
| `GET /api/Export/custo-veiculo/{veiculoId}/pdf?dataInicio&dataFim` | Custo detalhado |
| `GET /api/Export/consumo-medio/pdf` | Consumo medio |
| `GET /api/Export/multas-por-periodo/pdf?dataInicio&dataFim` | Multas por periodo |

**Roles:** Admin, Operador

---

## Importacao

Todos os endpoints aceitam `multipart/form-data` com campo `arquivo` (.xlsx ou .csv).

### Validar antes de importar

```http
POST /api/Import/veiculos/validar
Content-Type: multipart/form-data

arquivo: planilha.xlsx
```
**Roles:** Admin

**Resposta:**
```json
{
  "totalLinhas": 10,
  "validas": 8,
  "importadas": 0,
  "erros": [
    { "linha": 3, "campo": "Placa", "erro": "Placa deve estar no formato Mercosul (ABC1D23)" },
    { "linha": 7, "campo": "AnoFabricacao", "erro": "Ano invalido (1950 a atual+1)" }
  ]
}
```

### Importar

```http
POST /api/Import/veiculos
Content-Type: multipart/form-data

arquivo: planilha.xlsx
```

> Importacao so ocorre se **todas** as linhas forem validas.

### Endpoints disponiveis

| Validar | Importar | Descricao |
|---------|----------|-----------|
| `POST /api/Import/veiculos/validar` | `POST /api/Import/veiculos` | Veiculos |
| `POST /api/Import/motoristas/validar` | `POST /api/Import/motoristas` | Motoristas |
| `POST /api/Import/multas/validar` | `POST /api/Import/multas` | Multas |

### Formato da planilha

**Veiculos** — colunas obrigatorias:

| Coluna | Regras |
|--------|--------|
| Marca | Obrigatorio |
| Modelo | Obrigatorio |
| AnoFabricacao | 1950 a ano atual + 1 |
| Placa | Formato Mercosul: ABC1D23 |
| Combustivel | Gasolina, Alcool, Diesel, Flex, Eletrico |
| CategoriaCNH | A, B, C, D, E (opcional, padrao B) |

**Motoristas** — colunas obrigatorias:

| Coluna | Regras |
|--------|--------|
| Nome | Obrigatorio |
| CNH | 11 digitos |
| Telefone | 10 ou 11 digitos |
| Email | Email valido |
| ValidadeCNH | dd/MM/yyyy ou yyyy-MM-dd |
| CategoriaCNH | A, B, C, D, E (opcional, padrao B) |

**Multas** — colunas obrigatorias:

| Coluna | Regras |
|--------|--------|
| VeiculoId | GUID valido |
| MotoristaId | GUID valido |
| DataOcorrencia | dd/MM/yyyy ou yyyy-MM-dd, nao pode ser futura |
| Descricao | Minimo 5 caracteres |
| Local | Obrigatorio |
| Valor | Maior que zero |
| Pontos | 0 a 7 |

> CSV aceita separador `;` ou `,`. A primeira linha deve conter os nomes das colunas.

---

## Codigos de Erro

| Codigo | Significado |
|--------|-------------|
| 200 | Sucesso |
| 201 | Criado com sucesso |
| 204 | Operacao realizada (sem conteudo) |
| 400 | Dados invalidos ou regra de negocio violada |
| 401 | Nao autenticado (token ausente ou expirado) |
| 403 | Sem permissao (role insuficiente) |
| 404 | Recurso nao encontrado |
| 429 | Rate limit excedido |
| 500 | Erro interno do servidor |

Erros de dominio (400) retornam:
```json
{
  "message": "Descricao do erro de validacao"
}
```
