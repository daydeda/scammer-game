using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The footprint board, read up close: every detail the player has revealed (pins), and the Circle of people they let in.
/// Opened from the corkboard in the bedroom.
/// </summary>
public class BoardController : MonoBehaviour
{
    [SerializeField] GameObject[] pinCards;
    [SerializeField] Text[] pinTexts;
    [SerializeField] Text emptyText;
    [SerializeField] Text[] circleNames;
    [SerializeField] Text[] circleStates;

    static readonly string[] StatusWords = { "รับแล้ว", "ไม่รับ", "บล็อก" };

    void Start()
    {
        var pins = GameSession.Pins;
        emptyText.gameObject.SetActive(pins.Count == 0);
        for (int i = 0; i < pinCards.Length; i++)
        {
            bool used = i < pins.Count;
            pinCards[i].SetActive(used);
            if (used) pinTexts[i].text = pins[i].text + "\n<size=22>" + Story.DayName(pins[i].day) + "</size>";
        }

        var names = GameSession.CircleNames();
        for (int i = 0; i < circleNames.Length; i++)
        {
            bool used = i < names.Count;
            circleNames[i].transform.parent.gameObject.SetActive(used);
            if (!used) continue;
            var status = GameSession.Status(names[i]);
            int trust = GameSession.Trust(names[i]);
            circleNames[i].text = names[i];
            circleStates[i].text = StatusWords[(int)status.Value] + (trust != 0 ? $"  ไว้ใจ {(trust > 0 ? "+" : "")}{trust}" : "");
        }
    }

    public void Close()
    {
        if (!AppScreen.Close()) SceneManager.LoadScene("MainMenu");
    }
}
