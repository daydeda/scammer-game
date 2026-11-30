using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static UiKit;

/// <summary>
/// Generates the 2D Board screen of the 7-day story (the footprint board and the Circle).
/// Run Tools > Cyberbullying Game > Build Story Screens. The phone, the game UI and the diary are built at runtime.
/// Never hand-edit the generated scenes.
/// </summary>
static class StorySceneBuilders
{
    const string After = "Assets/Scenes/ProfileSetup.unity";
    static readonly Color Soft = new Color(0.36f, 0.27f, 0.2f);
    static readonly Color Wood = new Color(0.25f, 0.18f, 0.13f);
    static readonly Color Green = new Color(0.24f, 0.56f, 0.36f);

    [MenuItem("Tools/Cyberbullying Game/Build Story Screens (Board)")]
    static void BuildAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        BuildBoard();
    }

    // ---- Board ----

    static void BuildBoard()
    {
        var canvas = NewCanvasScene(out var scene);
        var c = canvas.gameObject.AddComponent<BoardController>();
        var so = new SerializedObject(c);

        var cork = Stretch("Cork", canvas);
        cork.gameObject.AddComponent<Image>().color = new Color(0.62f, 0.45f, 0.28f);
        Label("Title", canvas, "กระดานร่องรอย", 52, Color.white, FontStyle.Bold, new Vector2(-330f, 470f), new Vector2(1000f, 70f), TextAnchor.MiddleLeft);
        Label("Subtitle", canvas, "ทุกอย่างที่เราเปิดเผยออนไลน์ คนอื่นเห็นและเอาไปใช้ได้", 26, new Color(1f, 0.95f, 0.85f), FontStyle.Normal, new Vector2(-330f, 410f), new Vector2(1000f, 40f), TextAnchor.MiddleLeft);

        var cards = new GameObject[12];
        var texts = new Text[12];
        for (int i = 0; i < 12; i++)
        {
            var color = new Color(1f, 0.93f, 0.55f);
            var note = Box("Pin" + i, canvas, new Vector2(-770f + (i % 4) * 280f, 190f - (i / 4) * 200f), new Vector2(250f, 180f), color);
            note.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(i * 12.9898f) * 4f);
            Circle("Tack", note, new Vector2(0f, 80f), 22f, Error);
            texts[i] = Label("Text", note, "", 24, DarkText, FontStyle.Normal, new Vector2(0f, -10f), new Vector2(220f, 140f));
            cards[i] = note.gameObject;
        }
        BindArray(so, "pinCards", cards);
        BindArray(so, "pinTexts", texts);
        Bind(so, "emptyText", Label("Empty", canvas, "ยังไม่มีอะไรบนกระดาน\nยิ่งเปิดเผยน้อย คนอื่นก็ยิ่งมีอะไรให้ใช้น้อย", 34, Color.white, FontStyle.Bold, new Vector2(-330f, 0f), new Vector2(900f, 140f)));

        var circle = Box("Circle", canvas, new Vector2(620f, -10f), new Vector2(560f, 900f), Wood);
        Label("Title", circle, "วงเพื่อน", 36, Color.white, FontStyle.Bold, new Vector2(0f, 400f), new Vector2(500f, 50f), TextAnchor.MiddleLeft);
        var names = new Text[7];
        var states = new Text[7];
        for (int i = 0; i < 7; i++)
        {
            var row = Box("Member" + i, circle, new Vector2(0f, 310f - i * 105f), new Vector2(510f, 92f), Soft);
            names[i] = Label("Name", row, "", 28, Color.white, FontStyle.Bold, new Vector2(0f, 18f), new Vector2(470f, 40f), TextAnchor.MiddleLeft);
            states[i] = Label("State", row, "", 22, new Color(0.93f, 0.87f, 0.78f), FontStyle.Normal, new Vector2(0f, -20f), new Vector2(470f, 34f), TextAnchor.MiddleLeft);
        }
        BindArray(so, "circleNames", names);
        BindArray(so, "circleStates", states);

        MakeButton("Close", canvas, "ปิดกระดาน", new Vector2(-330f, -470f), new Vector2(420f, 80f), Green, Color.white, c.Close);
        so.ApplyModifiedPropertiesWithoutUndo();
        SaveScene(scene, "Assets/Scenes/Board.unity", After);
    }
}
