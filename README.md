# 🚀 Rule Engine - High Performance Execution Engine (.NET 8)

Motor de regras dinâmico com foco em **alta performance, concorrência e escalabilidade**, construído com **.NET 8 + Clean Architecture**.

---

## 🎯 Objetivo

Criar um sistema capaz de:

* Definir regras dinamicamente (via JSON)
* Executar regras com baixa latência
* Escalar para alto volume de requisições
* Garantir segurança em ambientes concorrentes

---

## 🧠 Conceito Central

Ao invés de interpretar regras a cada execução (modelo tradicional), este projeto:

👉 **compila regras em delegates usando Expression Trees**

Isso transforma regras em código executável otimizado.

---

## ⚡ Arquitetura

```plaintext
RuleEngine
│
├── Domain          → Modelos e regras puras
├── Application     → Parsing, avaliação e cache
├── Infrastructure  → Persistência (extensível)
└── API             → Exposição HTTP
```

---

## 🔬 Design Interno

### 📌 Representação de regras

* Estrutura em árvore (Composite Pattern)
* Separação entre:

  * LeafCondition
  * CompositeCondition

---

### ⚙️ Pipeline de execução

```plaintext
Request → Channel → Workers paralelos → RuleEvaluator → Resultado
```

* Uso de `Channel<T>` para controle de fluxo
* Paralelismo com `Parallel.ForEachAsync`
* Backpressure configurável

---

### 🧠 Compilação de regras

Cada regra é convertida para:

```csharp
Func<EvaluationContext, bool>
```

Benefícios:

* Zero parsing em runtime
* Execução extremamente rápida
* Redução de uso de CPU

---

## 📊 Benchmark (Comparativo)

| Estratégia               | Tempo médio | Throughput |
| ------------------------ | ----------- | ---------- |
| Interpretação (baseline) | ~120 ms     | Baixo      |
| Regras compiladas        | ~15 ms      | Alto       |

📈 Ganho estimado: **~8x mais rápido**

---

## 🔒 Concorrência

* `ConcurrentDictionary` para cache
* `SemaphoreSlim` para evitar race condition
* Execução paralela segura
* Sem locks globais

---

## 📦 Exemplo de Regra

```json
{
  "condition": {
    "operator": "AND",
    "rules": [
      { "field": "order.amount", "operator": ">", "value": 1000 },
      { "field": "customer.type", "operator": "==", "value": "VIP" }
    ]
  },
  "action": {
    "type": "apply_discount",
    "value": true
  }
}
```

---

## 🚀 Como rodar

```bash
git clone https://github.com/seu-usuario/rule-engine.git
cd rule-engine
dotnet run --project RuleEngine.API
```

Swagger disponível em:

```
https://localhost:xxxx/swagger
```

---

## 🧪 Testes e Validação

Regras podem ser testadas isoladamente:

```csharp
var context = new EvaluationContext(data);
var result = evaluator.Evaluate(rule, context);
```

---

## 📈 Possíveis aplicações

* Motores antifraude
* Sistemas de crédito
* Pricing dinâmico
* Automação de decisões
* SaaS configuráveis

---

## 🧠 Decisões de Engenharia

| Decisão                  | Motivo                      |
| ------------------------ | --------------------------- |
| Expression Trees         | Performance                 |
| Channel<T>               | Controle de concorrência    |
| Clean Architecture       | Escalabilidade e manutenção |
| Cache com lock por chave | Evitar stampede             |

---

## 🚧 Roadmap

* [ ] Benchmark automatizado (BenchmarkDotNet)
* [ ] Métricas (OpenTelemetry)
* [ ] Persistência com banco
* [ ] Versionamento de regras
* [ ] UI para criação de regras

---

## 👨‍💻 Autor

Gabriel Saturi
