using TMPro;
using UnityEngine;

public class CodeScroll : MonoBehaviour
{
    [SerializeField]
    private TMP_Text[] digitTexts;

    [SerializeField]
    private string[] code = new string[3];

    [SerializeField]
    private GameObject nextZone;

    [SerializeField]
    private CombinationLock combinationLock;

    private int revealed = 0;

    void Start()
    {
        foreach (TMP_Text digit in digitTexts)
        {
            digit.text = "?";
        }

        for (int i = 0; i < 3; i++)
        {
            code[i] = Random.Range(0, 10).ToString();
        }
        combinationLock.SetCode(string.Join("", code));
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
