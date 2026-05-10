using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    public int delivered;
    [SerializeField] int totalBoxes;
    [SerializeField] TMP_Text deliveredText;
    [SerializeField] TMP_Text timeText;
    [SerializeField] TMP_Text finalTimeText;
    CanvasManager canvasManager;
    float time;
    float min;
    float sec;
    float finalMin;
    float finalSec;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasManager = this.GetComponent<CanvasManager>();
        min = 0;
        sec = 0;
        time = 0;
        delivered = 0;
        timeText.text = "Time: 00:00";
    }

    // Update is called once per frame
    void Update()
    {
        deliveredText.text = "delivered:"  + delivered.ToString() + "/" + totalBoxes.ToString();
        timeText.text = "Time: " + min.ToString("00") + ":" + sec.ToString("00");

        if(delivered >= totalBoxes)
        {
            canvasManager.Win();
            finalMin = min;
            finalSec = sec;
            finalTimeText.text = "Time: " + finalMin.ToString("00") + ":" + finalSec.ToString("00");
        }

        time += Time.deltaTime;
        if(time >= 1)
        {
            sec++;
            time = 0;

        }
        if (sec >= 60)
        {
            min++;
            sec = 0;
        }
    }
}
