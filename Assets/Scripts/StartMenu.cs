using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ButtonEvent.onClick += OnClickManager;
    }

    private void OnClickManager(object sender, GameObject buttonName)
    {
        if (buttonName.name == "StartButton")
        {
            SceneManager.LoadScene("Game");
        }
    }

    void OnDisable()
    {
        ButtonEvent.onClick -= OnClickManager;
    }
}
