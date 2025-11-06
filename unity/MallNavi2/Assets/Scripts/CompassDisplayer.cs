using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CompassDisplayer : MonoBehaviour
{
    public TMP_Text compassText;

    void Start()
    {
        Input.compass.enabled = true;
    }

    void Update()
    {
        float heading = Input.compass.trueHeading;
        compassText.text = $"Compass: {heading:F0}¡ã"; // ±£ÁôÕûÊı
    }
}
