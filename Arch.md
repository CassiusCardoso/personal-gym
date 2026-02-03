# Anotações sobre o projeto

***
Arquitetura é em Clean Architecture, visando separação de responsabilidades e facilidade de manutenção.
O projeto é dividido em camadas:

1. Src (source - código fonte)
   - Contém o código principal do projeto.
   - Subdividido em:
	 - Domain: Regras de negócio e entidades.
	 - Application: Casos de uso e lógica de aplicação.
	 - Infrastructure: Implementações específicas, como acesso a banco de dados, serviços externos, etc.
	 - (API) Presentation: Interface do usuário, APIs, etc.
2. Tests
   - Contém os testes automatizados para garantir a qualidade do código.
   - Subdividido em:
	 - Unit Tests: Testes unitários para componentes individuais.
	 - Integration Tests: Testes de integração para verificar a interação entre componentes.
	 - End-to-End Tests: Testes de ponta a ponta para simular o comportamento do usuário final.
	