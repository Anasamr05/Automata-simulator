using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // Call this method from your Back Button's OnClick event
    public void GoToInputScene()
    {
        // Replace "InputScene" with the exact name of your first scene
        SceneManager.LoadScene("Input"); 
    }
}