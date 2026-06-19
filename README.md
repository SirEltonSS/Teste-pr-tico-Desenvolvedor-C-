# Gerenciador de Endereços

Aplicação web desenvolvida em ASP.NET Core MVC para o teste prático de Desenvolvedor C#. O sistema autentica usuários e permite que cada pessoa gerencie exclusivamente os próprios endereços, com preenchimento manual, consulta pelo ViaCEP e exportação em CSV.

O projeto prioriza clareza, segurança, baixo acoplamento e uma estrutura simples de explicar em avaliação técnica.

## Requisitos do desafio

| Requisito do PDF | Implementação |
|---|---|
| Aplicação web em C# | ASP.NET Core MVC sobre .NET 8 |
| Autenticação e validação de credenciais | Cookie authentication e senha verificada por hash |
| Redirecionamento após login | Login válido direciona para /Enderecos |
| CRUD de endereços | Cadastro, listagem, detalhes, edição e exclusão |
| Campos do endereço | CEP, logradouro, complemento opcional, bairro, cidade, UF e número |
| Preenchimento manual | Todos os campos permanecem editáveis |
| Consulta pelo CEP | Integração com https://viacep.com.br/ws/{cep}/json/ |
| Exportação CSV | Arquivo enderecos.csv, separado por ponto e vírgula |
| Tabelas de usuários e endereços | Entity Framework Core e relacionamento 1:N |
| SQL Server | Connection string configurável; padrão local em SQLEXPRESS |
| Script de criação das tabelas | [database/create_tables.sql](database/create_tables.sql) |
| README no repositório | Este documento |
| Commit por funcionalidade | Histórico Git organizado por recursos |

## Funcionalidades

- Login e logout com cookie de autenticação.
- Mensagem genérica para credenciais inválidas.
- Cadastro manual de endereços.
- Busca de CEP nas telas de cadastro e edição.
- Listagem somente dos endereços do usuário autenticado.
- Visualização detalhada, edição e exclusão.
- Exportação dos endereços do usuário para CSV.
- Mensagens amigáveis de sucesso, validação e falha externa.
- Interface responsiva baseada na identidade visual azul e ciano do desafio.

## Tecnologias utilizadas

- .NET 8
- ASP.NET Core MVC
- Entity Framework Core 8
- SQL Server / SQL Server Express / LocalDB
- Razor Views
- HTML, CSS, JavaScript e Bootstrap 5
- HttpClient e API ViaCEP
- xUnit

## Estrutura principal

~~~text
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
  Account/
  Enderecos/
  Shared/
wwwroot/
  css/site.css
  js/site.js
database/
  create_tables.sql
Tests/
  GerenciadorEnderecos.Tests/
~~~

## Pré-requisitos

- .NET SDK 8
- SQL Server 2022 Express, SQL Server ou LocalDB
- Visual Studio 2022 ou VS Code, opcionalmente
- Acesso à internet para restaurar os pacotes e consultar o ViaCEP

Confirme o SDK instalado:

~~~powershell
dotnet --version
~~~

## Configuração do banco

A connection string padrão usa a instância local SQLEXPRESS:

~~~json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=GerenciadorEnderecosDb;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False;TrustServerCertificate=True"
~~~

Encrypt=False foi usado somente para a instância local de desenvolvimento. Em outro ambiente, configure criptografia e certificado de acordo com o servidor utilizado.

Exemplo para LocalDB:

~~~json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=GerenciadorEnderecosDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
~~~

Para evitar credenciais no repositório, uma conexão específica pode ser armazenada com User Secrets:

~~~powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "SUA_CONNECTION_STRING"
~~~

### Criação automática em desenvolvimento

Na inicialização, SeedData chama EnsureCreatedAsync. Quando o banco ainda não existe, o Entity Framework Core cria a estrutura e inclui o usuário padrão se a tabela Usuarios estiver vazia.

### Criação pelo script SQL

O PDF solicita apenas o script da estrutura das tabelas:

1. Crie um banco vazio chamado GerenciadorEnderecosDb.
2. Selecione esse banco no SQL Server Management Studio ou Azure Data Studio.
3. Execute [database/create_tables.sql](database/create_tables.sql).
4. Inicie a aplicação para inserir o usuário padrão.

O projeto não utiliza migrations. O script SQL é a entrega explícita da estrutura solicitada.

## Como executar

Na raiz do projeto:

~~~powershell
dotnet restore
dotnet run
~~~

Com os perfis incluídos no projeto:

- https://localhost:7180
- http://localhost:5180

Se necessário, confie no certificado HTTPS de desenvolvimento:

~~~powershell
dotnet dev-certs https --trust
~~~

