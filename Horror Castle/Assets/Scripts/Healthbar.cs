using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    [SerializeField]
    private Health health;

    [SerializeField]
    private Image healthbarTotal;

    [SerializeField]
    private Image healthbarCurrent;

    [SerializeField]
    private int heartsInImage = 10;

    void Start()
    {
        healthbarTotal.fillAmount = health.MaxHealth / heartsInImage;
    }

    void Update()
    {
        healthbarCurrent.fillAmount = health.CurrentHealth / heartsInImage;
    }
}
