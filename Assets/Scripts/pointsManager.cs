using TMPro;
using UnityEngine;

public class pointsManager : MonoBehaviour
{
    public TMP_Text pointsLabel;

    public float multiplier = 1.0f;
    public float points = 0;

    public void addPoints()
    {
        
        points += 100;
        pointsLabel.text = "Points : " + Mathf.FloorToInt(points*multiplier);
        if(multiplier < 4.1f)
            multiplier += 0.1f;
    }
}
