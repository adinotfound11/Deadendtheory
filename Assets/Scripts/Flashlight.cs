using UnityEngine;
using TMPro;

// press F for the torch
public class Flashlight : MonoBehaviour
{
    public Light flashlight;
    public TextMeshProUGUI batteryText;
    public float maxBattery = 100;
    public float drainSpeed = 2;
    public float rechargeSpeed = 1;

    float battery;

    void Start()
    {
        // full battery and light off
        battery = maxBattery;
        flashlight.enabled = false;
    }

    void Update()
    {
        // no battery use when paused
        if (Time.timeScale == 0)
        {
            return;
        }

        // F turns it on and off
        if (Input.GetKeyDown(KeyCode.F) && battery > 0)
        {
            flashlight.enabled = !flashlight.enabled;
        }

        // drain when on and charge when off
        if (flashlight.enabled)
        {
            battery -= drainSpeed * Time.deltaTime;
        }
        else
        {
            battery += rechargeSpeed * Time.deltaTime;
        }

        // keep it between 0 and max
        battery = Mathf.Clamp(battery, 0, maxBattery);

        // battery dead so light goes off
        if (battery <= 0)
        {
            flashlight.enabled = false;
        }

        // show battery on screen
        batteryText.text = "Battery: " + Mathf.CeilToInt(battery / maxBattery * 100) + "%";
    }
}
