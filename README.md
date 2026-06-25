# JwtAuthFull

Solução completa de autenticação com **JWT (JSON Web Tokens)**, composta por uma API RESTful em ASP.NET Core e um frontend Blazor, ambos desenvolvidos em C# com .NET.

---

## 📁 Estrutura do Projeto

```
JwtAuthFull/
├── JwtAuthApi/          # Backend — API RESTful com autenticação JWT
├── JwtAuthFront/        # Frontend — Aplicação Blazor
└── JwtAuthFull.sln      # Arquivo de solução do Visual Studio
```

---

## 🚀 Tecnologias Utilizadas

### Backend — `JwtAuthApi`
- **ASP.NET Core** — Framework principal da API
- **JWT Bearer Authentication** — Geração e validação de tokens
- **C# / .NET 8+**

### Frontend — `JwtAuthFront`
- **Blazor** (Server ou WebAssembly) — Interface do usuário
- **C# / .NET 8+**

---

## ⚙️ Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download) ou superior
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/) com extensão C#

---

## 🔧 Como Rodar o Projeto

### 1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/JwtAuthFull.git
cd JwtAuthFull
```

### 2. Configure o Backend

Navegue até o projeto da API e ajuste as configurações de JWT no `appsettings.json`:

```json
{
  "Jwt": {
    "Key": "sua-chave-secreta-aqui",
    "Issuer": "JwtAuthApi",
    "Audience": "JwtAuthFront",
    "ExpiresInMinutes": 60
  }
}
```

> ⚠️ **Nunca commite chaves secretas reais no repositório.** Use variáveis de ambiente ou [User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) em desenvolvimento.

### 3. Rode o Backend

```bash
cd JwtAuthApi
dotnet run
```

A API estará disponível em `https://localhost:5001` (ou porta configurada).

### 4. Rode o Frontend

Abra um novo terminal:

```bash
cd JwtAuthFront
dotnet run
```

O frontend estará disponível em `https://localhost:7000` (ou porta configurada).

### Rodando pela solução (Visual Studio)

Abra o arquivo `JwtAuthFull.sln` no Visual Studio, defina múltiplos projetos como startup e pressione **F5**.

---

## 🔐 Funcionalidades

- [x] Registro de usuários
- [x] Login com geração de token JWT
- [x] Rotas protegidas por autenticação
- [x] Frontend consumindo a API com token no header `Authorization: Bearer`

---

## 📡 Endpoints da API

| Método | Rota             | Descrição                  | Auth |
|--------|------------------|----------------------------|------|
| POST   | `/api/auth/register` | Cadastro de usuário    | ❌   |
| POST   | `/api/auth/login`    | Login e geração do token | ❌   |
| GET    | `/api/user/me`       | Dados do usuário logado  | ✅   |

> Os endpoints exatos podem variar conforme a implementação. Consulte os controllers no projeto `JwtAuthApi`.

---

## 🗂️ Variáveis de Ambiente Recomendadas

Para produção, prefira variáveis de ambiente em vez de `appsettings.json`:

```bash
export JWT__Key="sua-chave-secreta"
export JWT__Issuer="JwtAuthApi"
export JWT__Audience="JwtAuthFront"
```

---

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.
