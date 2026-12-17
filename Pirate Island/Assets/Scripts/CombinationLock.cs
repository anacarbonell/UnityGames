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

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        display.text = "";
    }

    public void AddDigit(string digit)
    {
        audioSource.Play();
        if (entered.Length < code.Length)
        {
            entered += digit;
            display.text = entered;
        }
    }

    public void Clear()
    {
        audioSource.Play();
        entered = "";
        display.text = "";
    }

    public void Check()
    {
        audioSource.Play();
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
            gameManager.AddTime(10f);
        }
    }

    public void SetCode(string code)
    {
        this.code = code;
    }
}
