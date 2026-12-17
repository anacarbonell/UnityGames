using TMPro;
using UnityEngine;

public class CombinationLock : MonoBehaviour
{
    [SerializeField]
    private TMP_Text display;

    [SerializeField]
    private GameObject closedChest;

    [SerializeField]
    private GameObject openChest;

    [SerializeField]
    private GameManager gameManager;

    private string code;
    private string entered = "";

    void Start()
    {
        display.text = "";
    }

    public void AddDigit(string digit)
    {
        if (entered.Length < code.Length)
        {
            entered += digit;
            display.text = entered;
        }
    }

    public void Clear()
    {
        entered = "";
        display.text = "";
    }

    public void Check()
    {
        if (entered.Equals(code))
        {
            openChest.SetActive(true);
            closedChest.SetActive(false);
            gameManager.EndGame();
        }
        else
        {
            entered = "";
            display.text = "ERROR";
        }
    }

    public void SetCode(string code)
    {
        this.code = code;
    }
}
