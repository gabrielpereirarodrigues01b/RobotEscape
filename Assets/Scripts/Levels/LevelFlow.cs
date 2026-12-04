using UnityEngine;

/// <summary>
/// Ordem das fases e pontuação acumulada entre elas (parte do Gabriel Pereira: pontuação).
/// Classe estática: os dados valem enquanto o jogo roda e não dependem de nenhuma cena,
/// então a pontuação sobrevive à troca de cena sem precisar de DontDestroyOnLoad.
/// Para criar uma fase nova: monte a cena, coloque no Build Settings e acrescente uma linha em Levels.
/// </summary>
public static class LevelFlow
{
    /// <summary>Dados de uma fase: número, cena, nome exibido e objetivo.</summary>
    public readonly struct LevelInfo
    {
        public readonly int Number;
        public readonly string SceneName;
        public readonly string Title;
        public readonly string Objective;

        public LevelInfo(int number, string sceneName, string title, string objective)
        {
            Number = number;
            SceneName = sceneName;
            Title = title;
            Objective = objective;
        }
    }

    // A ordem aqui é a ordem do jogo; Number precisa ser a posição + 1
    private static readonly LevelInfo[] Levels =
    {
        new LevelInfo(1, "SampleScene", "SETOR DE CARGA",
            "Colete as 3 baterias e fuja pela porta de saída."),
        new LevelInfo(2, "Fase2", "LINHA DE MONTAGEM",
            "Colete as 4 baterias. O piso elétrico pisca: espere ele apagar!"),
        new LevelInfo(3, "Fase3", "NÚCLEO DO REATOR",
            "Colete as 5 baterias. Desvie dos lasers e leve as caixas até as placas."),
    };

    public static int Count => Levels.Length;

    /// <summary>Pontos das fases já concluídas nesta partida.</summary>
    public static int BankedScore { get; private set; }

    // Zera os dados ao apertar Play, mesmo com o recarregamento de domínio desligado
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        BankedScore = 0;
    }

    public static bool TryGetLevel(string sceneName, out LevelInfo info)
    {
        foreach (LevelInfo level in Levels)
        {
            if (level.SceneName == sceneName)
            {
                info = level;
                return true;
            }
        }

        info = default;
        return false;
    }

    public static bool TryGetNext(string sceneName, out LevelInfo next)
    {
        // Number começa em 1, então o índice da próxima fase é o próprio Number
        if (TryGetLevel(sceneName, out LevelInfo current) && current.Number < Levels.Length)
        {
            next = Levels[current.Number];
            return true;
        }

        next = default;
        return false;
    }

    /// <summary>Chamado no começo de cada fase: a fase 1 inicia uma partida nova.</summary>
    public static void NotifyLevelStarted(string sceneName)
    {
        if (TryGetLevel(sceneName, out LevelInfo level) && level.Number == 1)
            BankedScore = 0;
    }

    /// <summary>Guarda os pontos da fase concluída antes de carregar a próxima.</summary>
    public static void BankScore(int levelScore)
    {
        BankedScore += Mathf.Max(0, levelScore);
    }
}
