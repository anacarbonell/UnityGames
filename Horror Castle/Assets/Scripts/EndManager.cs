using UnityEngine;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{
    public void OnBack()
    {
        SceneManager.LoadScene(0);
    }
}
