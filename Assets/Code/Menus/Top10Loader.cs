using UnityEngine;

public class Top10Loader : MonoBehaviour
{
    public TMPro.TextMeshProUGUI textMeshPro;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private async void Start()
    {
        var top10Data = await FirebaseManager.instance.GetTop10();
        string top = "";
        int i = 0;
        foreach (var top10 in top10Data)
        {
            top += (i++ + 1) + " " + top10.Username + " - " + top10.Prestige + "<br>";

        }
        textMeshPro.text = top;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
