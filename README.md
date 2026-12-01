# 🍔 Lanchonete Dois Irmãos — Sistema de Gestão

Sistema web completo para gerenciamento de produtos e usuários da **Lanchonete Dois Irmãos**, desenvolvido com **ASP.NET Core Web API (.NET 10)**, **MySQL**, **Autenticação JWT** e interface responsiva em **Bootstrap 5** servida diretamente pela aplicação.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-005C84?style=for-the-badge&logo=mysql&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-Auth-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)

---

## ✨ Funcionalidades

### 🔐 Autenticação e Controle de Acesso (RBAC)
- Cadastro e login de usuários com senhas criptografadas (`PasswordHasher`).
- Geração e validação de tokens **JWT (JSON Web Token)**.
- Controle de permissões baseado em perfis:
  - **Admin:** acesso total ao CRUD de produtos e ao painel de gerenciamento de usuários.
  - **Atendente:** acesso de visualização ao cardápio/produtos (somente leitura).

### 📦 Gestão de Produtos
- Listagem completa de produtos com preço, estoque, categoria e status (ativo/inativo).
- Criação, edição (via modal) e exclusão de produtos restritas a administradores.

### 👥 Gestão de Usuários (Exclusivo Admin)
- Listagem de usuários cadastrados sem exposição de dados sensíveis (`SenhaHash`).
- Alteração de perfil (`Admin` ↔ `Atendente`) diretamente pela interface.
- Exclusão de contas com proteção contra autoexclusão e autoalteração de perfil.

### 🌐 Frontend Integrado + Swagger
- Interface web servida diretamente na raiz da aplicação (`wwwroot`), eliminando a necessidade de um servidor separado para o frontend.
- Documentação interativa da API disponível via **Swagger UI**.

---

## 🛠️ Tecnologias Utilizadas

| Camada | Tecnologias |
| :--- | :--- |
| **Back-end** | C#, .NET 10, ASP.NET Core Web API, Entity Framework Core 9 |
| **Banco de Dados** | MySQL (`Pomelo.EntityFrameworkCore.MySql`) |
| **Segurança** | JWT Bearer Authentication, `PasswordHasher`, CORS |
| **Front-end** | HTML5, CSS3, JavaScript (Fetch API), Bootstrap 5, Bootstrap Icons |
| **Documentação** | Swagger / OpenAPI |

---

## 📂 Estrutura do Projeto

```text
Lanchonete-Dois-Irmaos-Com-BackEnd/
└── LanchoneteAPI/
    ├── Controllers/        # Endpoints REST (AuthController, ProdutosController)
    ├── Data/               # Contexto do EF Core (AppDbContext)
    ├── DTOs/               # Objetos de transferência e validações
    ├── Migrations/         # Histórico de migrações do banco de dados
    ├── Models/             # Entidades (Produto, Usuario)
    ├── Repositories/       # Camada de acesso a dados
    ├── Services/           # Regras de negócio e geração de JWT
    ├── wwwroot/            # Front-end integrado (index.html, app.js, favicons)
    ├── appsettings.json    # Configurações de banco e JWT
    └── Program.cs          # Configuração de middlewares, DI e pipeline HTTP


🚀 Como Executar o Projeto
Pré-requisitos
.NET 10 SDK

MySQL Server

Ferramenta do EF Core instalada globalmente (caso ainda não tenha):
            dotnet tool install --global dotnet-ef

Passo a passo
1. Clone o repositório:

git clone [https://github.com/brenocerqueira-dev/Lanchonete-Dois-Irmaos-Com-BackEnd.git](https://github.com/brenocerqueira-dev/Lanchonete-Dois-Irmaos-Com-BackEnd.git)
cd Lanchonete-Dois-Irmaos-Com-BackEnd/LanchoneteAPI

2.Configure a conexão com o MySQL:
Abra o arquivo appsettings.json e ajuste a ConnectionStrings:DefaultConnection com seu usuário e senha do MySQL:
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=lanchonete_db;User=root;Password=SUA_SENHA;"
}

3. Crie o banco de dados e aplique as migrations:
            dotnet ef database update

4. Execute a aplicação:
            dotnet run

5. Acesse no navegador:
Sistema Web: http://localhost:5080/index.html
Documentação Swagger: http://localhost:5080/swagger/index.html