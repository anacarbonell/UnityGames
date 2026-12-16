using TMPro;
using UnityEngine;

public class CodeScroll : MonoBehaviour
{
    [SerializeField]
    private TMP_Text[] digitTexts;

    [SerializeField]
    private string[] code = { "7", "4", "2" };

    [SerializeField]
    private GameObject nextZone;

    private int revealed = 0;

    void Start()
    {
        foreach (TMP_Text digit in digitTexts)
        {
            digit.text = "?";
        }
    }

    public void Reveal(int index)
    {
        digitTexts[index].text = code[index];
        revealed++;

        if (revealed == code.Length)
        {
            nextZone.SetActive(true);
        }
    }
}
