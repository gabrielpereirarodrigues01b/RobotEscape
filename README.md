# Robot Escape

Projeto acadêmico de jogo 3D desenvolvido em Unity e C#. O conceito é uma aventura curta em que um pequeno robô explora uma fábrica abandonada, coleta baterias e tenta alcançar a saída.

> **Estado atual:** o projeto Unity abre no Editor, mas a fase ainda está em desenvolvimento e não há uma partida completa pronta para jogar ou testar. Os scripts de mecânicas são componentes preparados para integração; sua presença não significa que estejam ligados a uma fase funcional.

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

Essas regras descrevem o planejamento. A pontuação final ainda precisa ser alinhada: o `GameManager` também prevê bônus de 500 pontos ao vencer, enquanto o planejamento indica 300 pontos pelas três baterias.

## Organização do projeto

```text
Assets/
  Scenes/              Cenas MainMenu e SampleScene
  Scripts/             Script do menu e mecânicas de gameplay
    Gameplay/           Baterias, GameManager, porta, saída, perigos,
                        placa de pressão, portão e utilitário do jogador
  Settings/             Configurações de renderização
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

## Pendências principais

- Integrar o controle do robô e definir os comandos.
- Montar a fase, o personagem e os desafios no Editor.
- Ligar os scripts aos objetos e confirmar colisores e Rigidbody 3D.
- Criar o HUD e as telas de vitória/derrota com reinício.
- Adicionar e creditar música, efeitos sonoros e animação.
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

Os créditos e as licenças dos recursos devem ser preenchidos no GDD conforme os modelos, sons, texturas e outros assets forem integrados. Não há nesta versão uma lista confirmada de recursos externos.
