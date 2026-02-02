using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using System.Collections; // Required for Coroutines

public class MainMenuManager : MonoBehaviour
{
    public UIDocument uiDocument;

    [Header("Volume Icons")]
    public Sprite volumeOnSprite;
    public Sprite volumeOffSprite;

    [Header("Play Button Animation")]
    public Sprite playFrame1;
    public Sprite playFrame2;
    public float animationSpeed = 0.5f;

    private Button playButton;
    private Button exitButton;
    private Button volumeButton;

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

        playButton = root.Q<Button>("PlayButton");
        exitButton = root.Q<Button>("ExitButton");
        volumeButton = root.Q<Button>("VolumeButton");

        // Set up Clicks
        if (playButton != null)
        {
            playButton.clicked += () => SceneManager.LoadScene("Game");
            // Start the self-playing animation loop
            StartCoroutine(AnimatePlayButton());
        }

        if (exitButton != null)
            exitButton.clicked += () => Application.Quit();

        if (volumeButton != null)
        {
            volumeButton.clicked += ToggleMute;
            UpdateVolumeUI();
        }
    }

    // This is the animation loop
    IEnumerator AnimatePlayButton()
    {
        bool isFrame1 = true;

        while (playButton != null)
        {
            // Swap the background image
            playButton.style.backgroundImage = new StyleBackground(isFrame1 ? playFrame1 : playFrame2);

            isFrame1 = !isFrame1;

            // Wait for the next swap
            yield return new WaitForSecondsRealtime(animationSpeed);
        }
    }

    void ToggleMute()
    {
        AudioListener.volume = AudioListener.volume > 0 ? 0 : 1;
        UpdateVolumeUI();
    }

    void UpdateVolumeUI()
    {
        if (volumeButton == null) return;
        volumeButton.style.backgroundImage = new StyleBackground(AudioListener.volume > 0 ? volumeOnSprite : volumeOffSprite);
    }
}