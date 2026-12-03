# Robot Escape — GDD vivo e acompanhamento

**Responsável pela documentação e QA:** Lucas Melo

**Versão do registro:** 1.2 — 03/12/2026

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

**Controles previstos no código:** WASD ou as setas do teclado. Confirmar a instrução visível no menu e validar os comandos em execução.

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
| 1 | Controle do personagem e mecânica principal em C# | `PlayerMovement.cs` está na cena e lê WASD/setas; falta piso de fábrica para ter um percurso. | Confirmar controle em execução depois de montar o cenário. |
| 2 | Interação em C# altera estado do jogo | GameManager, bateria, porta, saída e perigos estão ligados a objetos da cena. | Executar coleta, desbloqueio e resultado dentro da partida. |
| 3 | Pontuação calculada corretamente em C# sem duplicar evento | Código e 100 pontos por bateria estão presentes; bônus de vitória de 500 diverge do plano. | Decidir regra e verificar pontuação em execução sem duplicação. |
| 4 | Colisores 3D bloqueiam chão e obstáculo | Caixa, porta e outros colliders existem; nenhum piso de fábrica foi encontrado em `SampleScene`. | Construir o piso e demonstrar contato com chão e obstáculo. |
| 5 | Trigger/colisão tem consequência real | Triggers de bateria/perigos e eventos da placa ligados ao portão estão serializados na cena. | Demonstrar cada consequência jogando. |
| 6 | Rigidbody participa de mecânica física real | A caixa de teste tem Rigidbody; o movimento do jogador também usa Rigidbody. | Verificar empurrão, gravidade e resposta com piso e obstáculo montados. |
| 7 | Um prefab com pelo menos duas instâncias usadas | `Battery.prefab` tem três instâncias referenciadas em `SampleScene`. | Confirmar instâncias na Hierarchy/Inspector e coletar em jogo. |
| 8 | Animation Clip integrado por Animator/Animation | `DoorPanel.controller` e `DoorOpen.anim` estão referenciados pelo Animator da porta. | Acionar a porta em execução e conferir a animação. |
| 9 | Música e efeito sonoro por evento; créditos externos | Música e dois efeitos estão no projeto; a cena/prefab contém referências. | Ouvir e repetir eventos; completar autoria, origem e licenças. |
| 10 | Pelo menos duas cenas com transição funcional | Menu e fase estão no Build Settings; menu tem fluxo de loading. | Clicar em Jogar e confirmar a transição em execução. |
| 11 | Menu Canvas com botão funcional | Menu Canvas, botão e `LoadingController` estão na cena. | Confirmar clique e carregamento no Editor. |
| 12 | HUD Canvas com pontuação e indicador de estado atualizados | HUD não encontrado em `SampleScene`; eventos do GameManager ainda não alimentam uma interface de jogo. | Integrar HUD e demonstrar atualização de pontos e baterias. |
| 13 | Vitória e derrota alcançáveis com resultados claros | Scripts e zonas estão na cena, mas faltam telas de resultado e um percurso com piso. | Integrar telas, montar percurso e demonstrar os dois resultados. |
| 14 | Reinício correto após vitória e derrota | `RestartLevel` existe; botões de reinício não estão na fase. | Criar controles e validar os estados restaurados. |
| 15 | Dois desafios distintos e adaptação de design da equipe | Caixa/placa/portão e área perigosa estão montados; sem piso não dá para provar o percurso. | Montar cenário, percorrer desafios e explicar a adaptação e decisão do jogador. |
| 16 | GDD atualizado, créditos e instruções de execução | GDD/README existem; créditos de áudio/UI e licença/fonte do painel importado estão pendentes. | Fechar créditos e instruções após confirmar recursos com os autores. |

### Critérios agrupados da avaliação

- **Mecânicas e programação (2,0):** controle informado, mecânica principal funcional, interação em C# muda estado, pontuação correta sem duplicação.
- **Física, colisões e reutilização (2,0):** chão/obstáculo bloqueiam, colisão/trigger tem consequência, Rigidbody afeta gameplay, prefab tem duas ou mais instâncias.
- **Cenas, interface e resultados (2,0):** duas cenas em fluxo, botão de iniciar, HUD com pontuação e indicador atualizado, vitória e derrota alcançáveis.
- **Animação, áudio e leitura visual (2,0):** música, efeito ligado a evento e repetível, clip de animação verificável, câmera/materiais tornam elementos reconhecíveis.
- **Game design e jogabilidade (2,0):** adaptação com efeito nas decisões, dois desafios distintos, partida completa sem bloqueio/erro interruptivo, reinícios restauram os estados.

## 6. Auditoria atual do projeto

**Confirmado por inspeção dos arquivos após integrar as branches do grupo:**

- O repositório está configurado para Unity 6000.3.25f1 LTS; as cenas `MainMenu` e `SampleScene` aparecem no Build Settings.
- `SampleScene` contém jogador com Rigidbody/PlayerMovement, câmera com CameraFollow, GameManager, três instâncias de `Battery.prefab`, caixa física, placa ligada ao portão, perigos e porta de saída.
- A porta tem Animator e clip. Há AudioSource de música e referências aos efeitos de coleta e porta. Os arquivos LFS de áudio foram baixados nesta cópia local.
- `PlayerSetup.cs` e `RobotEscapeMechanicsTools.cs` são utilitários do Editor; as posições sugeridas pela ferramenta de mecânicas são provisórias.
- A cena usava a tag `Player`, mas `TagManager.asset` não a definia. A tag foi adicionada nesta atualização e publicada na `main`.
- A lista de GameObjects de `SampleScene` não contém piso/plataforma de fábrica nem HUD. Sem piso, não há percurso para jogar; sem HUD, progresso e pontuação não são mostrados.
- O menu tem Canvas, opção “Como Jogar” e fluxo de loading. A transição ainda precisa ser confirmada no Editor.

