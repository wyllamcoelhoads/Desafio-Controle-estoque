# Sistema de Controle de Estoque (WMS Lite)

Este projeto é uma aplicação **Windows Forms (C#)** desenvolvida para gerenciar o fluxo de entrada e saída de mercadorias, focando na integridade dos dados, rastreabilidade de movimentações e atualização de interface em tempo real.

## 🎯 O Desafio
O objetivo foi implementar um sistema de gerenciamento de estoque baseado em um JSON pré-existente, atendendo aos seguintes requisitos de negócio:
1.  **Movimentação:** Permitir entrada e saída de produtos.
2.  **Identificação Única:** Cada movimentação deve gerar um ID único (GUID).
3.  **Justificativa:** Obrigatóriedade de uma descrição/motivo para a movimentação.
4.  **Feedback Imediato:** Retornar e exibir a quantidade final do estoque após a operação.

## 🚀 Tecnologias e Arquitetura
O projeto foi construído utilizando as melhores práticas do ecossistema .NET atual:

-   **Linguagem:** C# (.NET 8.0)
-   **Interface:** Windows Forms (WinForms)
-   **Manipulação de Dados:** `System.Text.Json` para parsing.
-   **Data Binding Avançado:** Uso de `BindingSource` para sincronização bidirecional entre a lógica de negócios e a UI (Grids e ComboBoxes), eliminando a necessidade de atualizações manuais repetitivas na interface.
-   **Enums:** Tipagem forte para tipos de movimentação (Entrada/Saída), evitando "magic strings".

## 🛠️ Funcionalidades Implementadas

### 1. Rastreabilidade com GUID
Diferente de sistemas que usam inteiros sequenciais, utilizei `Guid.NewGuid()` para gerar identificadores universais para cada transação, garantindo que cada movimentação seja única e auditável.

### 2. Validação de Regras de Negócio (Estoque Negativo)
O sistema possui uma camada de proteção que impede a saída de mercadorias caso a quantidade solicitada seja maior que o saldo atual.
> *Exceção tratada: "Estoque insuficiente! Saldo atual: X"*

### 3. Interface Reativa
Ao registrar uma movimentação:
-   O saldo do produto é atualizado imediatamente na memória.
-   A Grid de "Produtos" reflete o novo saldo automaticamente.
-   A Grid de "Histórico" recebe a nova linha de log.

### 4. UX (Experiência do Usuário)
-   O seletor de produtos exibe o nome concatenado com o saldo atual (ex: *"Caneta Azul (Saldo: 150)"*), facilitando a decisão do usuário antes de realizar a operação.

## 📦 Como Executar

### Pré-requisitos
-   Visual Studio 2022 ou superior.
-   .NET SDK 8.0 instalado.

### Passos
1.  Clone este repositório.
2.  Abra o arquivo `ControleEstoque.sln` no Visual Studio.
3.  Pressione `F5` para compilar e executar.

---
**Nota:** Este projeto foca em demonstrar conhecimentos em manipulação de coleções em memória, LINQ, e estruturação de classes (Separation of Concerns).