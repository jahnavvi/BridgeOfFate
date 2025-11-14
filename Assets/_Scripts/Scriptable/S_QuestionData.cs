using UnityEngine;

public enum OrderType { Speed, Protection, Creation }

// --------------------------- QuestionData.cs ---------------------------
[CreateAssetMenu(fileName = "QuestionData", menuName = "BridgeQuiz/QuestionData")]
public class QuestionData : ScriptableObject
{
    [TextArea(2, 4)] public string questionText;

    [Header("Answer Options")]
    public string[] options = new string[3];

    [Header("Order Mapping (one per answer)")]
    public OrderType[] answerOrders = new OrderType[3];
}
