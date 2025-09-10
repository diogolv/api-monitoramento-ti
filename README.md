# Mini-API de Monitoramento de Ativos de TI

API RESTful desenvolvida em C# com .NET para o cadastro e monitoramento simplificado do status de servidores de TI. Este projeto foi criado como parte do meu portfólio de desenvolvimento backend.

## 🚀 Tecnologias Utilizadas

* **Linguagem:** C#
* **Plataforma:** .NET 6 (ou superior)
* **Framework:** ASP.NET Core Web API
* **Acesso a Dados:** Entity Framework Core
* **Banco de Dados:** PostgreSQL
* **Documentação:** Swagger (OpenAPI)

---

## 📋 Funcionalidades (Endpoints)

A API possui os seguintes endpoints:

* `POST /api/servidores`: Cadastra um novo servidor.
* `GET /api/servidores`: Lista todos os servidores cadastrados.
* `GET /api/servidores/{id}`: Busca um servidor específico pelo seu ID.
* `PUT /api/servidores/{id}/status`: Atualiza o status de um servidor.

---

## ⚙️ Como Executar o Projeto Localmente

Siga os passos abaixo para rodar o projeto em seu ambiente de desenvolvimento.

**Pré-requisitos:**
* [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
* [PostgreSQL](https://www.postgresql.org/download/)

**Passos:**

1.  **Clone o repositório:**
    ```bash
    git clone https://URL_DO_SEU_REPOSITORIO_AQUI
    cd nome-do-repositorio
    ```

2.  **Configure a Connection String:**
    * Abra o arquivo `appsettings.json`.
    * Na seção `ConnectionStrings`, altere o `Password` para a senha do seu usuário do PostgreSQL.
    ```json
    "ConnectionStrings": {
        "DefaultConnection": "Host=localhost;Port=5432;Database=monitoramento_ti_db;Username=postgres;Password=SUA_SENHA_AQUI"
    }
    ```

3.  **Aplique as Migrations do Banco de Dados:**
    * Certifique-se de já ter criado um banco de dados vazio no PostgreSQL chamado `monitoramento_ti_db`.
    * Execute o comando abaixo no terminal:
    ```bash
    dotnet ef database update
    ```

4.  **Execute a Aplicação:**
    ```bash
    dotnet run
    ```

5.  **Acesse a Documentação do Swagger:**
    * Abra seu navegador e acesse a URL fornecida no terminal, seguida de `/swagger` (ex: `https://localhost:5177/swagger`).