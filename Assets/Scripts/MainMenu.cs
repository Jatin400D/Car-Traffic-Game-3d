using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void TryAgain()
    {
        var CurrentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene("eNDLESS");
    }
}
