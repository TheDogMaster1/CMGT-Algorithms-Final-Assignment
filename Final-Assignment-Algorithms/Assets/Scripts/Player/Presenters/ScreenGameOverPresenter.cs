using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenGameOverPresenter : AbstractGameOverPresenter
{
    [SerializeField]
    private GameObject gameOverScreen;
    protected override void OnGameOver()
    {
        gameOverScreen.SetActive(true);
    }

    public void Restart(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