## Credenciais de teste

~~~text
Usuário: admin
Senha: Admin@123
~~~

A senha acima é usada apenas na criação inicial. O banco recebe o hash produzido por PasswordHasher<Usuario>, nunca a senha em texto puro.

## Como testar manualmente

1. Acesse /Account/Login.
2. Confirme que uma senha inválida exibe mensagem genérica.
3. Entre com o usuário padrão.
4. Cadastre um endereço manualmente.
5. Cadastre ou edite usando um CEP válido, como 01001-000.
6. Teste um CEP inválido e um CEP inexistente.
7. Abra detalhes e edite o endereço.
8. Exporte o CSV e confira o cabeçalho:

   ~~~text
   Cep;Logradouro;Complemento;Bairro;Cidade;Uf;Numero
   ~~~

9. Exclua o endereço.
10. Faça logout e tente acessar /Enderecos novamente.

## Testes automatizados

~~~powershell
dotnet test --configuration Release
~~~

Os testes cobrem:

- login válido e inválido;
- associação do endereço ao usuário autenticado;
- isolamento da listagem por usuário;
- bloqueio de detalhes, edição e exclusão de endereço alheio;
- exportação CSV somente com dados do usuário;
- escape de campos especiais do CSV;
- CEP inválido e inexistente;
- resposta válida, resposta malformada e falha de conexão com o ViaCEP.

## Autenticação

O login consulta Usuarios, verifica o hash da coluna Senha e cria um cookie HTTP-only. As claims armazenam o identificador, o nome e o login do usuário.

O EnderecosController possui [Authorize]. Tentativas de acesso sem autenticação são redirecionadas para /Account/Login. Os formulários que alteram dados utilizam antiforgery token.

## CRUD e isolamento por usuário

No cadastro, UsuarioId é obtido da claim autenticada; esse valor não vem do formulário. Na leitura, edição e exclusão, o endereço é sempre localizado pela combinação:

~~~csharp
endereco.Id == id && endereco.UsuarioId == usuarioId
~~~

Assim, alterar o ID na URL não permite consultar ou modificar o endereço de outra pessoa.

## Integração com ViaCEP

ViaCepService utiliza HttpClient configurado por injeção de dependência. O serviço:

- remove caracteres não numéricos;
- exige exatamente oito dígitos;
- consulta o endpoint oficial;
- mapeia localidade para cidade;
- aceita o indicador de erro retornado como booleano ou texto;
- trata CEP inexistente, falhas HTTP, timeout, conexão e JSON inválido.

O JavaScript chama uma action autenticada e preenche logradouro, complemento, bairro, cidade e UF. O número continua manual.

## Exportação CSV

CsvService gera enderecos.csv em UTF-8 com BOM e separador ponto e vírgula. Campos com ponto e vírgula, aspas ou quebra de linha são envolvidos por aspas, e aspas internas são duplicadas.

A consulta de exportação usa o UsuarioId autenticado, impedindo a inclusão de endereços de outras contas.

## Decisões técnicas

- Uma única aplicação MVC foi mantida para respeitar o escopo do teste.
- Services foram usados apenas para ViaCEP e CSV.
- Cookie authentication foi escolhida por ser adequada a uma aplicação MVC com sessão.
- PasswordHasher<TUser> evita dependência adicional apenas para hashing.
- UsuarioLogin é o nome da propriedade C# porque uma classe não pode declarar uma propriedade com o mesmo nome Usuario; o mapeamento mantém a coluna SQL chamada Usuario.
- EnsureCreatedAsync simplifica a execução local, enquanto o script SQL atende a entrega formal do PDF.
- O complemento permanece opcional, exatamente como definido no desafio.

## Segurança implementada

- Senha armazenada como hash.
- Cookie HTTP-only com expiração e SameSite=Lax.
- Mensagem genérica para credenciais inválidas.
- Validação de URL local no retorno após login.
- [Authorize] em todas as actions de endereço.
- Antiforgery token em login, logout, cadastro, edição e exclusão.
- Bind explícito dos campos aceitos nos POSTs.
- Endereços sempre filtrados pelo usuário autenticado.
- Nenhuma credencial de banco ou secret versionado.
- Validações de tamanho, obrigatoriedade, CEP e UF nos Models/ViewModels.

## Observações para o avaliador

- O arquivo solicitado com a estrutura das tabelas está em [database/create_tables.sql](database/create_tables.sql).
- O histórico Git está separado por funcionalidade.
- A aplicação foi mantida deliberadamente simples: MVC, EF Core, Razor Views e dois services objetivos.
- O projeto pode ser executado com SQL Server Express, SQL Server ou LocalDB após ajuste da connection string.
