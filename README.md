# 🏠 Corretora Imobiliária API

API para gerenciamento de **imóveis** e **proprietários**, desenvolvida em **ASP.NET Core** com **PostgreSQL** e documentação via **Swagger**.

---

## 🚀 Tecnologias

- ![.NET](https://img.shields.io/badge/.NET-7-blue)
- ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-14-blue)
- ![Entity Framework Core](https://img.shields.io/badge/EF%20Core-7-green)
- ![Swagger](https://img.shields.io/badge/Swagger-API-yellow)

---

## 🗂 Estrutura do Projeto

```
CorretoraImobiliaria
│
├─ Infrastructure
│   ├─ AppDbContext.cs
│   └─ Repositories
│       ├─ ImovelRepository.cs
│       └─ ProprietarioRepository.cs
├─ Controllers
│   ├─ ImovelController.cs
│   └─ ProprietarioController.cs
└─ Program.cs
```

---

## ⚙️ Configuração

1. Clone o repositório:

```bash
git clone <URL_DO_REPOSITORIO>
cd CorretoraImobiliaria
```

2. Configure a string de conexão no `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=CorretoraImobiliaria;Username=seu_usuario;Password=sua_senha"
  }
}
```

3. Instale as dependências:

```bash
dotnet restore
```

4. Aplique migrations e crie o banco de dados:

```bash
dotnet ef database update
```

---

## ▶️ Executando a aplicação

```bash
dotnet run
```

- API disponível em: `https://localhost:5001`
- Swagger: `https://localhost:5001/swagger`

---

## 🔗 Endpoints

- **/imoveis** – Listar, criar, atualizar, deletar imóveis
- **/proprietarios** – Listar, criar, atualizar, deletar proprietários

Acesse `/swagger` para testar todos os endpoints diretamente no navegador.

---

## 🧩 Injeção de Dependências

```csharp
builder.Services.AddScoped<ImovelRepository>();
builder.Services.AddScoped<ProprietarioRepository>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
```

---

## 🤝 Contribuição

Contribuições são bem-vindas! Abra **issues** para sugestões ou envie **pull requests**.

---

## 📄 Licença

Este projeto está sob a **MIT License**.
