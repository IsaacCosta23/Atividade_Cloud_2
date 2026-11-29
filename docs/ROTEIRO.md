# Demonstração ao vivo ou vídeo de 4 minutos e 30 segundos

A atividade permite vídeo de 3 a 5 minutos **ou** demonstração ao vivo. Este roteiro usa a demonstração ao vivo como entrega principal. Não há necessidade de um vídeo adicional se essa modalidade for aceita em sala.

| Tempo | Responsável | Tela e ação | Fala sugerida |
| --- | --- | --- | --- |
| 0:00-0:30 | Isaac | Capa e objetivo | Nosso projeto é o Cloud Sprint, um quadro de tarefas. O objetivo da atividade é automatizar a validação e a publicação de uma aplicação em contêiner na nuvem. |
| 0:30-1:00 | Isaac | Diagrama da arquitetura | Os commits entram no GitHub. O Actions valida o código, executa os testes e testa o contêiner. O Render acompanha os checks da main e publica depois da aprovação. |
| 1:00-1:45 | Helton | Aplicação pela URL pública | Criar uma tarefa, escolher integrante e prioridade, mover para concluída e mostrar o progresso. Filtrar pelo responsável e recarregar a página para mostrar persistência local. |
| 1:45-2:45 | Altamir | GitHub Actions da execução real | Mostrar os dois jobs, abrir os testes e o build Docker. Explicar que o segundo job depende do primeiro. Se um teste falhar, o CI reprova e o Render não publica aquela atualização. |
| 2:45-3:30 | Isaac | Render e /api/status | Mostrar o deploy automático, status Live e SHA. Abrir /api/status e relacionar o commit publicado ao que passou nos testes. |
| 3:30-4:00 | Altamir | Segurança, custos e limites | O contêiner executa sem root. Não há credenciais no código. O plano é Free, com acompanhamento de uso. Os dados são locais ao navegador e o serviço pode hibernar. |
| 4:00-4:30 | Todos | Divisão de tarefas e conclusão | Cada integrante explica sua contribuição efetiva e mostra o commit próprio. O projeto demonstra o fluxo do versionamento à publicação com verificação do commit em produção. |

## Preparação

Abra antes da apresentação: slides, repositório/Actions, painel de eventos do Render, aplicação pública e API de status. Deixe os dados de exemplo preparados e confirme que o site responde. Para evitar que o tempo do build consuma a apresentação, dispare um commit real antes de começar e demonstre a execução concluída e seus logs. Também é possível mostrar uma execução em andamento e depois a execução bem-sucedida anterior.

Se o professor pedir uma falha controlada, use um pull request separado, altere temporariamente uma expectativa de teste, mostre o CI reprovando e reverta a alteração. Não quebre a main nem a aplicação durante a avaliação.
