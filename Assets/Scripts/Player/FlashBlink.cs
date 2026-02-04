using UnityEngine;

public class FlashBlink : MonoBehaviour
{
    [SerializeField] MonoBehaviour damagableObject;
    [SerializeField] Material blinkMaterial;

    Material _defaultMaterial;
    SpriteRenderer _spriteRenderer;

    const float BlinkDuration = 0.2f;
    float tBlinkTimer;
    bool _isBlinking;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _defaultMaterial = _spriteRenderer.material;

        _isBlinking = false;
    }

    void Start()
    {
        if(damagableObject is Player player) {
            player.OnFlashBlink += NewMonoBehaviourScript_OnFlashBlink;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_isBlinking) {
            tBlinkTimer -= Time.deltaTime;

            if(tBlinkTimer < 0) {
                StopBlinking();
            }
        }
    }

    private void OnDestroy()
    {
        if (damagableObject is Player player) {
            player.OnFlashBlink -= NewMonoBehaviourScript_OnFlashBlink;
        }
    }

    public void StopBlinking()
    {
        SetDefaultMaterial();
        _isBlinking = false;
    }

    private void NewMonoBehaviourScript_OnFlashBlink(object sender, System.EventArgs e)
    {
        SetBlinkingMaterial();
    }

    void SetBlinkingMaterial()
    {
        tBlinkTimer = BlinkDuration;
        _spriteRenderer.material = blinkMaterial;
        _isBlinking = true;
    }    
    
    void SetDefaultMaterial()
    {
        _spriteRenderer.material = _defaultMaterial;
    }
}
