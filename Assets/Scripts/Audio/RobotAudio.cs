using UnityEngine;

/// <summary>
/// Sons do robô: motor que acompanha a velocidade, bipe ao começar a andar e
/// bipes de vitória/derrota. Fica no Player.
///
/// Os sons são 2D e mais altos que o ambiente da fábrica (AmbienteFabrica),
/// para o jogador sempre ouvir o próprio robô por cima das máquinas.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class RobotAudio : MonoBehaviour
{
    [Header("Clipes")]
    [SerializeField] private AudioClip motorClip;
    [SerializeField] private AudioClip beepClip;

    [Header("Volumes (o ambiente da fábrica fica bem abaixo disso)")]
    [SerializeField, Range(0f, 1f)] private float motorVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float beepVolume = 0.7f;

    [Header("Motor")]
    [Tooltip("Velocidade em que o motor chega no volume e no tom máximos (a do PlayerMovement).")]
    [SerializeField] private float fullSpeed = 5f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.8f, 1.2f);
    [Tooltip("Quanto o volume do motor muda por segundo (sobe e desce sem estalar).")]
    [SerializeField] private float fadeSpeed = 5f;

    [Header("Bipe")]
    [Tooltip("Se o robô ficou parado por esse tempo, ele bipa ao voltar a andar.")]
    [SerializeField] private float idleTimeForBeep = 0.6f;

    private Rigidbody body;
    private AudioSource motor;
    private AudioSource voice;
    private float idleTimer;
    private bool wasMoving;
    private GameManager subscribed;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        motor = CreateSource(motorClip, true);
        voice = CreateSource(null, false);
        idleTimer = idleTimeForBeep;   // o primeiro movimento já bipa
    }

    private void Start()
    {
        if (motorClip != null) motor.Play();

        // Bipes de fim de fase (o GameManager avisa por evento)
        subscribed = GameManager.Instance;
        if (subscribed != null)
        {
            subscribed.onWin.AddListener(OnWin);
            subscribed.onLose.AddListener(OnLose);
        }
    }

    private void OnDestroy()
    {
        if (subscribed == null) return;
        subscribed.onWin.RemoveListener(OnWin);
        subscribed.onLose.RemoveListener(OnLose);
    }

    private void Update()
    {
        // Pausado (timeScale 0) ou fim de fase: o motor some aos poucos
        bool active = Time.timeScale > 0f && (GameManager.Instance == null || GameManager.Instance.IsPlaying);

        Vector3 velocity = body.linearVelocity;
        velocity.y = 0f;
        float speed01 = active ? Mathf.Clamp01(velocity.magnitude / Mathf.Max(0.1f, fullSpeed)) : 0f;

        // unscaledDeltaTime: continua funcionando com o jogo pausado
        float dt = Time.unscaledDeltaTime;
        motor.volume = Mathf.MoveTowards(motor.volume, speed01 * motorVolume, fadeSpeed * dt);
        motor.pitch = Mathf.Lerp(pitchRange.x, pitchRange.y, speed01);

        bool moving = speed01 > 0.2f;
        if (moving && !wasMoving && idleTimer >= idleTimeForBeep) Beep(1f);
        idleTimer = moving ? 0f : idleTimer + dt;
        wasMoving = moving;
    }

    /// <summary>Toca o bipe do robô com um tom levemente diferente a cada vez.</summary>
    public void Beep(float pitch)
    {
        if (beepClip == null) return;
        voice.pitch = pitch * Random.Range(0.96f, 1.06f);
        voice.PlayOneShot(beepClip, beepVolume);
    }

    private void OnWin() => Beep(1.3f);           // bipe agudo e feliz
    private void OnLose(string reason) => Beep(0.6f);  // bipe grave de pane

    private AudioSource CreateSource(AudioClip clip, bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = loop;
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // 2D: o robô é sempre ouvido igual, a câmera segue ele
        source.volume = loop ? 0f : 1f;
        source.priority = 64;       // mais importante que o ambiente (128 é o padrão)
        return source;
    }
}
