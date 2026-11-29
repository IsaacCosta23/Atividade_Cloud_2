# Configuração e publicação

## Publicação inicial assistida no Windows

Abra Publicar_Cloud_Sprint_MFA.exe ou Publicar_GitHub.cmd. O publicador usa Git Credential Manager para autenticar IsaacCosta23 pelo navegador, incluindo a confirmação MFA exigida pelo GitHub. Não depende do login do GitHub CLI. Ele executa os testes, prepara o commit, envia para a main e compara o SHA local com o remoto. As configurações de autenticação valem apenas para os comandos dessa execução. PUBLICAR.ps1 também usa o mesmo método. Nenhum deles cria recursos na nuvem ou sobrescreve o histórico remoto à força. Se uma política corporativa bloquear a execução, utilize um ambiente autorizado.

## 1. Verificar o GitHub

Abra https://github.com/IsaacCosta23/Atividade_Cloud_2/actions e selecione a execução mais recente de **CI - testes e contêiner**. Os jobs **Testes da aplicação** e **Build e teste do Docker** devem terminar com sucesso. Abra os steps para explicar o teste e o build. Os resultados também ficam no artifact `resultados-dos-testes`.

## 2. Criar o serviço na conta do Render

1. Entre em https://dashboard.render.com com sua conta.
2. Selecione **New > Blueprint** e conecte sua conta GitHub. Se o Render solicitar permissão, autorize somente este repositório quando essa opção estiver disponível.
3. Escolha `IsaacCosta23/Atividade_Cloud_2`, branch `main`. O arquivo de configuração é `render.yaml`.
4. Confira o recurso `cloud-sprint-esuda`, tipo **Web Service**, runtime **Docker** e plano **Free**. Não adicione banco ou disco pago.
5. Confira o resumo e crie o Blueprint. Aguarde o build Docker e o status **Live**. A criação inicial pode publicar independentemente de uma mudança de código posterior.
6. Abra **Settings > Auto-Deploy** e confirme **After CI Checks Pass**. O Blueprint usa `autoDeployTrigger: checksPass`.
7. Registre a URL HTTPS exata fornecida pelo painel. O subdomínio depende da disponibilidade e não deve ser presumido.

Se você criar um Web Service manualmente, selecione o repositório pela integração GitHub, **Docker**, **Free**, health check `/health` e **After CI Checks Pass**. Não use **Static Site**, pois a atividade deve demonstrar o contêiner e os endpoints do servidor.

## 3. Demonstrar entrega contínua

1. Faça uma pequena alteração real na interface, por exemplo uma melhoria no texto introdutório.
2. Execute os testes e envie um commit para a `main`.
3. No GitHub Actions, acompanhe `test` e `container`.
4. No Render, mostre o novo deploy automático após os checks. O deploy não deve ser disparado manualmente nessa demonstração.
5. Abra `https://SUA-URL.onrender.com/api/status` e compare `commit` com o SHA completo no GitHub.
6. No workflow **Verificar deploy público**, clique **Run workflow** e informe a URL real e o SHA completo de 40 caracteres. Ele deve confirmar a versão em produção.

## 4. Capturar evidências reais

- GitHub: visão geral da execução bem-sucedida com os dois jobs, nome do repositório e SHA/commit identificável.
- GitHub: step dos testes com 16 aprovações e step de build/teste do contêiner.
- Render: eventos mostrando o deploy automático, commit e status **Live**.
- Aplicação: página funcional com a URL HTTPS pública visível.
- API de status: SHA do deploy para relacionar código e publicação.

Não fotografe tokens, chaves de deploy, senhas ou painéis com dados privados. A captura local deve ser identificada como local e não comprova publicação em nuvem.

## 5. Conferir custos e encerrar

Em **Billing/Usage**, confirme quais recursos existem, as quotas e as notificações. Ajuste limite de gastos quando disponível e registre a configuração que sua conta realmente oferece. Não declare que um alerta existe antes de configurá-lo. Mantenha o serviço durante a avaliação. Depois, exclua o serviço e confira os recursos restantes.

## Problemas comuns

| Sintoma | Verificação e correção |
| --- | --- |
| Site demora para abrir | O plano Free pode hibernar. Aguarde o retorno e abra antes da aula. |
| CI passa e não há deploy | Confirme integração GitHub, branch main e After CI Checks Pass. Uma URL pública de repositório sem integração exige deploy manual. |
| Porta incorreta | O servidor precisa ler PORT e escutar em 0.0.0.0. Este projeto já faz isso. |
| Quadro muda em um PC, mas não em outro | O armazenamento é local em cada navegador. Não existe sincronização. |
| Teste HTTP falha com EACCES em ambiente restrito | A rede local do ambiente de execução pode estar bloqueada. Verifique os mesmos testes no runner do GitHub antes de concluir que é falha do app. |
| Docker não existe no PC | Use o build real do GitHub Actions. Docker Desktop só é necessário para executar o contêiner localmente. |
