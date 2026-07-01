using UnityEngine;
using UnityEngine.UI;

public class MenuHandler : MonoBehaviour
{
    // Hi unity
    public Button PlayButton;
    public Button SettingsButton;
    public Button CreditsButton;
    public Button ReplayButton;
    public Button MainMenuButton;
    public Button OtherMainMenuButton;
    public Button AnotherMainMenuButton;
    public Button QuitButton;
    public Button OtherQuitButton;
    public GameObject MainMenu;
    public GameObject CreditsMenu;
    public GameObject SettingsMenu;
    public GameObject GameplayMenu;
    public GameObject GameOverScreen;

    void Start() 
    { 
        PlayButton.onClick.AddListener(() => ChangeMenu(GameplayMenu, true)); 
        SettingsButton.onClick.AddListener(() => ChangeMenu(SettingsMenu, false)); 
        CreditsButton.onClick.AddListener(() => ChangeMenu(CreditsMenu, false)); 
        ReplayButton.onClick.AddListener(() => ChangeMenu(GameplayMenu, true)); 
        MainMenuButton.onClick.AddListener(() => ChangeMenu(MainMenu, false)); 
        OtherMainMenuButton.onClick.AddListener(() => ChangeMenu(MainMenu, false)); 
        AnotherMainMenuButton.onClick.AddListener(() => ChangeMenu(MainMenu, false)); 
        //YetAnotherMainMenuButton.onClick.AddListener(() => ChangeMenu(MainMenu, false)); 

        QuitButton.onClick.AddListener(Quit); 
        OtherQuitButton.onClick.AddListener(Quit); 

        ChangeMenu(MainMenu, false);
    }



    public virtual void ChangeMenu(GameObject WhichMenu, bool doGameplay)
    {
        if (doGameplay)
        {
            GameManager.instance.StartGame();
        }
        else if (GameManager.instance.DoingGame && doGameplay == false) {
            GameManager.instance.EndGame();
        }

        MainMenu.SetActive(false);
        CreditsMenu.SetActive(false);
        CreditsMenu.SetActive(false);
        GameplayMenu.SetActive(false);
        GameOverScreen.SetActive(false);

        WhichMenu.SetActive(true);
    }

    void Quit()
    {
        Application.Quit();

        #if UNITY_EDITOR 
        UnityEditor.EditorApplication.isPlaying = false; 
        #endif
    }    
}
