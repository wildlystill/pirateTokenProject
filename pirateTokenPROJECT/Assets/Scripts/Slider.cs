using UnityEngine;
using UnityEngine.UI;

public class Slider : MonoBehaviour
{
    public UnityEngine.UI.Slider spawnSlider;
    public static int spawnAmount = 3;
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnSlider.minValue = 3;
        spawnSlider.maxValue = 8;
        spawnSlider.wholeNumbers = false;

       // spawnSlider.value = 5;

      //  spawnSlider.onValueChanged.AddListener(SliderSetSpawnAmount);

        spawnSlider.onValueChanged.AddListener(SliderSetSpawnAmount);
        SliderSetSpawnAmount(5);
    }



    void SliderSetSpawnAmount(float value)
    {
        if (value < 4f)
        {
            spawnAmount = 3;
            spawnSlider.SetValueWithoutNotify(3);
        }
        else if (value < 6.5f)
        {
            spawnAmount = 5;
            spawnSlider.SetValueWithoutNotify(5);

        }
        else
        {
            spawnAmount = 9;
            spawnSlider.SetValueWithoutNotify(9);
        }

        Debug.Log(" Spawn Amount: " + spawnAmount);
    }
}


