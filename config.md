### Esse arquivo contém as informações do projeto

1. Camadas da aplicação (src)
- Gym.Domain: As entidades e as regras de negócio
- Gym.Application: A lógica (casos de uso) e os DTOs
- Gym.Infrastructure: Implementação de banco de dados
- Gym.API: a interface web (ponto de entrada)

2. Camada de testes 
- Gym.Application.Tests: Testes para as regras das entidades
- Gym.Application.Tests: Para validar os fluxos de casos de uso
- Gym.Infrastructure.Tests: Testes para o que depende do banco de dados