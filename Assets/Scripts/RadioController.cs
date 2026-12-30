using UnityEngine;
using TMPro;

public class RadioController : MonoBehaviour
{
    [Header("Radio Audio")]
    public AudioSource[] stationSources;

    [Header("Radio Display")]
    public Renderer radioScreen;
    public TMP_Text stationText;

    [Header("Screen Colors")]
    public Color screenOnColor = new Color(0.224f, 0.478f, 0.275f);
    public Color screenOffColor = new Color(0.078f, 0.153f, 0.114f);

    [Header("Radio Settings")]
    public bool startPoweredOn = false;

    private bool isPoweredOn;
    private int currentStation = 0;
    private Material screenMaterial;

    private string[] frequencies =
    {
        "97.5", "94.1", "105.9"
    };

    private string[] songNames =
    {
        "Static", "Days Like These", "Horizon"
    };

    void Start()
    {
        screenMaterial = radioScreen.material;

        isPoweredOn = startPoweredOn;

        foreach (AudioSource source in stationSources)
        {
            source.loop = true;
            source.mute = true;
            source.Play();
        }

        UpdateAudio();
        UpdateDisplay();
    }

    public void TogglePower()
    {
        isPoweredOn = !isPoweredOn;

        UpdateAudio();
        UpdateDisplay();
    }

    public void ChangeStation(int stationIndex)
    {
        if (stationIndex < 0 || stationIndex >= stationSources.Length || stationIndex >= frequencies.Length)
            return;

        if (!isPoweredOn)
            return;

        currentStation = stationIndex;

        UpdateAudio();
        UpdateDisplay();
    }

    private void UpdateAudio()
    {
        for (int i = 0; i < stationSources.Length; i++)
        {
            stationSources[i].mute = !isPoweredOn || i != currentStation;
        }
    }

    private void UpdateDisplay()
    {
        screenMaterial.SetColor("_BaseColor", isPoweredOn ? screenOnColor : screenOffColor);

        if (stationText != null)
        {
            stationText.text = isPoweredOn ? frequencies[currentStation] : "";
        }
    }

    public bool IsPoweredOn()
    {
        return isPoweredOn;
    }

    public string GetStationName(int index)
    {
        return frequencies[index] + " FM - " + songNames[index];
    }
}