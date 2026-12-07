
# Risco e Rabisco — Back-end

<p align="center">
  <img src="https://img.shields.io/badge/C%23-ASP.NET%20Core%208.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/MySQL-MariaDB-4479A1?style=for-the-badge&logo=mysql&logoColor=white" />
  <img src="https://img.shields.io/badge/API-REST-009688?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Deploy-Render-46E3B7?style=for-the-badge&logo=render&logoColor=black" />
</p>

<p align="center">
  <strong>API responsável pelo gerenciamento de tarefas e usuários do Risco e Rabisco.</strong>
</p>

---

## Sobre o Projeto

O **Risco e Rabisco** é uma aplicação web de gerenciamento de tarefas pessoais, desenvolvida como Projeto Final de Conclusão de Curso do SENAI.

Este repositório contém o Back-end do sistema, desenvolvido em C# com ASP.NET Core 8.0.

A API é responsável pelo processamento das requisições, aplicação das regras de negócio, autenticação dos usuários e comunicação com o banco de dados relacional.

O Back-end funciona de maneira integrada ao Front-end, que consome seus endpoints por meio de requisições HTTP.

## Objetivo

Disponibilizar uma API REST segura e organizada para permitir que os usuários realizem operações de autenticação, gerenciamento de tarefas, categorias e administração de contas.

## Funcionalidades

### Autenticação e gerenciamento de contas

- Cadastro de usuários.
- Confirmação de cadastro por e-mail.
- Validação de tokens temporários.
- Login com autenticação JWT.
- Recuperação e redefinição de senha.
- Armazenamento de senhas utilizando PasswordHasher.

### Gerenciamento de tarefas

- Criação de tarefas.
- Listagem de tarefas.
- Pesquisa e filtragem.
- Edição de texto e categoria.
- Marcação de tarefas como concluídas.
- Exclusão de tarefas.

### Categorias

As categorias são associadas às tarefas e permitem sua organização no Front-end.

Os grupos visuais correspondentes são criados exclusivamente pela interface, não sendo entidades independentes persistidas no banco de dados.

### Gerenciamento de usuários

O sistema possui funcionalidades administrativas destinadas ao usuário identificado pelo ID 1 (`Id_Usuario == 1`).

O administrador possui acesso ao gerenciamento de usuários, incluindo visualização, edição e exclusão de contas.

## Tecnologias Utilizadas

| Tecnologia | Finalidade |
|---|---|
| C# | Linguagem de programação |
| ASP.NET Core 8.0 | Desenvolvimento da API REST |
| Entity Framework Core 8.0.13 | Mapeamento objeto-relacional |
| Pomelo MySQL | Integração com MySQL/MariaDB |
| JWT Bearer | Autenticação e autorização |
| PasswordHasher | Hash e verificação de senhas |
| Swagger | Documentação e testes da API |
| Docker | Containerização |
| Render | Hospedagem da API |
| Brevo API | Envio de e-mails |

## Arquitetura

O Back-end utiliza uma organização em camadas para separar responsabilidades e facilitar a manutenção do sistema.

### Controllers

Responsáveis por receber as requisições HTTP, encaminhar as operações e retornar as respostas adequadas.

### DTOs

Responsáveis por definir os dados utilizados na comunicação entre a API e seus consumidores, evitando a exposição direta das entidades quando não apropriado.

### Models

Representam as entidades utilizadas pelo sistema e sua estrutura de dados.

### Services

Concentram as operações e regras de negócio da aplicação, conforme a implementação de cada funcionalidade.

### Entity Framework Core

Responsável pelo acesso e mapeamento dos dados, utilizando o contexto `DatabaseRiscoErabiscoContext`.

## Banco de Dados

O sistema utiliza um banco de dados relacional MySQL/MariaDB, com quatro tabelas principais:

| Tabela | Descrição |
|---|---|
| `usuario` | Armazena os dados dos usuários. |
| `tarefa` | Armazena as tarefas e suas categorias. |
| `usuario_pendente` | Armazena temporariamente cadastros aguardando confirmação. |
| `resetsenhatoken` | Armazena os tokens utilizados na recuperação de senha. |

O relacionamento principal ocorre entre `usuario` e `tarefa`, por meio da chave estrangeira:

`Id_Usuario` → `usuario.Id_Usuario`

As categorias são armazenadas como informações associadas às tarefas, não existindo uma tabela independente para grupos visuais.

### Scripts SQL

Os scripts do banco de dados estão organizados no diretório `database/`.

