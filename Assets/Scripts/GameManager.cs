
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    private HUD hud;
    private int collectedWineBottles = 0;
    private int totalWineBottles;
    [SerializeField] private AudioManager audioManager;

    
    // Start is called before the first frame update
    void Start()
    {
        LoadWineBottles();
        ToggleCursorVisivility();
    }

    // Update is called once per frame
    public void AddWineBottle()
    {
        collectedWineBottles++;
        hud.UpdateWinesUi(collectedWineBottles);
        totalWineBottles--;     
    }

    public int GetSceneIndex()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        return sceneIndex;
    }

    public int GetTotalWineBottles()
    {
        return totalWineBottles;
    }

    public int GettotalcollectiblesNumber()
    {
        return totalWineBottles;
    }


    private void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void LoadMainMenu() 
    {
        int sceneIndex = 0;
        LoadScene(sceneIndex);
    }

    public void LoadNextScene()
    {
        LoadScene(GetSceneIndex() + 1);
    }

    public void ReloadScene()
    {
        LoadScene(GetSceneIndex());
    }

    private void AppQuit()
    {
        Application.Quit();
    }

    private void LoadWineBottles()
    {
        if (GetSceneIndex() > 1)
        {
            totalWineBottles = GameObject.Find("WineBottles").transform.childCount;
            hud = FindFirstObjectByType<HUD>();
            hud.AddTotalCollectiblesToHUD(totalWineBottles); 
        }
    }

    private void ToggleCursorVisivility()
    {
        if(GetSceneIndex() > 1)
        {
            Cursor.visible = false;
        }
        else
        {
            Cursor.visible = true;
        }
    }

    public void LoadMainMenuWithDelay(float delay)
    {
        StartCoroutine(LoadMainMenuCoroutine(delay));
    }

    private IEnumerator LoadMainMenuCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        LoadMainMenu();
    }

    public void RealoadSceneWithDelay(float delay)
    {
        StartCoroutine(ReloadSceneCorutine(delay));
    }

    private IEnumerator ReloadSceneCorutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        ReloadScene();
    }

    public void StartGame(float delay)
    {
        StartCoroutine(StartGameCoroutine(delay));
    }

    private IEnumerator StartGameCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        LoadNextScene();
    }

    public void ExitGame()
    {
        StartCoroutine(ExitGameCoroutine());
    }

    private IEnumerator ExitGameCoroutine()
    {
        yield return new WaitForSeconds(0.3f);
        AppQuit();
    }

    public void LoadNextSceneWithDelay(float delay)
    {
        StartCoroutine(LoadNextSceneCoroutine(delay));
    }

    private IEnumerator LoadNextSceneCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        LoadNextScene();
    }

    public void GameOver()
    {
        audioManager.PlayGameOverSound();
        RealoadSceneWithDelay(1f);
    }
}
