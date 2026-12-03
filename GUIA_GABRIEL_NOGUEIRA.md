# Robot Escape — Mecânicas e Interações (Gabriel Nogueira)

Este guia cobre a minha parte: **coleta das baterias, porta que abre com 3 baterias, interações com objetos do cenário e condições de vitória/derrota**.

## 1. Arquivos

Copiar a pasta `Assets/Scripts/Gameplay/` para dentro do projeto Unity (mesmo caminho).

| Script | O que faz |
|---|---|
| `GameManager.cs` | Guarda o estado do jogo: baterias, pontuação, vitória, derrota, reinício. Dispara eventos para HUD/áudio. |
| `Battery.cs` | Bateria coletável (trigger). Avisa o GameManager, toca som e some. Gira e flutua. |
| `ExitDoor.cs` | Porta de saída trancada. Abre sozinha quando as 3 baterias são coletadas (Animator ou por código). |
| `ExitZone.cs` | Trigger atrás da porta. Com 3 baterias → **vitória**. Sem elas → mensagem de aviso. |
| `HazardZone.cs` | Buraco ou área perigosa. Jogador encosta → **derrota**. |
| `PressurePlate.cs` | Placa de pressão ativada por uma caixa empurrada (interação com o cenário). |
| `MovingGate.cs` | Portão que abre/fecha pelos eventos da placa. |
| `PlayerUtils.cs` | Reconhece o jogador pela tag `Player` (mesmo com collider em objeto filho). |
| `Editor/RobotEscapeMechanicsTools.cs` | Menu **Robot Escape** no editor: monta as mecânicas na cena com 1 clique e verifica os vínculos. |

Projeto em Unity 6000.3 com o Input System novo (a tecla R de reinício usa o Input System). Cenas reais: `MainMenu` (menu) e `SampleScene` (fase).

## 1.1 Jeito rápido: menu Robot Escape (recomendado)

1. Abrir `Assets/Scenes/SampleScene.unity`.
2. Menu **Robot Escape > Montar mecânicas na cena aberta**. Cria (sem duplicar o que já existe):
   - `GameManager`;
   - prefab `Assets/Prefabs/Battery.prefab` + **3 instâncias**;
   - `ExitDoor` (DoorPanel + StatusLight + ExitZone) já com os campos ligados;
   - `DangerArea` (piso vermelho, derrota) e `KillZone` abaixo da fase (queda/buraco, derrota);
   - `PressurePlate` + portão, com On Pressed → `MovingGate.Open` e On Released → `MovingGate.Close`;
   - uma caixa de teste com Rigidbody, só se ainda não houver nenhuma caixa física na cena;
   - materiais em `Assets/Materials`.
   Tudo fica dentro do objeto **"Mecanicas (Gabriel Nogueira)"**. As posições são provisórias: o Heraldo move cada item para o lugar certo da fase.
3. `Ctrl+S` para salvar a cena.
4. Menu **Robot Escape > Verificar vínculos das mecânicas**. Mostra o que está OK, o que falta (problemas) e o que depende dos colegas (avisos). Exemplos: tag `Player`, 3 baterias, prefab, porta ligada, ExitZone, perigos, EventSystem, cenas no Build Settings.

Se preferir montar à mão, siga a seção 2.

## 2. Montagem manual na cena `SampleScene`

### 2.1 Jogador (combinar com o Lucas Lozano)
- O objeto do robô **precisa da tag `Player`**.
- Precisa de `CharacterController` **ou** `Rigidbody` + collider (senão os triggers não disparam).

### 2.2 GameManager
1. `GameObject > Create Empty` → nome `GameManager`.
2. Adicionar `GameManager.cs`.
3. Conferir: Batteries Required = 3, Points Per Battery = 100, Win Bonus = 500 (ou 0, se o grupo decidir pontuação final de 300), Fall Y Limit = -10 (abaixo do chão da fase), Menu Scene Name = `MainMenu`.

### 2.3 Bateria (prefab com 3 instâncias)
1. Criar um `Cylinder` pequeno (escala 0.4, 0.6, 0.4), material amarelo/verde.
2. Trocar o `CapsuleCollider` para **Is Trigger** (ao adicionar o script ele já marca sozinho).
3. Adicionar `Battery.cs`. Arrastar o som de coleta em **Collect Sound** (áudio do Gabriel Gama).
4. Arrastar para `Assets/Prefabs/` → vira o prefab `Battery`.
5. Colocar **3 instâncias** na fase:
   - Bateria 1: atrás da caixa (Desafio 1).
   - Baterias 2 e 3: depois da área com buracos/perigo (Desafio 2).

### 2.4 Porta de saída
Estrutura sugerida:
```
ExitDoor              (ExitDoor.cs)
 ├─ DoorPanel         (Cube 3x4x0.3, BoxCollider normal)  ← porta que bloqueia
 ├─ StatusLight       (Sphere pequena)                     ← vermelha/verde
 └─ ExitZone          (Cube invisível, BoxCollider Is Trigger, ExitZone.cs) ← atrás da porta
```
No `ExitDoor.cs`:
- **Blocking Collider**: o BoxCollider do `DoorPanel`.
- **Animator**: o Animator criado pelo Gabriel Gama (trigger `Open`). *Se não tiver Animator*, deixe vazio e arraste `DoorPanel` em **Door Panel** — a porta sobe por código.
- **Status Light**: o Renderer da `StatusLight`.
- **Open Sound**: opcional.