- `DDL.sql`: criação da estrutura do banco de dados.
- `DER`: diagrama Entidade-Relacionamento.

## Autenticação e Segurança

A API utiliza mecanismos de segurança para controlar o acesso às funcionalidades do sistema.

- JWT Bearer para autenticação.
- PasswordHasher para armazenamento e verificação de senhas.
- Confirmação de cadastro por e-mail.
- Tokens temporários para validação de cadastro.
- Recuperação de senha por e-mail.
- Controle de acesso administrativo.
- Separação dos dados de acordo com o usuário autenticado.

## Serviço de E-mail

A aplicação utiliza a API da Brevo para realizar o envio de mensagens relacionadas à autenticação.

Entre as operações estão:

- Confirmação de cadastro.
- Envio de códigos ou tokens de validação.
- Recuperação e redefinição de senha.

Os dados de integração são configurados por meio da chave `Brevo:ApiKey`.

## API e Documentação

**API em produção:**

https://risco-rabisco-backend.onrender.com

**Swagger:**

https://risco-rabisco-backend.onrender.com/swagger

O Swagger permite visualizar os endpoints disponíveis, seus parâmetros e os contratos de requisição e resposta.

## Deploy

O Back-end está hospedado no Render e utiliza Docker para sua execução em ambiente de produção.

**URL da API:**

https://risco-rabisco-backend.onrender.com

**Repositório Front-end:**

https://github.com/Felipe-Gustavo-Rodrigues/Risco-E-Rabisco-Front

**Aplicação:**

https://riscoerabisco.vercel.app

## Executando Localmente

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- MySQL ou MariaDB (compatível com MariaDB 10.4+).
- Visual Studio, Visual Studio Code ou outro editor.
- Ferramenta para gerenciamento do banco de dados, como MySQL Workbench.

### 1. Clonar o repositório

```bash
git clone URL_DO_REPOSITORIO_BACKEND
```

### 2. Acessar o projeto

```bash
cd Risco-Rabisco-Backend/Backend/RiscoERabisco
```

### 3. Configurar o banco de dados

1. Inicie o MySQL ou MariaDB.
2. Execute o arquivo `database/DDL.sql`.
3. Verifique se as tabelas foram criadas corretamente.

### 4. Configurar as variáveis

Configure `appsettings.Development.json` ou as variáveis de ambiente necessárias, Brevo(se quiser online) e EmailSettings(Se quiser local):

```text
ConnectionStrings:DefaultConnection
Jwt:Key
Jwt:Issuer
Jwt:Audience
Jwt:ExpiraEm
Brevo:ApiKey
EmailSettings:Server
EmailSettings:Port
EmailSettings:SenderEmail
EmailSettings:SenderPassword
```

**Atenção:** não publique credenciais, chaves JWT ou chaves de serviços externos em repositórios públicos.

### 5. Restaurar dependências

```bash
dotnet restore
```

### 6. Executar a API

```bash
dotnet run
```

A API estará disponível no endereço local informado pelo ASP.NET Core durante a inicialização.

Para acessar a documentação, abra a rota `/swagger` no endereço local da aplicação, caso esteja habilitada no ambiente utilizado.

## Estrutura do Projeto

```text
Risco-Rabisco-Backend/
│
├── Backend/
│   └── RiscoERabisco/
│       ├── Controllers/
│       │   ├── AcountController.cs
│       │   ├── TarefasController.cs
│       │   └── UsuariosController.cs
│       │
│       ├── Dto/
│       │   ├── RecuperarSenhaDto.cs
│       │   ├── TarefasDto.cs
│       │   └── UsuarioDto.cs
│       │
│       ├── Models/
│       │   ├── DatabaseRiscoErabiscoContext.cs
│       │   ├── ResetSenhaToken.cs
│       │   ├── Tarefa.cs
│       │   ├── Usuario.cs
│       │   └── UsuarioPendente.cs
│       │
│       ├── Properties/
│       │   └── launchSettings.json
│       │
│       ├── Services/
│       │   ├── EmailService.cs
│       │   └── Token.cs
│       │
│       ├── appsettings.json
│       ├── Dockerfile
│       └── Program.cs
│
├── database/
│   ├── DDL.sql
│   └── DER.pdf (ou DER.png)
│
└── README.md
```[cite: 4]
```

## Desenvolvedores

**Projeto:** Risco e Rabisco  
**Instituição:** SENAI  
**Equipe:** Paulo, Caio, Felipe

---

<p align="center">
  Desenvolvido como Projeto Final de Conclusão de Curso.
</p>
