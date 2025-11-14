using UnityEditor;
using UnityEngine;
using System.IO;

public class QuestionGeneratorEditor : EditorWindow
{
    private string savePath = "Assets/BridgeQuiz/GeneratedQuestions";
    private string databaseName = "AutoQuestionDatabase";

    [MenuItem("Bridge Quiz/Create Sample Questions")]
    public static void ShowWindow()
    {
        GetWindow<QuestionGeneratorEditor>("Question Generator");
    }

    void OnGUI()
    {
        GUILayout.Label("Auto Question Generator", EditorStyles.boldLabel);
        savePath = EditorGUILayout.TextField("Save Folder:", savePath);
        databaseName = EditorGUILayout.TextField("Database Name:", databaseName);

        if (GUILayout.Button("Create Questions + Database"))
        {
            CreateSampleQuestions();
        }
    }

    void CreateSampleQuestions()
    {
        if (!Directory.Exists(savePath))
            Directory.CreateDirectory(savePath);

        var createdQuestions = new System.Collections.Generic.List<QuestionData>();

        // Generate 3 questions per order type
        createdQuestions.AddRange(CreateSpeedQuestions());
        createdQuestions.AddRange(CreateProtectionQuestions());
        createdQuestions.AddRange(CreateCreationQuestions());

        // Create database asset
        QuestionDatabase db = ScriptableObject.CreateInstance<QuestionDatabase>();
        db.questions = createdQuestions.ToArray();

        string dbPath = $"{savePath}/{databaseName}.asset";
        AssetDatabase.CreateAsset(db, dbPath);
        AssetDatabase.SaveAssets();

        Debug.Log($"✅ Created {createdQuestions.Count} questions and database at: {dbPath}");
    }

    #region Question Creation Helpers
    System.Collections.Generic.List<QuestionData> CreateSpeedQuestions()
    {
        var list = new System.Collections.Generic.List<QuestionData>();

        list.Add(CreateQuestion(
            "You face a crumbling bridge. What do you do?",
            new string[] { "Dash forward before it collapses", "Wait for it to stabilize", "Try to build a path" },
            new OrderType[] { OrderType.Speed, OrderType.Protection, OrderType.Creation }
        ));

        list.Add(CreateQuestion(
            "In battle, what’s your instinct?",
            new string[] { "Dodge swiftly", "Hold your shield up", "Create something to block the attack" },
            new OrderType[] { OrderType.Speed, OrderType.Protection, OrderType.Creation }
        ));

        list.Add(CreateQuestion(
            "How do you approach challenges?",
            new string[] { "Move fast and take risks", "Stay calm and defend", "Think creatively first" },
            new OrderType[] { OrderType.Speed, OrderType.Protection, OrderType.Creation }
        ));

        return list;
    }

    System.Collections.Generic.List<QuestionData> CreateProtectionQuestions()
    {
        var list = new System.Collections.Generic.List<QuestionData>();

        list.Add(CreateQuestion(
            "A friend is in danger, what do you do?",
            new string[] { "Dash to pull them away", "Put yourself between them and danger", "Build something to help them escape" },
            new OrderType[] { OrderType.Speed, OrderType.Protection, OrderType.Creation }
        ));

        list.Add(CreateQuestion(
            "Your strength lies in…",
            new string[] { "Speed", "Endurance", "Imagination" },
            new OrderType[] { OrderType.Speed, OrderType.Protection, OrderType.Creation }
        ));

        list.Add(CreateQuestion(
            "When things go wrong, you…",
            new string[] { "React instantly", "Stay composed and protect others", "Look for an inventive fix" },
            new OrderType[] { OrderType.Speed, OrderType.Protection, OrderType.Creation }
        ));

        return list;
    }

    System.Collections.Generic.List<QuestionData> CreateCreationQuestions()
    {
        var list = new System.Collections.Generic.List<QuestionData>();

        list.Add(CreateQuestion(
            "You reach a broken path, what’s your move?",
            new string[] { "Leap across", "Wait for help", "Build a bridge" },
            new OrderType[] { OrderType.Speed, OrderType.Protection, OrderType.Creation }
        ));

        list.Add(CreateQuestion(
            "How do you help your team?",
            new string[] { "Lead from the front", "Defend everyone", "Design clever solutions" },
            new OrderType[] { OrderType.Speed, OrderType.Protection, OrderType.Creation }
        ));

        list.Add(CreateQuestion(
            "What inspires you most?",
            new string[] { "Adrenaline", "Safety", "Innovation" },
            new OrderType[] { OrderType.Speed, OrderType.Protection, OrderType.Creation }
        ));

        return list;
    }

    QuestionData CreateQuestion(string text, string[] options, OrderType[] orders)
    {
        QuestionData q = ScriptableObject.CreateInstance<QuestionData>();
        q.questionText = text;
        q.options = options;
        q.answerOrders = orders;

        string safeName = text.Length > 20 ? text.Substring(0, 20) : text;
        string assetPath = $"{savePath}/Q_{safeName.Replace(" ", "_")}.asset";
        AssetDatabase.CreateAsset(q, assetPath);
        AssetDatabase.SaveAssets();
        return q;
    }
    #endregion
}
