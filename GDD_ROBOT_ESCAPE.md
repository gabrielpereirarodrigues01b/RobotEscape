# Robot Escape — GDD vivo e acompanhamento

**Responsável pela documentação e QA:** Lucas Melo

**Versão do registro:** 1.1 — 02/12/2026

**Projeto:** Unity 6000.3.25f1 LTS, C#, jogo 3D

**Base:** planejamento do grupo, Guia de Desenvolvimento da V2 e inspeção dos arquivos do projeto.
**Status:** o projeto abre e executa, conforme confirmação do grupo. A fase ainda não tem conteúdo jogável para testar. Nenhum comportamento da partida está marcado como aprovado.

## 1. Conceito e escopo

Robot Escape é uma aventura curta de plataforma e exploração em 3D. Um pequeno robô está preso em uma fábrica abandonada. Para escapar, explora uma fase, coleta três baterias, empurra caixas, supera obstáculos e alcança a saída.

O escopo é uma fase curta, com começo, desafio, progressão, vitória, derrota e reinício. Fora do escopo: multiplayer, inimigos com IA, inventário, várias fases, equipamentos, salvamento, diálogos e modelagem própria de todos os objetos.

## 2. Integrantes e responsabilidades combinadas

| Integrante | Área principal | Entregas combinadas |
|---|---|---|
| Lucas Melo | Documentação, organização e testes | Manter este GDD, registrar decisões/alterações, organizar créditos, conferir a rubrica e acompanhar os playtests do jogo completo. |
| Lucas Lozano | Personagem | Movimento em C#, câmera e controles, colisões com chão/obstáculos e ajuste da movimentação. |
| Gabriel Pereira | Interface e pontuação | HUD com pontos e baterias, contador, telas de vitória/derrota e botão de reinício. |
| Gabriel Gama | Áudio e animações | Música, efeito de coleta, animação simples do robô ou porta e integração desses recursos. |
| Gabriel Nogueira | Mecânicas e interações | Coleta, porta após três baterias, interação com objetos e condições de vitória/derrota. |
| Heraldo | Cenário, física e integração visual | Construção da fase, caixas com Rigidbody, obstáculos/perigos, prefab e instâncias, materiais/iluminação/organização visual. |

**Ponto administrativo a conferir:** o guia da disciplina estabelece equipes de até cinco, enquanto o planejamento e o README listam seis integrantes. Confirmar com o professor como registrar a equipe; manter os créditos e as contribuições reais corretos.

## 3. Jogador, objetivo e core loop

**Objetivo:** coletar três baterias para liberar a porta e chegar à saída.

**Core loop:** explorar → superar obstáculo/interagir → coletar bateria e pontuar → repetir → liberar saída → escapar.

**Controles:** pendentes de confirmação pelo responsável do personagem. Devem aparecer no menu, em instruções no jogo ou na documentação de execução.

**Desafios previstos:**

1. Caminho bloqueado: empurrar uma caixa para alcançar uma bateria.
2. Área perigosa: atravessar uma região com buracos ou obstáculos para alcançar as demais baterias.

## 4. Regras de jogo planejadas

- São necessárias três baterias para liberar a saída.
- Cada bateria vale 100 pontos; coleta completa = 300 pontos.
- Vitória ao chegar à saída após liberar a porta.
- Derrota ao cair em um buraco ou entrar em uma área perigosa.
- Após vitória ou derrota deve ser possível reiniciar a fase com os estados restaurados.
- A física de uma caixa empurrável deve produzir resposta observável com Rigidbody 3D.

**Divergência de pontuação para decisão do grupo:** o planejamento diz 300 pontos como total das três baterias. `GameManager.cs` também define bônus de 500 pontos ao vencer, o que elevaria o total final a 800. Regra final ainda não foi confirmada; alinhar código, GDD e HUD antes da entrega.

## 5. Requisitos obrigatórios e rubrica da disciplina

