# Robot Escape

Projeto acadêmico de jogo 3D desenvolvido em Unity e C#. O conceito é uma aventura curta em que um pequeno robô explora uma fábrica abandonada, coleta baterias e tenta alcançar a saída.

> **Estado atual:** as contribuições das branches de personagem e áudio/animação já estão integradas nesta cópia local. `SampleScene` contém o robô, a câmera, três baterias, objetos de mecânica, áudio e a porta animada. Ainda faltam o piso e o percurso industrial, o HUD e as telas finais; a partida completa não está pronta para jogar do início ao fim.

## Requisitos

- Unity **6000.3.25f1 LTS** (versão registrada no projeto).
- Git, para clonar o repositório.
- Windows ou outra plataforma compatível com a versão instalada da Unity.

## Como abrir

1. Clone o repositório:

   ```bash
   git clone https://github.com/gabrielpereirarodrigues01b/RobotEscape.git
   ```

2. Abra o Unity Hub e escolha **Add/Open project**.
3. Selecione a pasta clonada `RobotEscape` e abra com Unity 6000.3.25f1 LTS.
4. No Editor, as cenas disponíveis são `Assets/Scenes/MainMenu.unity` e `Assets/Scenes/SampleScene.unity`.

As duas cenas estão listadas no Build Settings. Não há build executável incluída no repositório; a apresentação pode ser feita pelo Editor.

## Conceito e regras planejadas

- Explorar uma fase curta de fábrica abandonada.
- Coletar três baterias; cada uma prevê 100 pontos.
- Liberar a porta de saída após coletar todas as baterias.
- Empurrar caixas para superar um caminho bloqueado.
- Evitar buracos e outras áreas perigosas.
- Vencer ao alcançar a saída; perder ao entrar em perigo ou cair.
- Permitir reiniciar após vitória ou derrota.
- Movimento previsto: WASD ou setas do teclado.

Essas regras descrevem o planejamento. A pontuação final ainda precisa ser alinhada: o `GameManager` também prevê bônus de 500 pontos ao vencer, enquanto o planejamento indica 300 pontos pelas três baterias.

## Organização do projeto

```text
Assets/
  Animations/           Clip e Animator Controller da porta
  Audio/                Música e efeitos sonoros
  Editor/               Ferramenta de configuração do personagem
  Materials/            Materiais da fase e dos itens
  Prefabs/              Prefab reutilizável de bateria
  Scenes/               Cenas MainMenu e SampleScene
  Scripts/              Menu, jogador, câmera e gameplay
    Gameplay/           Baterias, GameManager, porta, saída, perigos,
                        placa de pressão, portão e ferramentas do Editor
    Player/             Movimento e acompanhamento da câmera
  UI/                   Recursos visuais do menu
Packages/               Dependências da Unity
ProjectSettings/        Configuração do projeto e cenas de build
GDD_ROBOT_ESCAPE.md      GDD, requisitos, créditos e roteiro de playtest
GUIA_GABRIEL_NOGUEIRA.md Guia de integração das mecânicas
```

## Scripts de gameplay

| Script | Responsabilidade prevista |
|---|---|
| `GameManager.cs` | Estado da partida, baterias, pontos, vitória, derrota e reinício. |
| `Battery.cs` | Detectar coleta, atualizar o jogo e remover a bateria. |
| `ExitDoor.cs` | Liberar a porta após a coleta das baterias. |
| `ExitZone.cs` | Verificar a chegada do jogador e disparar a vitória. |
| `HazardZone.cs` | Detectar perigo e disparar a derrota. |
| `PressurePlate.cs` | Reagir a jogador ou objeto físico sobre a placa. |
| `MovingGate.cs` | Abrir ou fechar um portão por evento. |
| `PlayerUtils.cs` | Reconhecer o jogador pela tag `Player`. |
| `PlayerMovement.cs` | Mover e girar o robô usando Rigidbody e teclado. |
| `CameraFollow.cs` | Acompanhar o jogador com a câmera principal. |
| `LoadingController.cs` | Exibir o loading e trocar para a cena de jogo. |
| `RobotEscapeMechanicsTools.cs` | Criar e verificar objetos de mecânica no Editor. |
| `PlayerSetup.cs` | Configurar jogador, Rigidbody e câmera pelo menu do Editor. |

## Pendências principais

- Construir o piso e o percurso industrial para sustentar o jogador e os desafios.
- Integrar o HUD com pontuação/progresso e as telas de vitória/derrota com reinício.
- Conferir as transições do menu e as mecânicas dentro da Unity.
- Confirmar fontes, autoria e licenças do áudio e dos recursos importados para o menu.
- Alinhar a pontuação final e conferir o fluxo de retorno ao menu.
- Executar o roteiro de playtests depois que houver uma versão jogável.

Consulte o [GDD e checklist do projeto](GDD_ROBOT_ESCAPE.md) para o estado detalhado dos requisitos, créditos e testes pendentes.

## Equipe

- Gabriel Gama — áudio e animações
- Gabriel Nogueira — mecânicas e interações
- Gabriel Pereira — interface e pontuação
- Heraldo — cenário, física e integração visual
- Lucas Lozano — personagem, câmera e controles
- Lucas Melo — documentação, organização e testes

## Créditos

O GDD registra os créditos confirmados e as fontes/licenças ainda pendentes. O comentário do menu cita um painel “Como Jogar” importado do ApexGP; o pacote e seus termos de uso precisam ser identificados.
