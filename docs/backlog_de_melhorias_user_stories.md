# 📌 Backlog de Melhorias e User Stories — Controle Financeiro IA

Este documento registra melhorias identificadas durante os testes e o uso prático do sistema, estruturadas como **User Stories** para organização no Azure Boards e acompanhamento no repositório.

---

## US — Edição do Saldo Inicial e Data de Referência da Conta

**Como** usuário do sistema de controle financeiro,  
**Quero** visualizar a data de referência do saldo inicial e editá-lo (valor e data) por meio de um ícone de edição próximo ao saldo,  
**Para que** eu possa corrigir saldos iniciais lançados incorretamente ou impactados por alterações posteriores no extrato do dia, mantendo a precisão dos saldos acumulados e projetados.

### Critérios de Aceite
- Exibir a data de referência associada ao saldo inicial da conta/cartão.
- Disponibilizar um ícone de edição (lápis) próximo ao saldo inicial no painel da conta.
- Permitir alterar tanto o **valor** do saldo inicial quanto a **data a que ele se refere**.
- Persistir a alteração no backend e recalcular imediatamente os saldos acumulados linha a linha (`SaldoAposLancamento`), saldo atual e saldo projetado.
- Atualizar os indicadores consolidados no Dashboard ao retornar ou sincronizar os dados.

---

## US — Criação de Tipos de Lançamento na Hora com Orientação e Boas Práticas

**Como** usuário ao registrar um lançamento financeiro,  
**Quero** poder criar novos tipos de lançamento diretamente no fluxo de cadastro, guiado por exemplos práticos e um link de boas práticas,  
**Para que** eu possa atender necessidades legítimas sem criar tipos duplicados ou indiscriminados que prejudiquem a organização financeira.

### Critérios de Aceite
- Permitir a criação de um novo tipo de lançamento durante o fluxo de registro de lançamento.
- Exibir um componente de ajuda (`help`) com **exemplos claros** de uso de tipos de lançamento.
- Disponibilizar um **link para orientações/boas práticas** (ex.: documentação no projeto), explicando quando criar um novo tipo versus usar categorias, tags ou categorias neutras já existentes.
- Selecionar automaticamente o novo tipo recém-criado após a confirmação, sem perder os demais dados preenchidos no lançamento.

---

## Observações de Teste — US 270 (Drag-and-Drop no Extrato)

- **Cenário validado:** Reordenação via Drag-and-Drop testada com **2 lançamentos**, com comportamento adequado.
- **Próxima validação:** Executar bateria de testes com **mais lançamentos** no mesmo dia e movimentações entre **datas de compensação diferentes** para confirmar a persistência da `Ordem`, atualização de `DataCompensacao` e recálculo dos saldos acumulados antes de fechar a branch `feature/270-reordenacao-drag-and-drop`.