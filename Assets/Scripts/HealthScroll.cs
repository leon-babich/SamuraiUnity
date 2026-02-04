using UnityEngine;
using UnityEngine.UI;

public class HealthScroll : MonoBehaviour
{
    int Max_Health = 100;
    int current_health;
    [SerializeField] float value;
    [SerializeField] float size;

    Scrollbar health_scroll;
    Image handleImg;

    private void Awake()
    {
        health_scroll = GetComponent<Scrollbar>();
    }

    void Start()
    {
        handleImg = health_scroll.handleRect.GetComponent<Image>();
        handleImg.color = Color.red;

        current_health = Max_Health;
        setScroll();

        Player_Adventure.Instance.OnChangingPlayerHealth += Instance_OnChangingPlayerHealth;
    }

    private void Update()
    {
/*        setScroll();*/
    }

    private void Instance_OnChangingPlayerHealth(object sender, MyEventArgs e)
    {
        Max_Health = e.Health;
        current_health = e.CurrentHealth;
        //Debug.Log("In Handler " + Max_Health + " - " + current_health);
        setScroll();
    }

    void setScroll()
    {
        float franctional_value = (float)current_health / Max_Health;
        health_scroll.size = franctional_value;
        health_scroll.value = 0;

        if(current_health == 0) {
            handleImg.enabled = false;
        }
    }
}
