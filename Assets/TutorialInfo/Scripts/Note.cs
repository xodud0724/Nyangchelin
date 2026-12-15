using UnityEngine;

public class Note : MonoBehaviour
{
    public CatchPoint catchPoint;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] noteSprites;
    [SerializeField] private float syncOffset = 0.1f;
    
    private Vector2 spawnPos;
    private Vector2 direction;
    private float distance;            
    private double spawnDspTime;
    private float travelTime;

    void Update()
    {
        // 경과 시간으로 위치를 정해서 프레임이 튀어도 도착 시각이 박에서 밀리지 않음
        // 환경 설정의 싱크 보정값도 더함 (양수면 더 일찍 도착)
        float userSync = SettingsManager.instance != null ? SettingsManager.instance.SyncOffset : 0f;
        float t = (float)((AudioSettings.dspTime - spawnDspTime + syncOffset + userSync) / travelTime);
        transform.position = spawnPos + direction * distance * t;

        if (transform.position.y <= -5)
        {
            Destroy(gameObject);
        }
    }

    public void Init(CatchPoint point, Vector2 targetPos, double spawnDspTime, float travelTime)
    {
        // 지금은 필요 없음
        catchPoint = point;

        spawnPos = transform.position;
        this.spawnDspTime = spawnDspTime;
        this.travelTime = travelTime;

        int randomIndex = Random.Range(0,3);
        spriteRenderer.sprite = noteSprites[randomIndex];

        Vector3 toTarget = targetPos - spawnPos;
        distance = toTarget.magnitude;
        direction = toTarget.normalized;
    }
}
