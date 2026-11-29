# Divisão de tarefas e contribuição individual

Esta divisão orienta a participação e a apresentação da equipe. Cada integrante deve revisar e executar sua parte, fazer um commit próprio e compreender o fluxo completo. Ajustem as responsabilidades para refletir o trabalho efetivamente realizado.

| Integrante | Responsabilidade | Contribuição real sugerida | Apresentação |
| --- | --- | --- | --- |
| Isaac Costa | Integração, Docker e nuvem | Revisar Dockerfile e render.yaml, conectar o serviço, validar SHA e documentar a URL pública | Objetivo, arquitetura e deploy |
| Helton Santos | Interface e funcionalidades | Revisar a usabilidade, implementar uma melhoria visual ou funcional, testar no navegador e registrar o resultado | Criar tarefa, filtrar e alterar situação |
| Altamir Martins | Testes e documentação | Acrescentar um teste relevante, revisar a documentação e registrar a evidência da execução | Explicar CI, bloqueio em falha e conclusões |

## Como registrar a participação

1. Isaac adiciona os colegas como colaboradores nas configurações do GitHub, se ainda não tiverem acesso. Cada um aceita o convite na própria conta.
2. Cada integrante clona o repositório e configura nome/e-mail próprios. Não usem a identidade de outro aluno.
3. Cada um cria uma branch, implementa e testa sua alteração, envia o commit e abre um pull request.
4. A equipe revisa e integra o PR. Verifique o CI e o deploy após a integração.
5. Mostrem no histórico os commits reais de cada integrante. Não substituam por commits vazios, nomes adicionados em README ou autoria inventada.

Exemplo de comandos, substituindo a branch por uma descrição da sua alteração:

```sh
git clone https://github.com/IsaacCosta23/Atividade_Cloud_2.git
cd Atividade_Cloud_2
git switch -c melhoria-interface
# editar e testar os arquivos
npm test
git add public/
git commit -m "Melhora a interface do quadro de tarefas"
git push -u origin melhoria-interface
```

## Perguntas que todos devem saber responder

- Qual a diferença entre integração contínua e entrega/deploy contínuo?
- O que o Dockerfile instala e qual processo inicia o contêiner?
- Por que usar PORT e 0.0.0.0 na nuvem?
- Qual teste impede uma versão com erro de ser publicada?
- Como comprovar que o commit publicado é o mesmo que passou pelo pipeline?
- Onde as tarefas ficam salvas e qual a consequência de limpar o navegador?
- Como acompanhar custos e remover o serviço depois da avaliação?
