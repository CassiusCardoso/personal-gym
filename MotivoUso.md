# Por que essa organização é boa?

***
Ela oferece uma vasta gama de benefícios, tais como:
- Independência de Frameworks: Se você quiser trocar o Banco de Dados (Infrastructure), o seu Domínio e sua Application nem ficam sabendo.

- Testabilidade: Como o Domínio não referencia ninguém, você consegue testá-lo sem precisar de banco de dados ou servidores ligados.

- Facilidade de Manutenção: Se um teste falha no Gym.Domain.Tests, você sabe que o erro está na regra de negócio, não no banco ou no controlador.