O guia da V2 informa cinco critérios positivos, cada um valendo até 2 pontos (20 verificações de 0,5), dois descontos individuais possíveis por perguntas de domínio do código (até −2) e nota zero para quem não apresentar presencialmente o projeto final em 03/12. Build executável é recomendada, mas não obrigatória. A nota considera comportamentos demonstráveis, não apenas componentes no Inspector.

| # | Requisito oficial / verificação | Estado pelo repositório e relato atual | Evidência a obter na versão jogável |
|---|---|---|---|
| 1 | Controle do personagem e mecânica principal em C# | Script de personagem não encontrado em `Assets/Scripts`; o grupo informa que ainda não há fase jogável. | Controlar robô com os comandos documentados; avançar pelo objetivo. |
| 2 | Interação em C# altera estado do jogo | Scripts `Battery`, `ExitDoor`, `ExitZone`, `HazardZone` presentes. | Mostrar coleta/porta/estado alterando durante partida. |
| 3 | Pontuação calculada corretamente em C# sem duplicar evento | `GameManager` implementa pontuação; regra do bônus ainda conflita com o plano. | Coletar e repetir interação; conferir valores e ausência de contagem dupla. |
| 4 | Colisores 3D bloqueiam chão e obstáculo | Configuração da cena jogável não confirmada. | Mostrar chão e obstáculo sólido impedindo passagem. |
| 5 | Trigger/colisão tem consequência real | Scripts preparados; integração na cena não confirmada. | Coletar item ou ativar mecanismo em jogo. |
| 6 | Rigidbody participa de mecânica física real | Scripts de placa existem; montagem e caixa não confirmadas. | Empurrar caixa e observar gravidade/resposta física. |
| 7 | Um prefab com pelo menos duas instâncias usadas | Nenhum prefab de gameplay encontrado na pasta `Assets` examinada. | Mostrar prefab e duas instâncias na cena ou criadas em execução. |
| 8 | Animation Clip integrado por Animator/Animation | Não foram encontrados clips/controllers do jogo na pasta examinada. | Acionar animação e mostrar clip/controller no projeto. |
| 9 | Música e efeito sonoro por evento; créditos externos | Scripts têm campo de som, mas arquivos de áudio não foram encontrados. | Ouvir música e repetir evento sonoro; registrar fonte/licença. |
| 10 | Pelo menos duas cenas com transição funcional | `MainMenu` e `SampleScene` estão no Build Settings. | Fazer transição real do menu para a partida. |
| 11 | Menu Canvas com botão funcional | Cena `MainMenu` e script presentes; botão Jogar foi apontado para `SampleScene`, execução ainda não verificada. | Clicar no botão e observar a partida abrir. |
| 12 | HUD Canvas com pontuação e indicador de estado atualizados | Não foi encontrado script/prefab de HUD. | Mostrar pontuação e baterias/progresso acompanhando os valores reais. |
| 13 | Vitória e derrota alcançáveis com resultados claros | Scripts de estado presentes; telas e integração pendentes. | Alcançar cada resultado por ação normal. |
| 14 | Reinício correto após vitória e derrota | Método `RestartLevel` existe; botões/estados na UI não confirmados. | Reiniciar dos dois resultados e verificar estados sem duplicações. |
| 15 | Dois desafios distintos e adaptação de design da equipe | Planejados; não demonstráveis antes da fase. | Percorrer os desafios e explicar a regra adaptada e seu efeito nas decisões. |
| 16 | GDD atualizado, créditos e instruções de execução | Este documento foi atualizado; fontes de recursos e comandos finais pendentes. | Entregar GDD coerente com jogo final, créditos e instruções reproduzíveis. |

### Critérios agrupados da avaliação

- **Mecânicas e programação (2,0):** controle informado, mecânica principal funcional, interação em C# muda estado, pontuação correta sem duplicação.
- **Física, colisões e reutilização (2,0):** chão/obstáculo bloqueiam, colisão/trigger tem consequência, Rigidbody afeta gameplay, prefab tem duas ou mais instâncias.
- **Cenas, interface e resultados (2,0):** duas cenas em fluxo, botão de iniciar, HUD com pontuação e indicador atualizado, vitória e derrota alcançáveis.
- **Animação, áudio e leitura visual (2,0):** música, efeito ligado a evento e repetível, clip de animação verificável, câmera/materiais tornam elementos reconhecíveis.
- **Game design e jogabilidade (2,0):** adaptação com efeito nas decisões, dois desafios distintos, partida completa sem bloqueio/erro interruptivo, reinícios restauram os estados.

