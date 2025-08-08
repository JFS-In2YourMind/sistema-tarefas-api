#  Sistema de Tarefas - API REST em .NET

Este projeto é uma API desenvolvida em .NET com o objetivo de gerenciar tarefas. Ele permite criar, listar, editar e excluir tarefas utilizando os métodos HTTP via Swagger ou outra ferramenta como Postman.

##  Tecnologias Utilizadas

- .NET 9 (preview)
- ASP.NET Core Web API
- Entity Framework Core (InMemory)
- Swagger (Swashbuckle)

##  Funcionalidades da API

- `GET /api/Tarefa` → Lista todas as tarefas
- `GET /api/Tarefa/{id}` → Busca uma tarefa por ID
- `POST /api/Tarefa` → Cria uma nova tarefa
- `PUT /api/Tarefa/{id}` → Atualiza uma tarefa existente
- `DELETE /api/Tarefa/{id}` → Exclui uma tarefa

##  Testes com Swagger

Após rodar o projeto, acesse:  
🔗 `http://localhost:5015/swagger/index.html`  
Lá é possível testar todos os endpoints de forma visual.

##  Banco de Dados

- Utilizado `InMemoryDatabase` apenas para fins de testes e aprendizado.
- Não é necessário configurar banco de dados local.

## Estrutura do Projeto

├── Controllers
│ └── TarefaController.cs
├── Models
│ └── Tarefa.cs
├── Context
│ └── ApplicationDbContext.cs
├── Program.cs

## Desenvolvedora

**Jaqueline Felix da Silva**  
Estudante de Análise e Desenvolvimento de Sistemas  
GitHub: [@JFS-In2YourMind](https://github.com/JFS-In2YourMind)

---

