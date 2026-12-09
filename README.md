# Gerenciamento Escolar

Sistema desktop em **C# / Windows Forms** com banco **MySQL** para gerenciar alunos, professores e disciplinas, controlar matrículas e vínculos e emitir relatórios. Projeto final da disciplina de Linguagem de Programação II (IFMG - Campus São João Evangelista).

## Funcionalidades

- **Tela inicial** com visão geral (totais de alunos, professores e disciplinas) e acesso rápido.
- **Cadastros** de alunos, professores e disciplinas: incluir, consultar (com busca), editar e excluir, com os dados exibidos em `DataGridView`.
- **Matrículas e vínculos**: ao selecionar uma disciplina, mostra separadamente os alunos matriculados e os professores vinculados, com inclusão e remoção.
- **Relatórios**: alunos por disciplina, professores por disciplina e resumo das disciplinas (código, carga horária e totais), com filtro por disciplina, impressão (com pré-visualização) e exportação para CSV.
- **Validações**: campos obrigatórios, e-mail válido, data de nascimento não futura, carga horária inteira e não negativa, bloqueio de duplicidades e de exclusão de registros que ainda têm vínculos.
- **Persistência** em MySQL: nada fica apenas em memória.

## Tecnologias

- .NET 8 (Windows Forms)
- MySQL 8 + [MySqlConnector](https://mysqlconnector.net/)

## Estrutura

```
Data/       Acesso ao banco (Conexao, AlunoData, ProfessorData, DisciplinaData,
            RelacionamentoData, RelatorioData)
Models/     Classes de domínio (Aluno, Professor, Disciplina, MatriculaAluno,
            VinculoProfessor, ItemLista)
Forms/      Telas (FormBase com o menu de navegação, Inicio, Cadastros,
            Matriculas e Relatorios)
Database/   Script de criação do banco
```

## Como executar

### Pré-requisitos

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- MySQL Server em execução na porta 3306

### Passos

1. Clone o repositório:
   ```bash
   git clone <url-do-repositorio>
   cd <pasta-do-repositorio>
   ```
2. Crie o banco, as tabelas e o usuário da aplicação executando `Database/GerenciamentoEscolar.sql` no MySQL Workbench (ou pelo terminal: `mysql -u root -p < Database/GerenciamentoEscolar.sql`).
3. Confira a string de conexão em `Data/Conexao.cs`. Por padrão usa `localhost:3306`, banco `GerenciamentoEscolar`, usuário `app_gerenciamento` e senha `escolarlocal`.
4. Execute:
   ```bash
   dotnet run
   ```

Se a tela inicial mostrar a conexão em vermelho, confira se o MySQL está rodando, se o script foi executado e se as credenciais conferem.

> As credenciais acima servem apenas para o ambiente local de desenvolvimento e estão no código por simplicidade do trabalho acadêmico. Em um sistema real, use variáveis de ambiente ou um arquivo de configuração fora do repositório.

## Autores

- Carlos Henrique Lima
- *(nome do colega, se o trabalho for em dupla)*