# xUnit e TDD

***
A tecnologia xUnit é uma ferramenta. A mentalidade que precisa é de Isolamento e Comportamento

* Pense em comportamento, não em propriedade: Não teste se "o Nome é uma string". Teste se "o Sistema impede a criação de um cliente com nome vazio".
* O Ciclo Vermelho-Verde-Refatora:
1. Red: Escreva um teste que falha. (ou nem compila) para uma regra que ainda não existe.
2. Green: Implemente o código mínimo necessário para fazer o teste passar.
3. Refactor: Melhore o código, mantendo os testes passando.

* Fact vs Theory:
[Fact]: Usar para testes que são sempre verdadeiros (ex: "CPF inválido deve lançar exceção").
[Theory]: Usar para testar vários cenários com o mesmo método usando [InlineData]
(ex: testar vários formatos de e-maisl inválidos de uma vez).