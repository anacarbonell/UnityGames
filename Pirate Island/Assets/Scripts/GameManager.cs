using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject startPanel;

    [SerializeField]
    private GameObject endPanel;

    [SerializeField]
    private TMP_Text watchText;

    [SerializeField]
    private TMP_Text endTimeText;

    [SerializeField]
    private Pirate pirate;

    private float elapsed = 0;
    private bool playing = false;

    void Start()
    {
        startPanel.SetActive(true);
        endPanel.SetActive(false);
        watchText.text = "0 s";
    }

    void Update()
    {
        if (playing)
        {
            elapsed += Time.deltaTime;
            watchText.text = Mathf.FloorToInt(elapsed).ToString() + " s";
        }
    }

    public void StartGame()
    {
        playing = true;
        startPanel.SetActive(false);
    }

    public void EndGame()
    {
        playing = false;
        endPanel.SetActive(true);
        endTimeText.text = "You did it in " + Mathf.FloorToInt(elapsed).ToString() + " seconds!";
        pirate.Celebrate();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddTime(float time)
    {
        elapsed += time;
    }
}
