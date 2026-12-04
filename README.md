# Robot Escape

Projeto acadêmico de jogo 3D em Unity e C#. Um pequeno robô preso numa fábrica abandonada precisa coletar baterias, empurrar caixas até placas de pressão e desviar de pisos elétricos e lasers para chegar à saída. São três fases, cada uma maior e mais difícil que a anterior.

> **Estado atual (04/12/2026):** jogo completo do menu à Fase 3, com HUD, pausa, vitória, derrota, reinício, pontuação acumulada entre as fases e telas de carregamento. O GDD completo está em [`Docs/GDD_Robot_Escape.pdf`](Docs/GDD_Robot_Escape.pdf).

## Requisitos

- Unity **6000.3.25f1 LTS** (Universal Render Pipeline, Input System).
- Git com **Git LFS** (texturas, áudio e o PDF do GDD ficam no LFS).

## Como abrir e jogar

1. Clone o repositório e baixe os arquivos do LFS:

   ```bash
   git clone https://github.com/gabrielpereirarodrigues01b/RobotEscape.git
   cd RobotEscape
   git lfs pull
   ```

2. No Unity Hub, **Add/Open project** e abra a pasta com a Unity 6000.3.25f1.
3. Abra `Assets/Scenes/MainMenu.unity`, aperte **Play** e clique em **JOGAR**.

Ordem das cenas no Build Settings: `MainMenu`, `SampleScene` (Fase 1), `Fase2`, `Fase3`.

### Build para Windows

Menu **Robot Escape › Gerar Build do Jogo (Windows)**. O executável é gerado em `Builds/RobotEscape/RobotEscape.exe`. A pasta `Builds/` fica fora do Git.

## Controles

| Tecla | Ação |
|---|---|
| `W A S D` ou setas | Mover o robô |
| `P` ou `ESC` | Pausar e continuar |
| `ENTER` | Próxima fase (na tela de vitória) |
| `R` | Reiniciar a fase (a qualquer momento) |
| Mouse | Botões dos menus |

Os comandos também aparecem no jogo, em **Opções › Comandos**.

## Regras e pontuação

- Em cada fase, colete **todas as baterias** (3, 4 e 5) para destravar a porta de saída e entre na sala de saída ao norte.
- Derrota: cair num fosso, pisar no piso elétrico ligado ou encostar num laser.
- Caixas **laranja** (e as de madeira da Fase 1) se movem com física; as **azuis de topo listrado** são cenário fixo.
- Cada bateria vale **100 pontos**. Ao escapar, a fase dá um bônus de **500, 750 e 1.000** pontos. Máximo da partida: **3.450**.
- A pontuação das fases concluídas é guardada e somada no HUD.

## Fases

| Fase | Desafios |
|---|---|
| 1 · Setor de Carga | Caixa na placa abre o depósito; corredor com área perigosa; ponte sobre o fosso. |
| 2 · Linha de Montagem | Labirinto elétrico; corredor que pisca (pontas juntas, meio alternado, vãos de 2,5 m); caminho em L com caixa; corredor de alta tensão com a segunda caixa. |
| 3 · Núcleo do Reator | Lasers que varrem a sala; bateria dentro do anel giratório do reator; caixa A abre a jaula da caixa B, que abre o cofre; ponte com laser; onda de pulsos que vai e volta; laser final. |

## Organização do projeto

