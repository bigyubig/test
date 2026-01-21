using UnityEngine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance; // Singleton 單例模式

    [Header("Follow Settings")]
    public Transform playerTarget;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // 自動計算初始偏移量
        if (playerTarget != null)
            offset = transform.position - playerTarget.position;
    }

    private void LateUpdate()
    {
        if (playerTarget == null) return;

        // 平滑跟隨 X 軸，保持 Y/Z 軸穩定
        Vector3 desiredPos = new Vector3(playerTarget.position.x + offset.x, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed);
    }

    // 公開方法：觸發震動
    public void Shake(float duration, float magnitude)
    {
        StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            // 在當前位置疊加隨機偏移
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.position += new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }
        // 震動結束後，LateUpdate 會自動修正位置，無需手動歸位
    }
}
