# Domínio Financeiro

Projeto de estudo focado na consolidação de conceitos de Programação Orientada a Objetos (POO) aplicados a um domínio bancário simples.

## 🎯 Objetivo

Fortalecer fundamentos antes de avançar para ASP.NET e APIs, aplicando:

- Encapsulamento
- Abstração
- Responsabilidade Única (SRP)
- Invariáveis de domínio
- Injeção de Dependência manual
- Polimorfismo via interface

---

## 🧱 Estrutura do Projeto

- `ContaBancaria` → Entidade de domínio responsável por regras financeiras.
- `Operacao` → Representa um evento ocorrido na conta.
- `TipoOperacao` → Enum que classifica operações.
- `Banco` → Camada de aplicação responsável por orquestrar contas.
- `IRelogio` → Abstração de tempo.
- `RelogioSistema` → Implementação concreta do relógio.

---

## 📌 Conceitos Aplicados

### Encapsulamento
- `_saldo` e `_operacoes` privados
- Alterações apenas via métodos controlados

### Abstração
- Uso de `IRelogio` para desacoplar o domínio do `DateTime.Now`

### Injeção de Dependência Manual
- `Banco` recebe `IRelogio`
- `ContaBancaria` depende de abstração

### Separação de Responsabilidades
- Domínio não conhece infraestrutura
- Banco não contém regra financeira

---

## 🚀 Roadmap de Evolução

### ✔ Dia 1
- Implementação básica da ContaBancaria
- Validações de saldo

### ✔ Dia 2
- Histórico de operações
- Transferências com consistência

### ✔ Dia 3
- Camada `Banco`
- Refatoração de registro de operações
- Uso de operador `??`

### ✔ Dia 4
- Abstração de tempo com `IRelogio`
- Preparação para testes determinísticos

### 🔜 Próximos Passos
- Implementar `RelogioFalso`
- Regra: limite de 3 saques por dia
- Testes unitários
- Evolução para API ASP.NET

---

## 🧠 Observação

Este projeto prioriza entendimento do domínio antes da ferramenta (framework).  
A API será construída apenas após consolidação dos fundamentos.