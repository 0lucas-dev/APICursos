# APICursos — Versão 1 (lista em memória)

API REST em **ASP.NET Core (.NET 10)** para gerenciar um catálogo de **cursos** com as operações CRUD.

Nesta primeira versão **não há banco de dados**: os cursos ficam guardados em uma lista na memória da aplicação. Isso deixa o foco no que importa primeiro — rotas, verbos HTTP e códigos de status. A consequência: tudo que for cadastrado some quando a aplicação é reiniciada (ela sempre volta com os 3 cursos iniciais).

## Tecnologias

- **ASP.NET Core / .NET 10 (LTS)** — framework web
- **Swagger (Swashbuckle)** — documentação e página para testar a API

## Estrutura

```
APICursos/
├── Controllers/
│   └── CursosController.cs  # Endpoints da API + lista em memória
├── Models/
│   └── Curso.cs             # Modelo de dados
├── APICursos.http           # Requisições prontas para testar
└── Program.cs               # Configuração da aplicação
```

## Pré-requisitos

- .NET 10 SDK

## Como executar

```bash
cd APICursos
dotnet run
```

Depois acesse o Swagger em `http://localhost:5135/swagger`, ou use o arquivo `APICursos.http` no VS Code / Visual Studio.

## Endpoints

Base: `/api/Cursos`

| Método | Endpoint | Descrição | Respostas |
|--------|----------|-----------|-----------|
| GET | `/api/Cursos` | Lista todos os cursos | 200 |
| GET | `/api/Cursos/{id}` | Busca um curso pelo Id | 200, 404 |
| POST | `/api/Cursos` | Cadastra um curso | 201, 400 |
| PUT | `/api/Cursos/{id}` | Atualiza um curso | 204, 400, 404 |
| DELETE | `/api/Cursos/{id}` | Remove um curso | 204, 404 |

## Modelo

```json
{
  "id": 1,
  "titulo": "C# do Zero ao Avançado",
  "categoria": "Programação",
  "instrutor": "Ana Souza",
  "anoPublicacao": 2024,
  "concluido": true
}
```

- `id` (int) — gerado pela API no cadastro
- `titulo` (string) — obrigatório
- `categoria`, `instrutor` (string)
- `anoPublicacao` (int) — entre 2000 e 2100
- `concluido` (bool) — se o aluno já concluiu o curso

## Próxima versão

Na versão 2, a lista em memória será trocada por um banco de dados com Entity Framework Core — os endpoints continuam os mesmos.

## Adições: carga horária, relacionamento 1:N e DTOs

Tudo abaixo foi acrescentado depois do que já existia, sem mudar a ordem de nada acima.

### `cargaHoraria` no `Curso`

- `cargaHoraria` (int) — total de horas do curso, entre 1 e 500 (migration `AdicionaCargaHoraria`)

### Relacionamento 1:N — um `Curso` tem muitas `Aulas`

- `Aula` (Models): `Id`, `Titulo`, `DuracaoMinutos` e a chave estrangeira `CursoId`
- `AppDbContext.OnModelCreating`: `HasOne(Curso).WithMany(Aulas).HasForeignKey(CursoId)` com `Cascade` — apagar um curso apaga as aulas dele
- Migration `AdicionaAulas`: gera a tabela `Aulas`, com a FK `FK_Aulas_Cursos_CursoId` e o índice `IX_Aulas_CursoId`
- Mesmo caminho dos cursos: `AulasController` → `IAulaService`/`AulaService` → `IAulaRepository`/`AulaRepositoryEf` → `AppDbContext`

### DTOs (pasta `Dtos`)

- `AulaEntradaDto` — o que o cliente **manda**: só o `cursoId`, nunca o curso inteiro
- `AulaSaidaDto` — o que a API **devolve**: traz o `cursoTitulo`, sem o objeto `Curso` (evita o ciclo Curso → Aulas → Curso)

| Método | Endpoint | Descrição | Respostas |
|--------|----------|-----------|-----------|
| GET | `/api/Aulas` | Lista todas as aulas | 200 |
| GET | `/api/Cursos/{id}/aulas` | Lista as aulas de um curso | 200, 404 |
| GET | `/api/Aulas/{id}` | Busca uma aula pelo Id | 200, 404 |
| POST | `/api/Aulas` | Cadastra uma aula | 201, 400 |
| PUT | `/api/Aulas/{id}` | Atualiza uma aula | 204, 400, 404 |
| DELETE | `/api/Aulas/{id}` | Remove uma aula | 204, 404 |
