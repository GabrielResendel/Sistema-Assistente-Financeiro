# Sistema Assistente Financeiro

> Sistema de controle financeiro pessoal desenvolvido em ASP.NET Core MVC e publicado na Azure.  
> Foi criado com o objetivo de aplicar arquitetura e boas práticas em um projeto real, além de me ajudar a acompanhar melhor minhas receitas e despesas mês a mês.

---

## 🧠 Sobre o Projeto

O **Sistema Assistente Financeiro** é um MVP (Produto Mínimo Viável) de um sistema de gestão financeira pessoal, com foco em organização de fluxo de caixa, visualização de despesas e receitas e geração de indicadores financeiros.

Ele foi idealizado tanto como um projeto de estudo/prática técnica quanto para resolver um problema real do meu dia a dia: sabendo exatamente de **onde vem e para onde vai meu dinheiro mensalmente**.

---

## 🚀 Funcionalidades

✔️ Tela de login segura  
✔️ Cadastro e listagem de entradas e despesas  
✔️ Dashboard com gráficos e visão do fluxo financeiro  
✔️ Indicadores mensais de receitas e despesas  
✔️ Interface MVC com organização de rotas e views  

---

## 🛠️ Tecnologias e Conceitos Utilizados

Este projeto foi construído com foco em boas práticas de desenvolvimento e arquitetura:

- **C# e ASP.NET Core MVC**  
- **SQL Server**  
- **Entity Framework Core**  
- **Deploy em Azure App Service**  
- **Princípios de arquitetura:** SOLID, separação de responsabilidades  
- **Estrutura de projeto organizada (MVC)**  
- **Boas práticas de organização do código**  

---

## 📦 Como Executar o Projeto

### Pré-requisitos

Antes de rodar o projeto, instale:

- [.NET 7+ SDK](https://dotnet.microsoft.com/download)
- SQL Server (local ou em container)
- Visual Studio / VS Code

### Passos

1. Clone o repositório:
   ```bash
   git clone https://github.com/GabrielResendel/Sistema-Assistente-Financeiro.git
Abra a solução no Visual Studio ou VS Code.

Restaure os pacotes:

bash
Copiar código
dotnet restore
Configure a connection string com seu SQL Server.

Atualize o banco com migrations (se houver):

bash
Copiar código
dotnet ef database update
Execute o projeto:

bash
Copiar código
dotnet run
📍 Deploy (Azure)
Este projeto está publicado em produção como um ambiente de demonstração no Azure. Você pode acessar através do link abaixo:

👉 Link para o sistema (Azure – ambiente de demonstração):
🔗 https://financeassistweb.azurewebsites.net
