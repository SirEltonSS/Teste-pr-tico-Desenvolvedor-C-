# Gerenciador de Endereços

Aplicação web desenvolvida para o teste prático de Desenvolvedor C#. O sistema autentica usuários e permite que cada usuário gerencie seus próprios endereços, preencha dados manualmente ou consulte um CEP no ViaCEP e exporte os registros em CSV.

## Funcionalidades

- Login com autenticação por cookie e validação de credenciais.
- Senhas armazenadas como hash, nunca em texto puro.
- Listagem, cadastro, visualização, edição e exclusão de endereços.
- Isolamento dos dados por usuário autenticado.
- Preenchimento manual dos dados do endereço.
- Busca de endereço pelo CEP usando a API ViaCEP.
- Exportação dos endereços do usuário em arquivo CSV.
- Persistência com Entity Framework Core e SQL Server.
- Script SQL com a estrutura das tabelas `Usuarios` e `Enderecos`.

## Tecnologias

- .NET 8 e ASP.NET Core MVC
- Entity Framework Core 8
- SQL Server ou SQL Server LocalDB
- Razor Views
- HTML, CSS e JavaScript
- Bootstrap 5
- API ViaCEP

## Requisitos

- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server, SQL Server Express ou SQL Server LocalDB
- Visual Studio 2022 ou VS Code, opcionalmente
- Acesso à internet durante a restauração dos pacotes e para consultar o ViaCEP

## Configuração do banco

A connection string padrão está no arquivo `appsettings.json` e usa a instância local SQL Server Express `SQLEXPRESS`:

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=GerenciadorEnderecosDb;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False;TrustServerCertificate=True"
```

Para usar outra instância do SQL Server, altere somente `ConnectionStrings:DefaultConnection`. Exemplo com autenticação integrada:

```json
"DefaultConnection": "Server=SEU_SERVIDOR;Database=GerenciadorEnderecosDb;Trusted_Connection=True;TrustServerCertificate=True"
```

Não coloque usuário ou senha reais do banco no repositório. Em desenvolvimento, uma connection string local pode ser definida com User Secrets:

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "SUA_CONNECTION_STRING"
```

### Opção 1: criação automática para desenvolvimento

Ao iniciar, a aplicação usa `EnsureCreatedAsync` para criar o banco e as tabelas quando ainda não existem. Depois, o usuário padrão é inserido caso a tabela `Usuarios` esteja vazia.

### Opção 2: execução do script SQL

1. Crie um banco vazio chamado `GerenciadorEnderecosDb` no SQL Server.
2. Selecione esse banco no SQL Server Management Studio ou Azure Data Studio.
3. Execute o arquivo [`database/create_tables.sql`](database/create_tables.sql).
4. Inicie a aplicação para cadastrar automaticamente o usuário padrão.

O projeto não usa migrations. O script SQL foi mantido como a entrega explícita da estrutura solicitada no teste.

## Como executar

Na pasta do projeto, execute:

```powershell
dotnet restore
dotnet run
```

Abra a URL exibida no terminal. Com o perfil incluído no projeto, os endereços padrão são:

- `https://localhost:7180`
- `http://localhost:5180`

Se o navegador não confiar no certificado HTTPS de desenvolvimento, execute uma vez:

```powershell
dotnet dev-certs https --trust
```

## Testes automatizados

Os testes cobrem autenticação válida e inválida, isolamento de endereços por usuário, vínculo do endereço ao usuário logado, normalização de CEP e UF, respostas do ViaCEP e geração segura do CSV.

```powershell
dotnet test --configuration Release
```

## Usuário padrão

- Usuário: `admin`
- Senha: `Admin@123`

A senha é transformada em hash pelo `PasswordHasher<TUser>` antes de ser salva na coluna `Senha`.

## Estrutura principal

```text
Controllers/
  AccountController.cs
  EnderecosController.cs
Data/
  AppDbContext.cs
  SeedData.cs
Models/
  Usuario.cs
  Endereco.cs
  LoginViewModel.cs
  ViaCepResponse.cs
Services/
  ViaCepService.cs
  CsvService.cs
Views/
  Account/Login.cshtml
  Enderecos/Index.cshtml
  Enderecos/Create.cshtml
  Enderecos/Edit.cshtml
  Enderecos/Details.cshtml
  Enderecos/Delete.cshtml
  Shared/_Layout.cshtml
wwwroot/
  css/site.css
  js/site.js
database/
  create_tables.sql
Tests/
  GerenciadorEnderecos.Tests/
```

## Segurança aplicada

- A autenticação usa cookie HTTP-only com expiração e `SameSite=Lax`.
- A senha é verificada com o `PasswordHasher<TUser>` do ASP.NET Core.
- O sistema retorna uma mensagem genérica para credenciais inválidas.
- O `EnderecosController` é protegido com `[Authorize]`.
- Formulários que alteram dados usam antiforgery token.
- Endereços sempre são consultados por `Id` e `UsuarioId`; alterar um ID na URL não permite acessar dados de outro usuário.
- O retorno após o login só aceita URLs locais.

## CSV

O botão **Exportar CSV** gera o arquivo `enderecos.csv`, separado por ponto e vírgula e contendo apenas os endereços do usuário autenticado. Campos com ponto e vírgula, aspas ou quebra de linha são escapados conforme o formato CSV.

## ViaCEP

Nas telas de cadastro e edição, informe um CEP e clique em **Buscar CEP**. O JavaScript chama uma action autenticada do MVC, que valida o CEP e usa `HttpClient` para consultar `https://viacep.com.br/ws/{cep}/json/`. Logradouro, complemento, bairro, cidade e UF são preenchidos quando disponíveis; o número permanece manual.