```text
Assets/
  Animations/          Clip e Animator Controller da porta (Gabriel Gama)
  Art/Fabrica/         Materiais, texturas, malhas e pós-processamento da fábrica
  Audio/               Música do menu, efeitos, ambiente da fábrica e sons do robô
  Editor/              Ferramentas do menu "Robot Escape" (montagem das cenas, testes, build)
  Heraldo Fagundes/    Cena e materiais originais do Heraldo (referência, fora do Build Settings)
  Prefabs/             Battery e Crate
  Scenes/              MainMenu, SampleScene (Fase 1), Fase2 e Fase3
  Scripts/
    Audio/             RobotAudio (sons do robô)
    Gameplay/          GameManager, bateria, porta, saída, perigos, placa e portão
    Levels/            LevelFlow, HazardBlinker e HazardMover (Fases 2 e 3)
    Player/            Movimento e câmera
    UI/                HUDController
    Visual/            Luzes que pulsam
  UI/                  HUDCanvas, placa 9-slice e fundos do menu
Docs/                  GDD em PDF
GDD_ROBOT_ESCAPE.md    Registro vivo do GDD, requisitos e testes
GUIA_GABRIEL_NOGUEIRA.md Guia de integração das mecânicas
```

## Ferramentas do Editor (menu **Robot Escape**)

| Item | O que faz |
|---|---|
| Configurar Personagem - Lucas Lozano | Cria e configura o robô e a câmera na Fase 1. |
| Montar mecânicas na cena aberta / Verificar vínculos das mecânicas | Cria e confere GameManager, baterias, porta, perigos, placa e portão. |
| Montar Cenário da Fábrica (Heraldo) | Reconstrói cenário, iluminação e visual da Fase 1. |
| Criar HUD e Telas de Fim - Gabriel Pereira | Reconstrói o prefab do HUD e coloca na cena aberta. |
| Criar Fases 2 e 3 - Gabriel Pereira | Gera as cenas Fase2 e Fase3 e atualiza a Fase 1 e o MainMenu. |
| Ajustar Áudio, Menu e Porta - Gabriel Pereira | Música só no menu, ambiente e sons do robô nas fases, painel de comandos, loading de 8 s. |
| Gerar Build do Jogo (Windows) | Gera o executável em `Builds/RobotEscape`. |
| Testes (Play Mode) | Leva o robô a pontos da fase, coleta bateria e vence a fase (só no Editor). |

## Scripts principais

| Script | Responsabilidade |
|---|---|
| `PlayerMovement` · `CameraFollow` | Movimento com Rigidbody e Input System; câmera que segue o robô. |
| `GameManager` | Estado da partida, baterias, pontos, vitória, derrota, reinício e volta ao menu. |
| `Battery` · `ExitDoor` · `ExitZone` | Coleta, porta animada e zona de saída. |
| `PressurePlate` · `MovingGate` · `HazardZone` | Placa de pressão, portão e perigos. |
| `HazardBlinker` · `HazardMover` | Piso elétrico que liga e desliga (inclusive em onda) e lasers em movimento. |
| `LevelFlow` · `HUDController` | Ordem das fases, pontuação acumulada, HUD, pausa, vitória, derrota e transição. |
| `MainMenu` · `LoadingController` | Menu, volume salvo e carregamento da fase com no mínimo 8 s. |
| `RobotAudio` | Motor e bipes do robô, mais altos que o ambiente da fábrica. |

## Equipe

- Gabriel Gama — áudio e animações
- Gabriel Nogueira — mecânicas e interações
- Gabriel Pereira — interface, pontuação e Fases 2 e 3
- Heraldo Fagundes — cenário, física e integração visual
- Lucas Lozano — personagem, câmera e controles
- Lucas Melo — documentação, organização e testes

## Créditos

- Programação, cenas e documentação: equipe Robot Escape.
- Texturas da fábrica, imagens da interface, ambiente da fábrica e sons do robô: gerados para este projeto, com apoio do Claude (Anthropic).
- Música do menu e efeitos de coleta e da porta: selecionados por Gabriel Gama (origem e licença a registrar).
- Botão e painéis do menu: reaproveitados do projeto ApexGP, de Gabriel Pereira.
- Fontes: Montserrat Black e Archivo Black (SIL Open Font License).
- Unity 6, URP, TextMesh Pro e Input System (Unity Technologies).

Detalhes na seção de créditos do [GDD](Docs/GDD_Robot_Escape.pdf).
