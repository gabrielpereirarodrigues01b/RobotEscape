using UnityEngine;

/// <summary>
/// Piso elétrico que liga e desliga sozinho (Fases 2 e 3).
/// Trabalha junto com o HazardZone do Gabriel Nogueira: LIGADO, o collider (trigger) fica
/// ativo e o HazardZone derrota o robô; DESLIGADO, dá para passar.
/// Antes de ligar, pisca em amarelo para avisar o jogador.
/// Pode ligar mais de uma vez por ciclo (extraPulses): é assim que a onda da Fase 3 vai e volta.
/// </summary>
[RequireComponent(typeof(HazardZone))]
public class HazardBlinker : MonoBehaviour
{
    [Header("Tempo (segundos)")]
    [SerializeField] private float onTime = 1.5f;
    [SerializeField] private float offTime = 2.5f;
    [Tooltip("Últimos segundos do tempo desligado em que o piso pisca avisando que vai ligar.")]
    [SerializeField] private float warningTime = 0.8f;
    [Tooltip("Desloca o ciclo. Pisos vizinhos com valores diferentes formam uma onda.")]
    [SerializeField] private float phaseOffset = 0f;
    [Tooltip("Ligações extras no mesmo ciclo, em segundos depois da ligação principal (onda que vai e volta).")]
    [SerializeField] private float[] extraPulses = new float[0];

    [Header("Visual")]
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private Material onMaterial;
    [SerializeField] private Material warningMaterial;
    [SerializeField] private Material offMaterial;
    [Tooltip("Luzes que acendem junto com o piso (opcional).")]
    [SerializeField] private Light[] glows;
    [SerializeField] private float warningBlinkRate = 8f;

    [Header("Derrota")]
    [SerializeField] private string reason = "O piso eletrificado ligou embaixo do robô!";

    private Collider hazardCollider;
    private Material currentMaterial;
    private float[] glowIntensities;
    private float timer;

    private void Awake()
    {
        hazardCollider = GetComponent<Collider>();

        // Guarda o brilho original de cada luz para acender e apagar
        glowIntensities = new float[glows != null ? glows.Length : 0];
        for (int i = 0; i < glowIntensities.Length; i++)
            glowIntensities[i] = glows[i] != null ? glows[i].intensity : 0f;

        // Cronômetro próprio: recomeça igual a cada reinício e para quando o jogo pausa
        timer = phaseOffset;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        float cycle = Mathf.Max(0.1f, onTime + offTime);
        float t = Mathf.Repeat(timer, cycle);

        // Ligação principal no início do ciclo; as extras começam 'extraPulses[i]' segundos depois
        bool isOn = false, nearStart = false;
        CheckPulse(t, 0f, cycle, ref isOn, ref nearStart);
        if (extraPulses != null)
            foreach (float start in extraPulses) CheckPulse(t, start, cycle, ref isOn, ref nearStart);
        bool isWarning = !isOn && nearStart;

        // O HazardZone só funciona com o collider ativo
        if (hazardCollider.enabled != isOn) hazardCollider.enabled = isOn;

        // Aceso, piscando no aviso ou apagado (troca o material só quando muda)
        Material target = offMaterial;
        if (isOn) target = onMaterial;
        else if (isWarning && Mathf.Repeat(t * warningBlinkRate, 2f) < 1f) target = warningMaterial;
        if (target != currentMaterial) ApplyMaterial(target);

        float glowFactor = isOn ? 1f : isWarning ? 0.3f : 0f;
        for (int i = 0; i < glowIntensities.Length; i++)
        {
            if (glows[i] != null) glows[i].intensity = glowIntensities[i] * glowFactor;
        }
    }

    // Ligado se está dentro de onTime depois do início; aviso se faltam menos de warningTime para começar
    private void CheckPulse(float t, float start, float cycle, ref bool isOn, ref bool nearStart)
    {
        float sinceStart = Mathf.Repeat(t - start, cycle);
        if (sinceStart < onTime) isOn = true;
        if (sinceStart >= cycle - warningTime) nearStart = true;
    }

    private void ApplyMaterial(Material material)
    {
        currentMaterial = material;
        if (material == null || renderers == null) return;

        foreach (Renderer target in renderers)
        {
            if (target != null) target.sharedMaterial = material;
        }
    }

    // Segurança extra: se o piso ligar com o robô parado em cima, o OnTriggerEnter do
    // HazardZone já costuma disparar; o OnTriggerStay garante a derrota de qualquer jeito.
    private void OnTriggerStay(Collider other)
    {
        if (!hazardCollider.enabled || !PlayerUtils.IsPlayer(other)) return;

        GameManager gm = GameManager.Instance;
        if (gm != null && gm.IsPlaying) gm.Lose(reason);
    }
}
