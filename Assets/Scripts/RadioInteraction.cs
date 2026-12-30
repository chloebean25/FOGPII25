using UnityEngine;
using TMPro;

public class RadioInteraction : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public RadioController radio;
    public TMP_Text interactionPrompt;

    [Header("Radio Controls")]
    public Collider powerKnob;
    public Collider stationButton1;
    public Collider stationButton2;
    public Collider stationButton3;

    [Header("Interaction Settings")]
    public float interactionDistance = 2f;
    public KeyCode interactKey = KeyCode.E;
    public float promptHideDelay = 0.15f;

    private float lastHitTime = -100f;
    private Collider lastControl;

    void Start()
    {
        interactionPrompt.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        Physics.SyncTransforms();
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            if (hit.collider == powerKnob || hit.collider == stationButton1 || hit.collider == stationButton2 || hit.collider == stationButton3)
            {
                lastControl = hit.collider;
                lastHitTime = Time.time;
            }
        }

        if (Time.time - lastHitTime > promptHideDelay)
        {
            lastControl = null;
            interactionPrompt.gameObject.SetActive(false);
            return;
        }

        if (lastControl == powerKnob)
        {
            if (Input.GetKeyDown(interactKey))
                radio.TogglePower();

            ShowPrompt(radio.IsPoweredOn() ? "(E) Turn off radio" : "(E) Turn on radio");
        }
        else if (lastControl == stationButton1)
        {
            HandleStation(0);
        }
        else if (lastControl == stationButton2)
        {
            HandleStation(1);
        }
        else if (lastControl == stationButton3)
        {
            HandleStation(2);
        }
    }

    private void HandleStation(int index)
    {
        if (!radio.IsPoweredOn())
        {
            ShowPrompt("Radio is powered off");
            return;
        }

        ShowPrompt("(E) " + radio.GetStationName(index));

        if (Input.GetKeyDown(interactKey))
            radio.ChangeStation(index);
    }

    private void ShowPrompt(string message)
    {
        interactionPrompt.text = message.Replace("(E)", "(" + interactKey.ToString() + ")");
        interactionPrompt.gameObject.SetActive(true);
    }
}