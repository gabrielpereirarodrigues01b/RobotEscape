# Robot Escape — GDD vivo e acompanhamento

**Responsável pela documentação e QA:** Lucas Melo

**Versão do registro:** 2.3 — 04/12/2026

**Projeto:** Unity 6000.3.25f1 LTS, C#, URP, jogo 3D

**Documento completo:** [`Docs/GDD_Robot_Escape.pdf`](Docs/GDD_Robot_Escape.pdf) (história, decisões de design, sistemas, telas, prints e mapas). Este arquivo resume o estado do projeto e acompanha requisitos e testes.

**Status:** jogo completo do menu à Fase 3. A apresentação foi feita em 03/12/2026; depois dela entraram os ajustes de 04/12 registrados na seção 7.

**Jogar no navegador:** [Robot Escape no Unity Play](https://play.unity.com/en/games/d3d87b68-b17e-4144-9bbe-9dc0315e77d7/robot-escape)

## 1. Conceito e escopo

Robot Escape é um jogo 3D curto de exploração e quebra-cabeça. Um robô preso numa fábrica abandonada coleta todas as baterias de cada fase para destravar a porta de saída e escapar. São três fases, cada uma maior e mais difícil que a anterior.

- **Dentro do escopo:** menu com opções e comandos, tela de carregamento, três fases com progressão, HUD, pausa, vitória, derrota, reinício e pontuação acumulada.
- **Fora do escopo:** multiplayer, inimigos com IA, inventário, salvamento de progresso, diálogos e modelos 3D importados.

## 2. Integrantes e responsabilidades

| Integrante | Área | O que fez no jogo |
|---|---|---|
| Gabriel Pereira | Interface, pontuação e fases | Menu (volume, comandos, loading), HUD, vitória, derrota, pausa, pontuação acumulada, transição entre fases, Fases 2 e 3 e ajustes finais de áudio. |
| Gabriel Nogueira | Mecânicas e interações | GameManager, bateria, porta e zona de saída, placa de pressão, portão, áreas de perigo e verificação das mecânicas. |
| Lucas Lozano | Personagem e câmera | Movimento com Rigidbody e Input System, rotação suave e câmera que segue o robô. |
| Gabriel Gama | Áudio e animação | Música, efeitos de coleta e da porta e animação da porta (Animator e Animation Clip). |
| Heraldo Fagundes | Cenário, física e visual | Fábrica, caixas com Rigidbody (prefab), fossos e pontes, materiais, texturas e iluminação. Cena original em `Assets/Heraldo Fagundes`. |
| Lucas Melo | Documentação e testes | GDD, README, integração das branches, checklist dos requisitos e plano de testes. |

**Ponto administrativo:** o guia da disciplina fala em equipes de até cinco pessoas e o grupo tem seis. Confirmar com o professor como registrar a equipe, mantendo os créditos reais.

## 3. Jogabilidade, regras e pontuação

**Core loop:** explorar → resolver o desafio → coletar a bateria → pontuar → repetir → porta abre → escapar → próxima fase.

| Tecla | Ação |
|---|---|
| `W A S D` ou setas | Mover o robô |
| `P` ou `ESC` | Pausar e continuar |
| `ENTER` | Próxima fase (na tela de vitória) |
| `R` | Reiniciar a fase a qualquer momento |

- **Vitória:** entrar na zona de saída com todas as baterias (3, 4 e 5). Sem elas, a porta continua trancada.
- **Derrota:** cair num fosso, pisar no piso elétrico ligado ou encostar num laser. A tela mostra o motivo.
- **Caixas:** laranja (e madeira na Fase 1) se movem; azuis de topo listrado são fixas. Caixa na placa abre o portão; nas Fases 2 e 3 a placa trava aberta.
- **Pontuação:** 100 por bateria e bônus de vitória de 500, 750 e 1.000. Máximo: 800, 1.150 e 1.500 por fase, 3.450 na partida. A pontuação só é guardada ao passar de fase, então reiniciar não soma duas vezes.

## 4. Fases

| | Fase 1 · Setor de Carga | Fase 2 · Linha de Montagem | Fase 3 · Núcleo do Reator |
|---|---|---|---|
| Tamanho | 24 × 27 m | 30 × 56 m | 40 × 72 m |
| Baterias | 3 | 4 | 5 |
| Caixa e placa | 1 caixa abre o depósito | Caminho em L e corredor elétrico de 4,5 m | Caixa A abre a jaula da caixa B, que abre o cofre |
| Perigo no chão | Área perigosa fixa | Labirinto elétrico e corredor que pisca (vãos de 2,5 m) | Anel giratório do reator e onda de pulsos que vai e volta |
| Novidade | Mecânicas básicas | Piso que liga e desliga, com aviso amarelo | Lasers que varrem a sala |

## 5. Requisitos da disciplina

| # | Requisito | Como o jogo atende | Onde demonstrar |
|---|---|---|---|
| 1 | Controle do personagem e mecânica principal em C# | `PlayerMovement` com Rigidbody; coletar baterias para abrir a saída. | Andar no início de qualquer fase |
| 2 | Interação em C# que altera o estado | Bateria muda contador e pontos; todas abrem a porta; caixa na placa abre o portão. | Coletar bateria; caixa na placa |
| 3 | Pontuação correta, sem duplicar | 100 por bateria + bônus; bateria marcada e destruída; total pelo `LevelFlow`. | HUD e tela de vitória |
| 4 | Colisores 3D bloqueiam chão e obstáculos | BoxColliders em pisos, paredes, muretas e portões; CapsuleCollider no robô. | Andar contra uma parede |
| 5 | Trigger ou colisão com consequência | Bateria (coleta), saída (vitória), perigos (derrota), placa (portão). | Pisar no piso elétrico |
| 6 | Rigidbody em mecânica física | Caixas empurradas até as placas; robô; lasers com Rigidbody cinemático. | Empurrar a caixa laranja |
| 7 | Prefab com duas ou mais instâncias | `Battery.prefab` (12 instâncias), `Crate.prefab` e `HUDCanvas.prefab`. | Hierarchy de qualquer fase |
| 8 | Animation Clip por Animator | Porta com `DoorPanel.controller` e `DoorOpen.anim` (trigger `Open`). | Coletar a última bateria |
| 9 | Música e efeito por evento, com créditos | Música no menu; ambiente e sons do robô nas fases; efeitos de coleta, porta e bipes. | Volume no menu; coletar bateria |
| 10 | Duas cenas com transição | MainMenu, Fase 1, Fase 2 e Fase 3, com carregamento real. | Jogar e Próxima Fase |
| 11 | Menu em Canvas com botão | Jogar, Opções (volume e Comandos) e Sair. | Clicar em Jogar |
| 12 | HUD com pontuação e indicador | BATERIAS x/y, PONTOS, FASE n/3 e mensagens, por eventos. | Coletar uma bateria |
| 13 | Vitória e derrota claras | Telas com resultado, pontos e motivo da derrota. | Cair no fosso; vencer a Fase 1 |
| 14 | Reinício correto | R ou Reiniciar recarregam a fase do zero, mantendo os pontos anteriores. | Perder e apertar R |
| 15 | Dois desafios distintos e adaptação | Caixa e placa, travessias com tempo e precisão; adaptações na seção 7. | Fase 1 e Fase 2 |
| 16 | GDD, créditos e instruções | Este arquivo, o PDF em `Docs/` e o README (com o link do Unity Play). | Entregar com o projeto |

## 6. Créditos de recursos

| Recurso | Autoria e origem | Licença |
|---|---|---|
| Programação e cenas | Equipe Robot Escape (seção 2) | Projeto acadêmico |
| Texturas da fábrica e imagens da interface | Geradas para este projeto, com apoio do Claude (Anthropic) | Originais do projeto |
| Ambiente da fábrica e sons do robô (`Fabrica_Ambiente`, `Robo_Motor`, `Robo_Bip`) | Gerados por código (Python) para este projeto, com apoio do Claude | Originais do projeto |
| Música do menu, efeitos de coleta e da porta | Selecionados por Gabriel Gama | **A registrar pelo integrante** |
| Animação da porta | Gabriel Gama | Original do projeto |
| Botão e painéis do menu | Projeto ApexGP, de Gabriel Pereira | Do próprio autor |
| Fontes | Montserrat Black (interface) e Archivo Black (título) | SIL Open Font License |
| Cena e materiais originais do Heraldo | Heraldo Fagundes (`Assets/Heraldo Fagundes`) | Original do projeto |
| Motor e pacotes | Unity 6, URP, TextMesh Pro e Input System | Termos da Unity |

## 7. Registro de decisões e alterações

| Data | Decisão/alteração | Motivo e efeito |
|---|---|---|
| 02/12/2026 | Cena de jogo padrão `SampleScene` e retorno para `MainMenu`. | Nomes alinhados com o Build Settings. |
| 02/12/2026 | Planejamento consolidado no GDD com o guia da V2. | Checklist segue as 16 exigências da rubrica. |
| 03/12/2026 | Branches `audio-animacoes` e `lucas-lozano-player` integradas; tag `Player` adicionada. | Entraram player, câmera, baterias, áudio, animação e mecânicas. |
| 03/12/2026 | Cenário da fábrica na Fase 1, HUD, telas de fim e menu com loading. | A fase passou a ter percurso, progresso e resultado visíveis. |
| 03/12/2026 | Pontuação definida: 100 por bateria e bônus de 500, 750 e 1.000. | Resolve a divergência entre 300 e 800 pontos e premia as fases difíceis. |
| 03/12/2026 | Fases 2 e 3, progressão entre fases, pausa e transição. | O jogo passou a ter três fases com pontuação acumulada. |
| 03/12/2026 | Cena original do Heraldo adicionada em `Assets/Heraldo Fagundes`. | Mantida como referência, fora do Build Settings; a Fase 1 usa o cenário montado pela ferramenta da fábrica. |
| 04/12/2026 | Porta de saída corrigida (trigger `Open` começava ligado). | A porta abria sozinha. |
| 04/12/2026 | Música só no menu; ambiente e sons do robô nas fases (`RobotAudio`). | O volume dá retorno na hora e o robô fica audível sobre as máquinas. |
| 04/12/2026 | Painel de comandos completo e centralizado; R reinicia a qualquer momento; loading de 8 s. | Faltavam P, ENTER e setas; o jogador tem tempo de ler o objetivo. |
| 04/12/2026 | Corredor da Fase 2 com ritmo fixo e vãos de 2,5 m; corredor da caixa com 4,5 m; caixas de cenário fixas e azuis. | O corredor confundia, a caixa ficava presa e uma caixa de decoração atrapalhava. |
| 04/12/2026 | Fase 3: bateria dentro do anel giratório do reator; onda de pulsos que vai, volta e para. | O reator não tinha objetivo e a onda não deixava voltar. |
| 04/12/2026 | Pontes sem cintilar: grade menos brilhante, filtro trilinear/anisotrópico e MSAA 4x; luzes dos fossos fixas. | A ponte parecia piscar quando a câmera andava. |
| 04/12/2026 | Versão para navegador publicada no Unity Play: nível de qualidade **Web** (MSAA 2x, sem sombras nas luzes extras), compressão Gzip e botão Sair escondido na Web. | Qualquer pessoa joga pelo link, sem instalar; o PC continua com a qualidade cheia. |

## 8. Plano de playtest

Testes no Editor em 03/12 e 04/12/2026; a versão Web foi testada no navegador em 04/12.

| ID | Ação | Resultado esperado | Resultado observado |
|---|---|---|---|
| P01 | Abrir o projeto e iniciar pelo menu. | Menu abre; Jogar carrega a Fase 1 após o loading. | Aprovado |
| P02 | Conferir os controles. | WASD/setas movem; HUD começa em 0 pontos. | Aprovado |
| P03 | Andar no chão e contra obstáculos. | Chão sustenta; paredes e muretas bloqueiam. | Aprovado |
| P04 | Tentar sair antes de coletar as baterias. | Porta fechada e mensagem de aviso. | Aprovado |
| P05 | Coletar uma bateria. | Contador +1, +100 pontos, efeito toca uma vez. | Aprovado |
| P06 | Passar de novo onde estava a bateria. | Sem pontos duplicados. | Aprovado |
| P07 | Desafio da caixa (Fase 1 e Fase 2). | Caixa empurrada até a placa abre o portão. | Aprovado |
| P08 | Perigos que piscam e lasers (Fases 2 e 3). | Ritmo legível, aviso amarelo, derrota com motivo. | Aprovado |
| P09 | Vencer e passar de fase (botão e ENTER). | Transição de 8 s; pontuação acumulada. | Aprovado |
| P10 | Reiniciar após vencer, perder e pelo R. | Estado da fase restaurado. | Aprovado |
| P11 | Pausa com ESC/P. | Jogo congela e continua. | Aprovado |
| P12 | Ouvir o áudio (música no menu, robô mais alto que o ambiente). | Volume muda na hora; sons repetem nos eventos. | **Pendente: conferir com som** |
| P13 | Percorrer as Fases 2 e 3 inteiras jogando, até “Você escapou!”. | Todas as placas, baterias e a saída alcançáveis. | **Pendente** |
| P14 | Build para Windows. | Abre sem erros e roda do menu até a Fase 3. | Build abre sem erros no log; **jogar até a Fase 3 pendente** |
| P15 | Versão Web (Unity Play). | Carrega no navegador e roda do menu até a Fase 3. | Menu e Fase 1 carregam no Chromium; **jogar até a Fase 3 no navegador pendente** |

## 9. Pendências

1. Registrar origem e licença da música e dos efeitos de coleta e da porta (Gabriel Gama).
2. Fazer os testes P12 a P15 e anotar o resultado.
3. Confirmar com o professor o registro da equipe de seis pessoas.
