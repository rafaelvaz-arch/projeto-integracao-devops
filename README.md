# Projeto Integração DevOps — API REST & Pipeline CI/CD

Projeto prático desenvolvido para a disciplina **Integração DevOps**, com o objetivo de demonstrar a aplicação dos princípios de **DevOps e DevSecOps** durante o ciclo de vida de uma aplicação.

O projeto implementa uma API REST utilizando .NET 8, integrando versionamento colaborativo, integração contínua (CI), testes automatizados, análise de vulnerabilidades, conteinerização com Docker e entrega contínua (CD) por meio do GitHub Actions.

---

## Integrantes da Dupla

| Papel | Nome | GitHub | Responsabilidades |
|---|---|---|---|
| Integrante A | Larissa Vargas Moreira | [@Larissa-moreira1](https://github.com/Larissa-moreira1) | Desenvolvimento da API REST, testes automatizados com xUnit, observabilidade e configuração Docker. |
| Integrante B | Rafael Machado Alves Vaz | [@rafaelvaz-arch](https://github.com/rafaelvaz-arch) | Governança Git, pipeline CI/CD, publicação no GHCR, análises de segurança e documentação. |

---

## Sobre o Projeto

A aplicação consiste em uma **API RESTful desenvolvida em C# com .NET 8 (Minimal API)** para gerenciamento de itens em memória.

O projeto foi desenvolvido para demonstrar, na prática, como automatizar etapas de desenvolvimento, validação, segurança e distribuição de uma aplicação.

### Funcionalidades da API

| Método | Endpoint | Descrição | Resposta esperada |
|---|---|---|---|
| GET | `/health` | Verifica a saúde da aplicação. | 200 OK |
| GET | `/info` | Exibe o ambiente configurado pela variável `APP_ENV`. | 200 OK |
| GET | `/items` | Lista todos os itens cadastrados. | 200 OK |
| GET | `/items/{id}` | Consulta um item pelo identificador. | 200 OK ou 404 |
| POST | `/items` | Cadastra um novo item, exigindo o campo `name`. | 201 Created ou 400 |
| DELETE | `/items/{id}` | Remove um item pelo identificador. | 204 No Content ou 404 |

**Observação:** os dados são armazenados em memória, portanto não são persistidos após o encerramento da aplicação.

---

## Tecnologias e Ferramentas

- **Linguagem:** C#
- **Framework:** .NET 8 (Minimal API)
- **Testes automatizados:** xUnit
- **Versionamento:** Git e GitHub
- **Integração e entrega contínua:** GitHub Actions
- **Conteinerização:** Docker e Docker Compose
- **Registro de imagens:** GitHub Container Registry (GHCR)
- **Segurança:** Trivy e análise de vulnerabilidades dos pacotes NuGet
- **Autenticação do pipeline:** GitHub Actions Secrets (`GITHUB_TOKEN`)

---

## Estrutura do Repositório

```text
projeto-integracao-devops/
│
├── .github/
│   └── workflows/
│       └── ci-cd.yml
│
├── DevOpsProject.Api/
│   └── Arquivos da API REST
│
├── DevOpsProject.Tests/
│   └── ItemsApiTests.cs
│
├── .dockerignore
├── .gitignore
├── DevOpsProject.sln
├── Dockerfile
├── docker-compose.yml
├── global.json
└── README.md
```

---

## Estratégia de Versionamento — GitHub Flow

O projeto utiliza o **GitHub Flow** para organizar o desenvolvimento colaborativo.

As principais práticas adotadas foram:

- **Branch `main`:** mantém a versão estável e validada do projeto.
- **Branches auxiliares:** utilização de branches com os prefixos `feature/`, `fix/`, `chore/` e `docs/`.
- **Pull Requests:** todas as alterações são submetidas por meio de Pull Requests.
- **Code Review:** revisão das alterações pelo outro integrante da dupla.
- **Validação automática:** o pipeline executa os testes e verificações antes da integração na branch principal.

A branch `main` utiliza regras de proteção para impedir alterações diretas, exigindo aprovação e validação automática antes do merge.

---

## Pipeline CI/CD e DevSecOps

O pipeline está configurado no arquivo:

`.github/workflows/ci-cd.yml`

Sua execução é acionada por eventos de `push` e `pull_request` na branch `main`.

### 1. Job: build-test-security

Responsável pela integração contínua (CI), validação do código e verificações de segurança.

Etapas executadas:

1. **Checkout:** obtém o código-fonte do repositório.
2. **Setup .NET:** configura o SDK do .NET 8.
3. **Restore:** restaura as dependências com `dotnet restore`.
4. **SCA:** verifica vulnerabilidades conhecidas nos pacotes NuGet, incluindo dependências transitivas.
5. **Build:** compila a solução em modo Release.
6. **Testes automatizados:** executa os testes utilizando `dotnet test`.

Caso algum teste falhe, o pipeline é interrompido, impedindo que uma alteração com problemas seja aprovada pelo processo de integração.

### 2. Job: build-and-push-docker

Responsável pela entrega contínua (CD), executado após a integração das alterações na branch `main`.

Etapas executadas:

1. Autenticação no GitHub Container Registry utilizando `GITHUB_TOKEN`.
2. Construção da imagem Docker.
3. Criação de duas tags: `latest` e o SHA do commit.
4. Análise de vulnerabilidades da imagem utilizando Trivy.
5. Publicação da imagem no GitHub Container Registry (GHCR).

O Trivy verifica vulnerabilidades classificadas como `HIGH` e `CRITICAL`.

---

## Testes Automatizados

O projeto possui uma suíte de testes automatizados desenvolvida com **xUnit**, localizada no projeto `DevOpsProject.Tests`.

O arquivo `ItemsApiTests.cs` contempla cinco cenários:

| Nº | Cenário | Resultado esperado |
|---|---|---|
| 1 | Cadastro de item válido. | 201 Created |
| 2 | Cadastro sem informar o nome. | 400 Bad Request |
| 3 | Listagem dos itens. | 200 OK |
| 4 | Consulta de ID inexistente. | 404 Not Found |
| 5 | Exclusão de item existente. | 204 No Content |

Os testes são executados automaticamente durante o pipeline de CI, garantindo que as principais funcionalidades da API continuem funcionando após cada alteração.

---

## Execução Local

### Pré-requisitos

- Git instalado.
- SDK do .NET 8 instalado.

### 1. Clonar o repositório

```bash
git clone https://github.com/rafaelvaz-arch/projeto-integracao-devops.git
```

### 2. Acessar a pasta

```bash
cd projeto-integracao-devops
```

### 3. Executar os testes

```bash
dotnet test --configuration Release --verbosity normal
```

### 4. Iniciar a API

```bash
dotnet run --project DevOpsProject.Api --urls "http://localhost:8080"
```

A aplicação estará disponível em:

`http://localhost:8080`

---

## Docker e Deploy Local

O projeto utiliza Docker para empacotar a aplicação em uma imagem independente, facilitando sua execução em diferentes ambientes.

### Dockerfile

O `Dockerfile` utiliza a estratégia de **Multi-stage Build**, dividida em duas etapas:

**Estágio de Build:**
- Utiliza a imagem `mcr.microsoft.com/dotnet/sdk:8.0`.
- Copia os arquivos do projeto.
- Restaura as dependências.
- Compila e publica a aplicação em modo Release.

**Estágio Final:**
- Utiliza a imagem `mcr.microsoft.com/dotnet/aspnet:8.0`.
- Contém apenas o runtime e os arquivos publicados.
- Reduz o tamanho da imagem final.

### Medidas de segurança

- Execução do contêiner com usuário não-root (`USER app`).
- Utilização da porta 8080.
- Configuração da variável `ASPNETCORE_URLS`.
- Arquivo `.dockerignore` para excluir arquivos desnecessários, como `bin/`, `obj/` e `.git/`.

### Docker Compose

O arquivo `docker-compose.yml` permite executar a aplicação utilizando a imagem publicada no GHCR.

Configurações utilizadas:

- Porta `8080:8080`.
- Ambiente `Production`.
- Variável `APP_ENV=DockerCompose`.
- Política de reinicialização `unless-stopped`.

### Como executar com Docker Compose

**Pré-requisito:** Docker Desktop instalado e em execução.

```bash
git clone https://github.com/rafaelvaz-arch/projeto-integracao-devops.git

cd projeto-integracao-devops

docker compose pull

docker compose up -d
```

### Executar construindo a imagem localmente

Opcionalmente, é possível construir a imagem diretamente na máquina:

```bash
docker build -t teste-local .

docker run -p 8080:8080 teste-local
```

---

## Testando a API e Observabilidade

Com a aplicação em execução, os endpoints podem ser testados utilizando os seguintes comandos:

### Verificar a saúde da aplicação

```bash
curl http://localhost:8080/health
```

Resultado esperado:

```text
Healthy
```

### Consultar o ambiente

```bash
curl http://localhost:8080/info
```

Resultado esperado:

```json
{
  "environment": "DockerCompose"
}
```

### Cadastrar um item

```bash
curl -X POST http://localhost:8080/items \
-H "Content-Type: application/json" \
-d '{"name":"teste"}'
```

### Listar os itens

```bash
curl http://localhost:8080/items
```

### Consultar um item inexistente

```bash
curl http://localhost:8080/items/999
```

Resultado esperado: `404 Not Found`.

**Observação para Windows PowerShell:** caso o comando `curl` apresente problemas, utilize `Invoke-RestMethod`:

```powershell
Invoke-RestMethod -Method POST `
-Uri http://localhost:8080/items `
-ContentType "application/json" `
-Body '{"name":"teste"}'
```

### Mecanismos de observabilidade

A aplicação possui mecanismos básicos de observabilidade:

- **Health Check:** endpoint `/health` para verificar a disponibilidade da API.
- **ILogger:** registra eventos de criação e remoção de itens.
- **Logs de aviso:** registra tentativas de consulta ou remoção de identificadores inexistentes.

Para visualizar os logs:

```bash
docker compose logs
```

Para interromper a aplicação:

```bash
docker compose down
```

---

## Publicação da Imagem — GitHub Container Registry

O pipeline realiza automaticamente a publicação da imagem Docker no GitHub Container Registry (GHCR).

**Imagem publicada:**

`ghcr.io/rafaelvaz-arch/projeto-integracao-devops`

**Pacote no GitHub:**

https://github.com/rafaelvaz-arch/projeto-integracao-devops/pkgs/container/projeto-integracao-devops

### Tags utilizadas

Cada publicação na branch `main` gera duas identificações para a imagem:

| Tag | Finalidade |
|---|---|
| `latest` | Identifica a versão mais recente publicada. |
| SHA do commit | Identifica uma versão específica e imutável do código. |

A utilização do SHA permite rastrear versões e realizar rollback de maneira controlada.

---

## Deploy e Rollback por Tag SHA

O projeto permite retornar a uma versão anterior utilizando a identificação SHA do commit.

Para realizar o rollback:

1. Acesse o GitHub Container Registry.
2. Abra o pacote `projeto-integracao-devops`.
3. Consulte as versões publicadas.
4. Copie o SHA da versão desejada.
5. Altere a imagem no arquivo `docker-compose.yml`.

Exemplo:

```yaml
image: ghcr.io/rafaelvaz-arch/projeto-integracao-devops:de6395615a9cc219059970a062f15d6e52f84579
```

Depois, execute:

```bash
docker compose pull

docker compose up -d
```

### Versões utilizadas na demonstração

| Versão | Tag SHA | Origem |
|---|---|---|
| Anterior | `de6395615a9cc219059970a062f15d6e52f84579` | Merge do PR #4 |
| Atual | `d11990bd886c00f5059a7f149d8fe3dc04b5b31a` | Merge do PR #5 |

---

## Práticas DevSecOps Implementadas

O projeto incorpora práticas de segurança durante o desenvolvimento e a entrega da aplicação:

- **Análise de dependências (SCA):** identificação de vulnerabilidades conhecidas nos pacotes NuGet.
- **Container Scan:** utilização do Trivy para analisar vulnerabilidades na imagem Docker.
- **Multi-stage Build:** redução da superfície de ataque da imagem final.
- **Usuário não-root:** execução do contêiner sem privilégios administrativos.
- **Gerenciamento de credenciais:** utilização do `GITHUB_TOKEN` para autenticação no GHCR.
- **Versionamento por SHA:** rastreabilidade das imagens publicadas.

---

## Evidências do Pipeline — GitHub Actions

Durante a demonstração, foi realizada uma falha controlada para comprovar o funcionamento das validações automáticas.

### Execuções registradas

| Evidência | Link |
|---|---|
| Pipeline com falha controlada | [Visualizar execução](https://github.com/rafaelvaz-arch/projeto-integracao-devops/actions/runs/47550938203) |
| Pipeline após correção | [Visualizar execução](https://github.com/rafaelvaz-arch/projeto-integracao-devops/actions/runs/47553423626) |
| Execução relacionada ao PR | [Visualizar execução](https://github.com/rafaelvaz-arch/projeto-integracao-devops/actions/runs/47554421724) |

### Explicação da falha controlada

**Causa:**

Foi realizada uma alteração proposital na asserção de um dos testes automatizados do arquivo `ItemsApiTests.cs`, simulando uma falha na validação de uma regra de negócio.

**Identificação:**

O pipeline identificou o problema durante a etapa de execução dos testes automatizados, apresentando no relatório do xUnit a divergência entre o resultado esperado e o resultado obtido.

**Correção:**

Foi realizado um novo commit na mesma branch, restaurando a asserção correta.

Após a correção, o pipeline foi executado novamente e finalizado com sucesso, permitindo a continuidade do processo de aprovação e integração do Pull Request.

Essa demonstração comprovou que o pipeline consegue identificar falhas automaticamente e impedir a integração de alterações que não atendam aos critérios de validação.

---

## Considerações Finais

O projeto permitiu aplicar conceitos fundamentais de DevOps e DevSecOps em um cenário prático de desenvolvimento de software.

Por meio da integração entre GitHub, GitHub Actions, xUnit, Docker, GHCR e Trivy, foi possível automatizar processos de compilação, testes, análise de segurança, empacotamento e publicação da aplicação.

Além disso, a utilização de branches, Pull Requests, Code Review e versionamento por SHA demonstrou a importância da colaboração, rastreabilidade e controle de qualidade durante o desenvolvimento.

O resultado é um fluxo automatizado que proporciona maior confiabilidade, segurança e organização no ciclo de vida da aplicação.

---

**Projeto acadêmico — Disciplina de Integração DevOps.**

Desenvolvido por **Larissa Vargas Moreira** e **Rafael Machado Alves Vaz**.
