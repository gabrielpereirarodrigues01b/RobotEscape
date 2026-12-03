# Parte do Heraldo Fagundes: cenário e física

Arquivos tirados do projeto que o Heraldo compartilhou (`My project.zip`, Google Drive, 03/12/2026). O commit original é "Adiciona desenvolvimento do Heraldo", no repositório dele `heraldofagundess/Robot`.

| Arquivo | O que é |
|---|---|
| `Heraldo Fagundes - Fabrica.unity` | Cena da fase montada pelo Heraldo: 17 cubos. 11 são **caixas com Rigidbody** (empurráveis, requisito 6) e 6 formam o chão e as paredes da fábrica (BoxCollider, requisito 4). |
| `Heraldo Fagundes - Material Caixa.mat` + `Textura Caixa.jpg` | Material e textura das caixas. |
| `Heraldo Fagundes - Material Fabrica.mat` + `Textura Fabrica.jpg` | Material e textura da fábrica. |

## O que NÃO foi enviado (e por quê)
- `Library/` (cerca de 1,5 GB), `Temp/`, `Logs/`, `UserSettings/`, `.csproj`/`.sln`: cache que a Unity gera sozinha. O `.gitignore` do grupo já exclui esses arquivos.
- `Packages/` e `ProjectSettings/`: o projeto dele estava na Unity **6000.2.6f1**, com pacotes mais antigos. Copiar essas pastas faria o projeto do grupo (6000.3.25f1) voltar de versão.
- `Assets/Settings`, `TutorialInfo`, `Readme.asset`, `InputSystem_Actions`: são do modelo padrão da Unity e iguais aos que o repositório já tem.
- A cena dele se chamava `SampleScene`, o mesmo nome da cena do grupo, que já tem o player, as mecânicas, o HUD e o áudio. Para não sobrescrever o trabalho dos outros, ela entrou como cena separada, com outro identificador (GUID).

## Como juntar com a fase do jogo (2 minutos, na Unity)
1. Abrir `Assets/Scenes/SampleScene.unity`.
2. Arrastar `Heraldo Fagundes - Fabrica.unity` do Project para a Hierarchy. As duas cenas ficam abertas juntas.
3. Na cena do Heraldo, selecionar os 17 `Cube`. **Não** pegar a Main Camera, a Directional Light nem o Global Volume, que a SampleScene já tem.
4. Arrastar os cubos para dentro da `SampleScene` na Hierarchy.
5. Botão direito na cena do Heraldo → **Remove Scene** e `Ctrl+S` para salvar a SampleScene.
6. Rodar **Robot Escape > Verificar vínculos das mecânicas** e ajustar as posições das baterias, da porta e dos perigos para combinar com o cenário.
