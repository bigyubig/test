using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public int currentCombo = 0;

    [Header("Audio Immersion")]
    public AudioLowPassFilter bgmFilter; // 必須掛載在播放 BGM 的 AudioSource 物件上
    public float smoothTime = 2f;
    private float targetCutoff = 500f;   // 目標頻率

    [Header("Visual Fever")]
    public Camera mainCam;
    public Color normalColor = new Color(0.1f, 0.1f, 0.1f); // 深灰
    public Color feverColor = new Color(0.3f, 0.0f, 0.0f);  //暗紅

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        targetCutoff = 800f; // 初始悶音
        if (mainCam != null) mainCam.backgroundColor = normalColor;
    }

    private void Update()
    {
        HandleAdaptiveMusic();
        HandleAdaptiveVisuals();
    }

    private void HandleAdaptiveMusic()
    {
        if (bgmFilter == null) return;

        // 根據 Combo 決定音樂清晰度
        if (currentCombo < 5) targetCutoff = 800f;        // 悶
        else if (currentCombo < 20) targetCutoff = 5000f; // 清晰
        else targetCutoff = 22000f;                       // 全開 (Fever)

        // 平滑過渡
        bgmFilter.cutoffFrequency = Mathf.Lerp(bgmFilter.cutoffFrequency, targetCutoff, Time.deltaTime * smoothTime);
    }

    private void HandleAdaptiveVisuals()
    {
        if (mainCam == null) return;

        Color targetColor = (currentCombo >= 20) ? feverColor : normalColor;
        mainCam.backgroundColor = Color.Lerp(mainCam.backgroundColor, targetColor, Time.deltaTime * 2f);
    }

    public void AddCombo()
    {
        currentCombo++;
        // Debug.Log($"Combo: {currentCombo}");
    }
}