> Para a animação (requisito 8): Animator Controller com estado `Closed` (padrão) → transição para `Open` com o parâmetro **Trigger `Open`**. O clip `Open` move o `DoorPanel` para cima.

No `ExitZone` remover o `MeshRenderer` (fica invisível).

### 2.5 Buracos e áreas perigosas (Desafio 2)
- **Buraco**: deixar um vão no chão; dentro dele um cubo **sem MeshRenderer**, BoxCollider **Is Trigger**, `HazardZone.cs` com Type = `Pit`.
- **Área perigosa**: cubo achatado vermelho no chão, BoxCollider **Is Trigger**, `HazardZone.cs` com Type = `DangerArea`.
- **Segurança extra**: um cubo gigante com `HazardZone` (Pit) bem abaixo da fase. E o GameManager já dá derrota se o robô passar de Y = -10.

### 2.6 Desafio 1 — caixa + placa (opcional, mas deixa a interação mais clara)
Versão simples (já pedida no planejamento): a caixa com `Rigidbody` (Heraldo) bloqueia o corredor; o jogador empurra e passa.

Versão com placa:
1. Cubo achatado no chão + `BoxCollider` **Is Trigger** com altura ~0.5 (para detectar a caixa em cima) + `PressurePlate.cs`.
2. Portão: cubo bloqueando a passagem da bateria + `MovingGate.cs`.
3. Na `PressurePlate`, em **On Pressed ()** clicar `+`, arrastar o portão e escolher `MovingGate > Open`. Em **On Released ()**, `MovingGate > Close`.
4. A caixa empurrável precisa de `Rigidbody` (não-kinematic).

### 2.7 Build Settings
Já configurado no repositório: **MainMenu** (índice 0) e **SampleScene** (índice 1).

## 3. Integração com os colegas

### Gabriel Pereira (HUD e telas)
Os eventos do GameManager já entregam tudo. Opção 1: ligar pelo Inspector do GameManager. Opção 2: por código:

```csharp
using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] TMP_Text batteryText, scoreText, messageText, loseReasonText;
    [SerializeField] GameObject winPanel, losePanel;

    void Start()
    {
        var gm = GameManager.Instance;
        gm.onBatteriesChanged.AddListener((c, t) => batteryText.text = $"Baterias: {c}/{t}");
        gm.onScoreChanged.AddListener(s => scoreText.text = $"Pontos: {s}");
        gm.onMessage.AddListener(m => messageText.text = m);
        gm.onWin.AddListener(() => winPanel.SetActive(true));
        gm.onLose.AddListener(r => { losePanel.SetActive(true); loseReasonText.text = r; });

        // Valores iniciais (caso o GameManager.Start já tenha rodado):
        batteryText.text = $"Baterias: {gm.BatteriesCollected}/{gm.BatteriesRequired}";
        scoreText.text = $"Pontos: {gm.Score}";
    }
}
```
Botões das telas de vitória/derrota → `OnClick()` → arrastar o objeto **GameManager** → `GameManager.RestartLevel` (ou `GameManager.GoToMenu`).
A cena precisa de um **EventSystem** para os botões funcionarem. A tecla **R** também reinicia após o fim.

### Gabriel Gama (áudio e animação)
- Som de coleta: campo **Collect Sound** no prefab `Battery` (efeito sonoro acionado por evento — requisito 9).
- Animação da porta: Animator com trigger `Open` (ver 2.4).
- Como o jogo pausa no fim (`Time.timeScale = 0`), se a música tiver que continuar, tudo bem: `AudioSource` não é afetado pelo timeScale.

### Heraldo (cenário)
- Caixas: `Rigidbody` não-kinematic. Elas **não** disparam derrota ao cair num buraco (só o Player).
- Hazards e placas: usar os scripts acima.

### Lucas Lozano (personagem)
- Tag `Player` no robô. Ao vencer/perder o jogo pausa (`Time.timeScale = 0`), então o movimento para sozinho se usar `Time.deltaTime`.

## 4. Requisitos que a minha parte cobre

| Req. | Como |
|---|---|
| 2. Interação em C# que altera o estado do jogo | Coleta de bateria → contador → porta abre (`GameManager.CollectBattery`, `ExitDoor.Open`). |
| 3. Pontuação atualizada | +100 por bateria, +500 ao vencer (`onScoreChanged`). |
| 5. Trigger com consequência | `Battery`, `ExitZone` (vitória), `HazardZone` (derrota). |
| 7. Prefab com 2+ instâncias | Prefab `Battery` com 3 instâncias. |
| 12. Indicador de progresso | Evento `onBatteriesChanged` (Baterias 2/3). |
| 13. Vitória e derrota | `GameManager.Win()` / `GameManager.Lose()`. |
| 14. Reinício correto | `RestartLevel()` recarrega a cena e volta `Time.timeScale` a 1; tudo é zerado. |
| 15. Dois desafios | Caixa/placa bloqueando bateria + área com buracos/perigo. |