## 6. Auditoria atual do projeto

**Confirmado por inspeção dos arquivos:**

- Projeto Unity 6000.3.25f1 LTS.
- Cenas `Assets/Scenes/MainMenu.unity` e `Assets/Scenes/SampleScene.unity`; ambas aparecem habilitadas em `ProjectSettings/EditorBuildSettings.asset`.
- `Assets/Scripts/MainMenu.cs` carrega `SampleScene` pelo botão Jogar (valor corrigido nesta colaboração).
- Scripts de gameplay encontrados: `GameManager.cs`, `Battery.cs`, `ExitDoor.cs`, `ExitZone.cs`, `HazardZone.cs`, `PressurePlate.cs`, `MovingGate.cs` e `PlayerUtils.cs`.
- O código do `GameManager` configura três baterias, 100 pontos por bateria e bônus de vitória de 500; o nome padrão da cena de menu foi alinhado a `MainMenu`.
- Nenhum asset de gameplay com extensão prefab, FBX/OBJ, WAV/MP3/OGG, Animation Clip ou Animator Controller foi localizado na busca atual em `Assets`.

**Confirmado pelo grupo:** o projeto abre/executa, mas ainda não há conteúdo jogável pronto para testar.

**Não afirmar ainda:** que o menu realmente transita em execução, que scripts estão integrados às cenas, que há HUD, fase, prefab, áudio, animação ou que qualquer mecânica passou em playtest.

## 7. Créditos de recursos

Preencher com a fonte real de cada recurso externo (inclusive licença/termos). Para material criado pelo grupo, indicar autor(es) e ferramenta. Não inventar autoria nem licença.

| Recurso | Criador/autoria | Fonte ou pacote | Licença/termos | Uso no jogo | Verificado por/data |
|---|---|---|---|---|---|
| Robô/personagem | Pendente | Pendente | Pendente | Jogador | Pendente |
| Modelos/objetos da fábrica | Pendente | Pendente | Pendente | Cenário | Pendente |
| Texturas e materiais externos | Pendente | Pendente | Pendente | Cenário/personagem | Pendente |
| Música de fundo | Pendente | Pendente | Pendente | Fase | Pendente |
| Efeito de coleta | Pendente | Pendente | Pendente | Bateria | Pendente |
| Efeitos de porta/perigos | Pendente | Pendente | Pendente | Eventos | Pendente |
| Fonte, ícones e outros | Pendente | Pendente | Pendente | Interface | Pendente |

Se nenhum recurso externo for usado em uma linha, substituir por “não utilizado”; se for autoria do grupo, registrar o integrante responsável.

## 8. Registro de decisões e alterações

| Data | Decisão/alteração | Motivo e efeito |
|---|---|---|
| 02/12/2026 | `MainMenu.cs`: cena de jogo padrão alterada de `Fase1` para `SampleScene`. | `Fase1` não existe nos arquivos; `SampleScene` consta no Build Settings. A transição em execução continua por validar. |
| 02/12/2026 | `GameManager.cs`: cena de retorno padrão alterada de `Menu` para `MainMenu`. | Alinha a navegação com o nome real da cena incluída no Build Settings. Retorno em execução continua por validar. |
| 02/12/2026 | Consolidado no GDD o planejamento do grupo e o guia integral da V2. | Checklist passa a seguir as 16 exigências e a rubrica oficial compartilhada. |
| 02/12/2026 | Registrada divergência: equipe lista seis pessoas, guia limita a cinco. | Confirmar com professor como formalizar a equipe, sem omitir contribuições reais. |
| 02/12/2026 | Registrada divergência de pontuação: 300 planejados versus bônus de 500 no código. | Decidir e alinhar implementação, HUD e GDD. |
| 02/12/2026 | Playtests continuam pendentes. | O grupo confirmou que ainda não existe conteúdo jogável para testar. |

