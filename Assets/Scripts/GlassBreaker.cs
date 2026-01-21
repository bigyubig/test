using UnityEngine;

public class GlassBreaker : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 10f;

    [Header("Combat")]
    public float breakRadius = 3.5f;
    public LayerMask glassLayer; // 關鍵：一定要設定 Layer

    [Header("Feedback Assets")]
    public GameObject shatterEffectPrefab; // 粒子特效 Prefab
    public AudioClip breakSoundClip;       // 碎裂音效
    [Range(0f, 1f)] public float sfxVolume = 1.0f;

    void Update()
    {
        // 1. 自動跑酷
        transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);

        // 2. 輸入偵測
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            AttemptBreak();
        }
    }

    void AttemptBreak()
    {
        // 偵測圓形範圍內的玻璃
        Collider[] hits = Physics.OverlapSphere(transform.position, breakRadius, glassLayer);

        if (hits.Length > 0)
        {
            // 觸發鏡頭震動 (呼叫 Singleton)
            if (CameraController.Instance != null)
                CameraController.Instance.Shake(0.1f, 0.3f);

            // 增加 Combo
            if (GameManager.Instance != null)
                GameManager.Instance.AddCombo();

            foreach (var hit in hits)
            {
                BreakObject(hit.gameObject);
            }
        }
    }

    void BreakObject(GameObject target)
    {
        // 生成視覺特效
        if (shatterEffectPrefab != null)
            Instantiate(shatterEffectPrefab, target.transform.position, Quaternion.identity);

        // 播放音效 (使用 PlayClipAtPoint 避免聲音因物件銷毀而中斷)
        if (breakSoundClip != null)
        {
            // 進階：隨機音高
            GameObject audioObj = new GameObject("TempSFX");
            audioObj.transform.position = target.transform.position;
            AudioSource src = audioObj.AddComponent<AudioSource>();
            src.clip = breakSoundClip;
            src.volume = sfxVolume;
            src.pitch = Random.Range(0.9f, 1.1f); // 微調音高增加自然感
            src.Play();
            Destroy(audioObj, breakSoundClip.length);
        }

        // 銷毀物體
        Destroy(target);
    }

    // 編輯器輔助視圖
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, breakRadius);
    }
}