## 5. Roteiro de testes (para o Lucas Melo)
1. Iniciar pelo Menu → fase carrega, HUD mostra `0/3` e `0` pontos.
2. Ir até a porta sem baterias → mensagem "porta trancada", nada acontece.
3. Pegar 1 bateria → som, some, HUD `1/3`, +100.
4. Pegar as 3 → porta fica verde e abre.
5. Entrar na saída → tela de vitória, pontuação +500, jogo pausado.
6. Reiniciar → tudo volta ao início (baterias, porta, pontos).
7. Cair num buraco / pisar em área perigosa → tela de derrota com o motivo.
8. Reiniciar após derrota → fase volta ao início.
9. Empurrar a caixa para dentro de um buraco → **não** deve dar derrota.
10. Pressionar R após vencer/perder → reinicia.

## 6. Texto para o GDD (seção Mecânicas)

> **Coleta de baterias:** três baterias (prefab com 3 instâncias) estão espalhadas pela fábrica. Ao tocar uma bateria, o robô a coleta, ganha 100 pontos e o HUD mostra o progresso (x/3).
> **Porta de saída:** começa trancada (luz vermelha). Ao coletar a 3ª bateria, a porta é liberada (luz verde) e abre com animação.
> **Vitória:** entrar na área de saída com as 3 baterias (+500 pontos de bônus).
> **Derrota:** cair em um buraco, tocar uma área perigosa ou cair para fora da fábrica.
> **Reinício:** após vitória ou derrota, o botão "Reiniciar" (ou tecla R) recarrega a fase do zero.
> **Interação com o cenário:** caixas físicas podem ser empurradas para liberar caminhos ou pressionar uma placa que abre um portão.

## 7. Roteiro de demonstração das mecânicas (apresentação)

Com a fase integrada (jogando normalmente):
1. **Porta trancada:** ir até a porta sem baterias → luz vermelha, mensagem "Colete as 3 baterias!".
2. **Coleta:** pegar a bateria do Desafio 1 (empurrar a caixa / caixa na placa abre o portão) → HUD 1/3, +100, som.
3. **Desafio 2:** atravessar a área perigosa e pegar as outras duas → 3/3, porta fica verde e abre.
4. **Vitória:** entrar na saída → tela de vitória, pontuação final.
5. **Reinício:** botão Reiniciar (ou R) → tudo volta: 0/3, 0 pontos, porta fechada, baterias de volta.
6. **Derrota:** pisar na área vermelha ou cair → tela de derrota com o motivo → reiniciar de novo.

**Plano B** (se o controle do robô ou a fase não estiverem prontos): em Play Mode, selecionar o `GameManager`, clicar nos **⋮** do componente e usar **Teste: coletar 1 bateria** (3 vezes: a porta abre), **Teste: vencer**, **Teste: perder** e **Teste: reiniciar fase**. O HUD, a porta e as telas reagem igual ao jogo de verdade.

## 8. Créditos da minha parte

Só código próprio (C#) e primitivas da Unity (cubo, esfera, cilindro) com materiais criados no projeto. **Nenhum recurso externo.** O som de coleta e a animação da porta são do Gabriel Gama (créditos com ele).

## 9. Como explicar o código na apresentação

- **Por que um GameManager?** Centraliza o estado (baterias, pontos, Playing/Won/Lost). Os outros scripts só chamam `CollectBattery()`, `Win()` ou `Lose()`. É um *singleton* (`GameManager.Instance`) para qualquer script achá-lo fácil.
- **Eventos (UnityEvent):** o GameManager não conhece o HUD nem a porta; ele só "avisa" (`onBatteriesChanged`, `onAllBatteriesCollected`, `onWin`, `onLose`). Quem quiser reage. Isso deixou o trabalho em grupo independente.
- **Triggers:** `OnTriggerEnter` é chamado pela física da Unity quando o jogador entra num collider marcado como *Is Trigger*. Checamos a tag `Player` para caixas não ativarem nada.
- **Estado `IsPlaying`:** todo método de jogo verifica se a partida ainda está rolando, para não dar vitória e derrota ao mesmo tempo nem contar bateria depois do fim.
- **Reinício:** `SceneManager.LoadScene` recarrega a cena; como nada usa `DontDestroyOnLoad`, tudo volta ao estado inicial. `Time.timeScale` volta a 1 porque foi zerado no fim de jogo.
- **Porta:** se inscreve no evento `onAllBatteriesCollected`; quando ele dispara, desliga o collider que bloqueia e toca a animação (`animator.SetTrigger("Open")`).
- **Sem pontos duplicados:** a bateria tem a flag `collected` e é destruída no mesmo frame, então não conta duas vezes. Depois do fim, `IsPlaying` é falso e nada mais soma.
- **Placa de pressão:** guarda num `HashSet` os objetos com Rigidbody em cima; com 1 ou mais ela fica pressionada e dispara `onPressed` (abre o portão), e sem nenhum dispara `onReleased`.
