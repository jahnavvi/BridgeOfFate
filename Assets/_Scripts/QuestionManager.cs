using UnityEngine;
using UnityEngine.SceneManagement;

public class QuestionManager : MonoBehaviour
{
    public static QuestionManager Instance { get; private set; }

    [Header("Quiz Data")]
    [SerializeField] QuestionDatabase questionDatabase;
    [SerializeField] QuestionUI questionUI;

    [Header("Scene Transition")]
    [SerializeField] float nextQuestionDelay = 0.8f;

    private int currentIndex = 0;

    // Track category scores
    private int speedScore;
    private int protectionScore;
    private int creationScore;
    [SerializeField] GameObject dollyCamera;
    [SerializeField] GameObject player;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        if (questionDatabase == null || questionDatabase.Count == 0)
        {
            Debug.LogError("❌ No question database assigned!");
            return;
        }

        currentIndex = 0;
        ShowCurrentQuestion();
    }

    void ShowCurrentQuestion()
    {

        if (currentIndex >= questionDatabase.Count
        || currentIndex < questionDatabase.Count && currentIndex > 4

         )
        {
            FinishQuiz();
            return;
        }

        QuestionData q = questionDatabase.GetQuestion(currentIndex);
        questionUI.Show(q);
    }

    public void SubmitAnswer(QuestionData question, int answerIndex)
    {
        if (question == null || answerIndex < 0 || answerIndex >= question.answerOrders.Length)
        {
            currentIndex++;
            Invoke(nameof(ShowCurrentQuestion), nextQuestionDelay);
            return;
        }

        // Score update
        switch (question.answerOrders[answerIndex])
        {
            case OrderType.Speed:
                speedScore++;
                break;
            case OrderType.Protection:
                protectionScore++;
                break;
            case OrderType.Creation:
                creationScore++;
                break;
        }

        currentIndex++;
        Invoke(nameof(ShowCurrentQuestion), nextQuestionDelay);
    }

    void FinishQuiz()
    {
        player.SetActive(true);
        dollyCamera.SetActive(true);
        int finalOrder = GetHighestScore();
        AbilityManager.Instance.SetAbality((OrderType)finalOrder);

        Debug.Log($"✅ Player Order Selected: {(OrderType)finalOrder}");


    }

    int GetHighestScore()
    {
        int maxIndex = 0;
        int[] scores = { speedScore, protectionScore, creationScore };
        for (int i = 1; i < scores.Length; i++)
            if (scores[i] > scores[maxIndex])
                maxIndex = i;
        return maxIndex;
    }


}
