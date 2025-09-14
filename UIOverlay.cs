using UnityEngine;
using UnityEngine.UI;

public class UIOverlay : MonoBehaviour
{
    public static UIOverlay Instance;

    [Header("������")]
    public GameObject pausePanel;
    public Text statusText;
    public Text generationText;

    void Awake() { if (Instance == null) Instance = this; else Destroy(gameObject); }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Time.timeScale > 0.1f) ArenaManager.Instance.Pause();
            else ArenaManager.Instance.Resume();
        }

        if (generationText)
            generationText.text = $"Поколение: {GeneticManager.Instance.generation}";
    }

    public void SetStatus(string s) { if (statusText) statusText.text = s; }
    public void ShowPaused(bool show) { if (pausePanel) pausePanel.SetActive(show); }

    // ������ ��� ���������� �� ������
    public void BtnResume() => ArenaManager.Instance.Resume();
    public void BtnReset() => ArenaManager.Instance.ResetArena();
    public void BtnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
