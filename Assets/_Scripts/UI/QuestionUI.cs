using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class QuestionUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject rootPanel;
    public TMP_Text questionText;
    public Button[] optionButtons = new Button[4];
    private TMP_Text[] optionTexts = new TMP_Text[4];


    [Header("Settings")]
    public float feedbackDuration = 0.6f;

    private QuestionData currentQuestion;
    private bool isAnswered;

    void Awake()
    {
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            optionButtons[i].onClick.AddListener(() => OnOptionPressed(index));
            optionTexts[i] = optionButtons[i].GetComponentInChildren<TMP_Text>();
        }
    }
    void Start()
    {
        Hide();

        // Setup button listeners


    }

    public void Show(QuestionData data)
    {
        StopAllCoroutines();
        currentQuestion = data;
        isAnswered = false;

        if (data == null)
        {
            Hide();
            return;
        }

        rootPanel.SetActive(true);
        questionText.text = data.questionText;

        for (int i = 0; i < optionTexts.Length; i++)
        {
            bool active = i < data.options.Length && !string.IsNullOrEmpty(data.options[i]);
            optionButtons[i].gameObject.SetActive(active);

            if (active)
            {
                optionTexts[i].text = data.options[i];
                optionButtons[i].interactable = true;

            }
        }
    }

    public void Hide()
    {
        rootPanel.SetActive(false);
        currentQuestion = null;
        isAnswered = false;
    }

    private void OnOptionPressed(int index)
    {
        AudioManager_PrototypeHero.instance.PlaySound("Click");
        if (isAnswered || currentQuestion == null)
            return;

        isAnswered = true;

        foreach (var btn in optionButtons)
            btn.interactable = false;


        // Notify QuestionManager
        QuestionManager.Instance.SubmitAnswer(currentQuestion, index);

        StartCoroutine(FeedbackRoutine());
    }

    IEnumerator FeedbackRoutine()
    {
        yield return new WaitForSeconds(feedbackDuration);
        Hide();
    }


}