**Confirmado pelo grupo:** o projeto abre no Editor. Isso não confirma que a partida completa esteja jogável.

**Estado dos testes:** nenhum comportamento foi marcado como aprovado em runtime nesta análise; foram inspecionados os arquivos, referências e vínculos serializados.

## 7. Créditos de recursos

Preencher com a fonte real de cada recurso externo (inclusive licença/termos). Para material criado pelo grupo, indicar autor(es) e ferramenta. Não inventar autoria nem licença.

| Recurso | Criador/autoria | Fonte ou pacote | Licença/termos | Uso no jogo | Verificado por/data |
|---|---|---|---|---|---|
| Personagem provisório (cápsula) | Lucas Lozano, conforme PlayerSetup | Primitiva da Unity; confirmar | Termos da Unity | Jogador | Pendente |
| Música de fundo | Gabriel Gama, segundo guia da equipe; confirmar autoria/origem | Pendente | Pendente | Fase | Pendente |
| Efeito de coleta | Gabriel Gama, segundo guia da equipe; confirmar autoria/origem | Pendente | Pendente | Bateria | Pendente |
| Efeito da porta | Pendente | Pendente | Pendente | Porta | Pendente |
| Painel “Como Jogar” importado | Pendente | Comentário em `MainMenu.cs` cita ApexGP; identificar pacote/link exato | Pendente | Menu | Pendente |
| Recursos de interface/TextMesh Pro | Pendente | Assets importados no projeto; verificar fontes/pacotes | Pendente | Menu | Pendente |
| Materiais e demais objetos | Equipe/ferramenta Unity; confirmar responsáveis | `Assets/Materials` e primitivas | Unity ou licença correspondente | Fase | Pendente |

Se nenhum recurso externo for usado em uma linha, substituir por “não utilizado”; se for autoria do grupo, registrar o integrante responsável.

## 8. Registro de decisões e alterações

| Data | Decisão/alteração | Motivo e efeito |
|---|---|---|
| 02/12/2026 | `MainMenu.cs`: cena de jogo padrão alterada de `Fase1` para `SampleScene`. | `Fase1` não existe nos arquivos; `SampleScene` consta no Build Settings. A transição em execução continua por validar. |
| 02/12/2026 | `GameManager.cs`: cena de retorno padrão alterada de `Menu` para `MainMenu`. | Alinha a navegação com o nome real da cena incluída no Build Settings. Retorno em execução continua por validar. |
| 02/12/2026 | Consolidado no GDD o planejamento do grupo e o guia integral da V2. | Checklist passa a seguir as 16 exigências e a rubrica oficial compartilhada. |
| 02/12/2026 | Registrada divergência: equipe lista seis pessoas, guia limita a cinco. | Confirmar com professor como formalizar a equipe, sem omitir contribuições reais. |
| 02/12/2026 | Registrada divergência de pontuação: 300 planejados versus bônus de 500 no código. | Decidir e alinhar implementação, HUD e GDD. |
| 02/12/2026 | Playtests ficaram pendentes naquele momento. | Na data do relato, o grupo ainda não tinha conteúdo jogável para testar. |
| 03/12/2026 | Branches `audio-animacoes` e `lucas-lozano-player` integradas e publicadas na `main`. | Entraram player/câmera, prefab de baterias, materiais, música, efeitos, animação e objetos de mecânica. |
| 03/12/2026 | `SampleScene` combinada com UnityYAMLMerge. | Preservados os objetos de mecânica e jogador; conferidos 85 documentos YAML sem IDs duplicados. |
| 03/12/2026 | Adicionada a tag `Player` em `ProjectSettings/TagManager.asset`. | Corrige a tag usada pela câmera, GameManager e scripts de interação. |
| 03/12/2026 | Identificada ausência de piso e HUD em `SampleScene`. | Sem piso não há percurso demonstrável; sem HUD não aparecem progresso e pontuação. |

## 9. Plano de playtest — partida completa

**Estado:** preparado, não executado. Preencher resultado observado, data, versão e responsável somente após jogar a versão integrada. Ao falhar, registrar passos para reproduzir, impacto e responsável pela correção.

| ID | Ação | Resultado esperado | Resultado observado |
|---|---|---|---|
| P01 | Abrir projeto e iniciar a partir do menu. | Projeto abre sem erro; botão carrega a fase. | Pendente |
| P02 | Iniciar partida e conferir controles. | WASD/setas controlam o robô; HUD inicia em 0 pontos e 0/3. | Pendente |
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

1. Montar piso e percurso industrial em `SampleScene`; posicionar caixa, portão, baterias e perigos sobre esse percurso.
2. Integrar HUD e telas de vitória/derrota com reinício; ligar os eventos do `GameManager` à interface.
3. Decidir em grupo se a pontuação final é 300 ou 800 e alinhar `GameManager`, HUD e GDD.
4. Confirmar as transições do menu e retorno; preencher créditos/fontes/licenças e comparar com o checklist oficial.
5. Executar o playtest completo quando a fase puder ser percorrida e registrar os resultados observados.
