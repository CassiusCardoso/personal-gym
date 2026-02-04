# Entidades de domínio para o sistema de academia

*** 
- Client:
Fields:
Id (Guid): Identificador único do aluno.
Nome (string): Nome completo do aluno.
MatriculaAluno (string): Número de matrícula do aluno.
DataNascimento (int): Idade do aluno.
Email (string): Endereço de e-mail do aluno.

- Professor:
Fields:
Id (Guid): Identificador único do professor.
Nome (string): Nome completo do professor.
Especialidade (string): Área de especialização do professor.
Telefone (string): Número de telefone do professor.
MatriculaProfessor (string): Número de matrícula do professor.
DataContratacao (DateTime): Data de contratação do professor.
DataNascimento (int): Idade do professor

- PlanoTreino:
Id (Guid): Identificador único do treino.
AlunoId (Guid): Identificador do aluno associado ao treino.
ProfessorId (Guid): Identificador do professor associado ao treino.
DataInicio (DateTime): Data de início do treino.
DataFim (DateTime): Data de término do treino.
Descricao (string): Descrição do treino.
Status (string): Status atual do treino (ativo, concluído, cancelado).

- Mensalidade:
Id (Guid): Identificador único da mensalidade.
AlunoId (Guid): Identificador do aluno associado à mensalidade.
Valor (decimal): Valor da mensalidade.
DataVencimento (DateTime): Data de vencimento da mensalidade.
StatusPagamento (string): Status do pagamento (pago, pendente, atrasado).
DataPagamento (DateTime?): Data em que a mensalidade foi paga (pode ser nula se não paga).
TipoPagamento (string): Método de pagamento utilizado (cartão, boleto, transferência).
Desconto (decimal?): Valor do desconto aplicado (pode ser nulo se não houver desconto).
 
- Avaliação:
Id (Guid): Identificador único da avaliação física.
- AlunoId (Guid): Identificador do aluno associado à avaliação.
- ProfessorId (Guid): Identificador do professor que realizou a avaliação.
- DataAvaliação (DateTime): Data em que a avaliação foi realizada.
- Peso (decimal): Peso do aluno na data da avaliação.
- Altura (decimal): Altura do aluno na data da avaliação.
- GorduraCorporal (decimal): Percentual de gordura corporal do aluno.
- Observações (string): Observações adicionais feitas pelo professor durante a avaliação.
- PlanoTreino (PlanoTreino): Plano de treino recomendado com base na avaliação.

***

## Value Objects
É uma boa prática para deixar o domínio mais expressivo e evitar erros comuns relacionados a tipos primitivos.
Faz sentido ter VO em conceitos que precisam de regras de validação próprias ou que são compostos por mais de um avlor