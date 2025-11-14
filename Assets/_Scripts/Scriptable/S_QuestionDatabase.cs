// --------------------------- QuestionDatabase.cs ---------------------------
using UnityEngine;

[CreateAssetMenu(fileName = "QuestionDatabase", menuName = "VRQuiz/QuestionDatabase")]
public class QuestionDatabase : ScriptableObject
{
    public QuestionData[] questions;

    public QuestionData GetQuestion(int index)
    {
        if (questions == null || questions.Length == 0) return null;
        if (index < 0 || index >= questions.Length) return null;
        return questions[index];
    }

    public int Count => questions != null ? questions.Length : 0;
}