## 9. Plano de playtest — partida completa

**Estado:** preparado, não executado. Preencher resultado observado, data, versão e responsável somente após jogar a versão integrada. Ao falhar, registrar passos para reproduzir, impacto e responsável pela correção.

| ID | Ação | Resultado esperado | Resultado observado |
|---|---|---|---|
| P01 | Abrir projeto e iniciar a partir do menu. | Projeto abre sem erro; botão carrega a fase. | Pendente |
| P02 | Iniciar partida e conferir controles. | Controles informados; robô responde; HUD inicia em 0 pontos e 0/3. | Pendente |
| P03 | Percorrer chão e tocar obstáculo sólido. | Chão sustenta e obstáculo impede passagem. | Pendente |
| P04 | Tentar saída antes de coletar as baterias. | Porta continua bloqueada e informa objetivo; não há vitória. | Pendente |
| P05 | Coletar uma bateria uma vez. | Bateria desaparece, contador +1, pontuação +100, efeito toca uma vez. | Pendente |
| P06 | Voltar à mesma área/tocar novamente onde estava a bateria. | Não duplica coleta nem pontos. | Pendente |
| P07 | Completar o desafio da caixa. | Caixa responde com Rigidbody; caminho/bateria torna-se acessível. | Pendente |
| P08 | Completar o desafio dos perigos. | Jogador consegue atravessar com habilidade; perigos são legíveis. | Pendente |
| P09 | Coletar a terceira bateria. | Contador 3/3; porta abre/libera; feedback visual/sonoro se configurado. | Pendente |
| P10 | Alcançar a saída. | Resultado de vitória inequívoco; pontuação final segue regra acordada. | Pendente |
| P11 | Reiniciar após vencer. | Posição, itens, pontos, porta e estado retornam ao início; sem duplicações. | Pendente |
| P12 | Cair em buraco ou entrar em área perigosa. | Resultado de derrota inequívoco. | Pendente |
| P13 | Reiniciar após derrota. | Todos os estados são restaurados e a partida pode ser jogada de novo. | Pendente |
| P14 | Ouvir música, repetir evento com SFX e acionar animação. | Música permanece durante a fase; efeito repete em novo evento; clip toca corretamente. | Pendente |
| P15 | Jogar do início à conclusão sem interrupção. | Sem travamento, erro que encerre partida ou bloqueio involuntário de progressão. | Pendente |
| P16 | Fazer build, se a equipe optar por disponibilizá-la. | Build abre; se for usada em outro computador, validar lá também. | Opcional / pendente |

## 10. Preparação da apresentação de 03/12

- Apresentação presencial do jogo em execução é obrigatória; o Editor é aceito. Build é recomendada, não obrigatória.
- Disponibilizar projeto-fonte completo e GDD para inspeção.
- Demonstrar controle, interação, pontuação, Rigidbody, prefab com duas instâncias, animação, música/SFX, duas cenas, HUD, vitória, derrota, reinícios e os dois desafios.
- Cada integrante deve conseguir localizar uma funcionalidade em que trabalhou, apontar o evento/condição que a inicia e explicar seu efeito. Podem consultar o projeto e demonstrar o código; não é prova de memorização de sintaxe.
- Confirmar instruções de execução após a integração: versão da Unity, cena inicial e qualquer etapa necessária para abrir o jogo.

## 11. Próximas ações para fechar este GDD

1. Confirmar com o professor a situação da equipe de seis pessoas diante do limite de cinco.
2. Decidir em grupo se a pontuação final é 300 ou 800, então alinhar `GameManager`, HUD e regra escrita.
3. Confirmar nomes finais das cenas: o projeto usa `MainMenu`/`SampleScene` e os valores padrão dos scripts já estão alinhados; validar ambas as transições na Unity.
4. Conforme os colegas integram cada parte, preencher créditos, controles, instruções e estado real do checklist.
5. Iniciar os playtests assim que a fase estiver jogável; manter itens pendentes até a demonstração observada.
