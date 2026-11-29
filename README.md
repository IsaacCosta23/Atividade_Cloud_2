# Cloud Sprint

Quadro de tarefas acadêmicas com aplicação em contêiner, integração contínua no GitHub Actions e entrega contínua no Render.

**Faculdade ESUDA · Cloud Computing · Atividade prática 2, II unidade**  
**Professor:** João Freire Abramowicz  
**Equipe:** Isaac Costa, Helton Santos e Altamir Martins

## Aplicação

O Cloud Sprint permite criar, editar e excluir tarefas, atribuir responsáveis e prioridades, alterar a situação, buscar pelo título e filtrar por integrante. O resumo mostra total, tarefas em andamento, concluídas e percentual de conclusão. Também é possível exportar um backup JSON.

Os dados ficam no `localStorage` de cada navegador. **Não existe banco de dados compartilhado, autenticação ou sincronização entre integrantes.** Os cartões iniciais são exemplos ilustrativos. Essa escolha mantém a aplicação simples e evita depender do disco efêmero do plano gratuito. O escopo da atividade admite um site simples.

## Execução local

Requer Node.js 24 ou superior. Não há pacotes npm externos para instalar.

```sh
npm start
# http://localhost:3000
npm run check
npm test
```

Para executar em Docker:

```sh
docker build -t cloud-sprint .
docker run --rm -p 3000:3000 cloud-sprint
```

O servidor escuta em `0.0.0.0` e usa `PORT`, com padrão `3000`. A imagem usa Node.js 24 Alpine e executa com o usuário `node`, sem privilégios de root.

## Arquitetura

```mermaid
flowchart TD
    A["Equipe: commits reais"] --> B["GitHub: branch main"]
    B --> C["GitHub Actions: testes JavaScript e HTTP"]
    C --> D{"Testes e contêiner aprovados?"}
    D -->|Não| E["Deploy bloqueado"]
    D -->|Sim| F["Render: build Docker e deploy"]
    F --> G["HTTPS público: aplicação Node.js"]
    H["Navegador do usuário"] --> G
    H --> I["localStorage: tarefas locais"]
```

O GitHub Actions testa a aplicação e constrói/executa uma imagem para validação. O Render **reconstrói a imagem a partir do mesmo commit**, usando o mesmo Dockerfile. Não existe transferência de imagem por um registry neste projeto. A tag base `node:24-alpine` pode receber atualizações, portanto o fluxo garante o mesmo código e receita, não o mesmo digest de imagem.

## Pipeline CI/CD

1. Um push na `main` ou um pull request inicia `.github/workflows/ci.yml`.
2. O job `test` valida a sintaxe e executa 16 testes da lógica e das rotas, com requisições injetadas no handler real para não depender de portas locais.
3. O job `container`, dependente do anterior, constrói a imagem Docker, inicia o contêiner e verifica HTTP, commit e execução sem root.
4. Quando conectado pelo provedor GitHub, o Render usa `autoDeployTrigger: checksPass` do `render.yaml` para publicar apenas após os checks passarem. Falhas impedem a nova publicação.
5. O Render verifica `/health`. `/api/status` informa versão e SHA de `RENDER_GIT_COMMIT`, permitindo comparar o deploy com o código.
6. O workflow manual `Verificar deploy público` confere URL HTTPS, saúde e SHA completo após a publicação. Ele serve como verificação adicional e não é responsável por disparar o CD.

**Atenção:** CI verde comprova integração. O deploy precisa também aparecer como `Live` no Render, e a URL pública deve responder com o SHA esperado. A criação inicial do serviço é uma etapa de provisionamento. Demonstre a automação com um novo commit depois de conectá-lo.

## Deploy no Render

Siga [o guia de configuração](docs/CONFIGURACAO.md). O Blueprint cria um único Web Service Docker no plano `free`, com health check em `/health`. Conecte a conta GitHub no Render, selecione este repositório e confira `After CI Checks Pass`. **Informar apenas a URL de um repositório público não habilita auto-deploys.**

[Abrir configuração no Render](https://dashboard.render.com/select-repo?type=blueprint)

Não são necessários tokens de nuvem no código nem no GitHub Actions neste desenho. A autorização fica na integração GitHub/Render. Se outra arquitetura passar a usar credenciais, use GitHub Secrets ou variáveis protegidas, nunca arquivos versionados.

## Estrutura

```text
.github/workflows/ci.yml                 testes e validação Docker
.github/workflows/verify-production.yml  verificação manual da URL e commit
public/                                 interface e lógica do quadro
server.js                               servidor HTTP e health check
test/                                   16 testes automatizados
Dockerfile                              imagem da aplicação
render.yaml                             infraestrutura como código
docs/                                   configuração, roteiro e divisão de tarefas
```

## Participação e apresentação

- [Divisão de tarefas e contribuição individual](docs/EQUIPE.md)
- [Roteiro para demonstração de 3 a 5 minutos](docs/ROTEIRO.md)
- [Critérios e checklist de entrega](docs/ENTREGA.md)

Todos devem estudar o projeto inteiro. Cada integrante precisa realizar e enviar sua própria contribuição real. A presença do nome na interface ou neste README não substitui um commit individual. O projeto não cria commits em nome de colegas.

## Custos e encerramento

O Blueprint define o plano gratuito. Confira o resumo antes de criar recursos e não altere para plano pago. No painel de uso/faturamento, acompanhe os limites, habilite notificações disponíveis e configure limite de gastos se a conta oferecer essa opção. Evite cadastrar cartão para esta atividade. Se houver cartão ou recursos pagos na conta, revise os limites de cobrança e seus alertas antes de publicar.

O serviço gratuito pode hibernar após 15 minutos sem acesso e demorar cerca de um minuto para retornar. Abra o site antes da apresentação e mantenha-o disponível durante a avaliação. Após a avaliação, exclua o serviço no Render e confira se nenhum recurso pago permanece ativo. Excluir apenas o repositório não encerra a infraestrutura.

## Referências oficiais

- [GitHub Actions](https://docs.github.com/en/actions)
- [Render: deploys e integração com checks](https://render.com/docs/deploys)
- [Render: especificação do Blueprint](https://render.com/docs/blueprint-spec)
- [Render: limites do plano gratuito](https://render.com/docs/free)
- [Dockerfile](https://docs.docker.com/reference/dockerfile/)
- [Node.js: test runner](https://nodejs.org/api/test.html)
