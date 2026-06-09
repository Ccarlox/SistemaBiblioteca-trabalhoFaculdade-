# Sistema de Biblioteca - Web API 📚

Este é um projeto de Web API desenvolvido em **.NET 8** utilizando **C#** e **Entity Framework Core** com banco de dados **SQLite**. O sistema foi construído do zero para gerenciar o fluxo de livros e empréstimos de uma biblioteca.

## 🚀 Tecnologias Utilizadas
* **C#** & **.NET 8** (Minimal APIs)
* **Entity Framework Core** (Abordagem Code-First)
* **SQLite** (Banco de dados em arquivo local)

## 🏗️ Estrutura do Projeto
* `Models/`: Contém as classes de domínio (`Livro.cs` e `Emprestimo.cs`).
* `Data/`: Contém o `BibliotecaDbContext.cs`, responsável pela ponte com o banco de dados.
* `Program.cs`: Arquivo principal onde as rotas (endpoints) e o banco de dados são configurados.

## 🛠️ Como rodar o projeto
1. Certifique-se de ter o .NET SDK instalado.
2. Execute as migrações para criar o banco de dados local:
   ```bash
   dotnet ef database update