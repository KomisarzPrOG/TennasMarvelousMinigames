using UnityEngine;
using UnityEngine.UI;

public class TestButton : MonoBehaviour
{
    public Button button;
    public ScoreSender scoreSender;

    private void Start()
    {
        button.onClick.AddListener(() => scoreSender.SendTestScore());
    }
}
