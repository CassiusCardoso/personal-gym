# Explicando como funciona a referenciação de camadas no projeto
A arquitetura do projeto segue o padrão de Clean Architecture, que promove a separação de responsabilidades e facilita a manutenção do código. A estrutura do projeto é organizada em camadas distintas, cada uma com um propósito específico.

***
- Aplication -> Domain: A aplicação usa as entidades e interfaces
definidas na camada de domínio
- Infrastructure -> Application & Domain: A infraestrutura precisa do domínio para
saber o que persistir e da Application para implementar as interfaces (Como DbContext e EF Core)
-  Api -> Application & Infrastructure: A Api é o clampeador final. 
Ela usa a application para executar os Casos de Uso (Use Cases)
E usa a Infrastructure para configurar a injenção de dependência no Program.cs


***
## Camada de testes 

- Gym.Domain.Tests -> Gym.Domain: Testa as regras de negócio puras (ex: "idade mínima para treinar")
- Gym.Application.Tests -> Gym.Application: Testa o fluxo de lógica e se os serviços estão sendo chamados corretamente
- Gym.Infrastructure.Tests -> Gym.Infrastructure: Testa integrações reais, como queries
no banco de dados ou chamadas de APIs externas


