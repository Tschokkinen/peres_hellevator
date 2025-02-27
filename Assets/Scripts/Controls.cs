using UnityEngine;
using System;
using UnityEngine.EventSystems;

public class Controls : MonoBehaviour
{
    public static event EventHandler<SoulDeliveringArgs> NextSoul;
    public static event EventHandler<Line> SwitchLine;
    public static event EventHandler<Line> ShuffleLine;
    public static event EventHandler PeaceAndQuiet;
    public static event EventHandler Pause;

    [SerializeField] private AudioSource buttonSend;
    [SerializeField] private AudioSource buttonShuffle;
    [SerializeField] private AudioSource buttonSwitch;
    [SerializeField] private AudioSource buttonClearScreen;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            Ray ray;
            if (Input.touchCount > 0)
            {
                ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            }
            else
            {
                ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            }

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject.TryGetComponent<GameWorldButton>(out var button))
                {
                    ControlHandler(button.buttonType);
                }
            }
        }
    }

    private void ControlHandler(in ButtonType buttonType)
    {
        switch (buttonType)
        {
            case ButtonType.HeavenButton:
            case ButtonType.HellButton:
                buttonSend.Play();
                DeliverNextSoul(buttonType);
                break;
            case ButtonType.SwitchToHeavenLineButton:
            case ButtonType.SwitchToHellLineButton:
                buttonSwitch.Play();
                RequestLineSwitch(buttonType);
                break;
            case ButtonType.ShuffleHeavenLineButton:
            case ButtonType.ShuffleHellLineButton:
                buttonShuffle.Play();
                RequestLineShuffle(buttonType);
                break;
            case ButtonType.PeaceAndQuietButton:
                buttonClearScreen.Play();
                PeaceAndQuiet?.Invoke(this, EventArgs.Empty);
                break;
            case ButtonType.Exit:
                Pause?.Invoke(this, EventArgs.Empty);
                break;
        }
    }

    private void RequestLineShuffle(in ButtonType buttonType)
    {
        if (buttonType == ButtonType.ShuffleHeavenLineButton)
        {
            ShuffleLine?.Invoke(this, Line.HeavenLine);
        }
        else
        {
            ShuffleLine?.Invoke(this, Line.HellLine);
        }
    }

    private void RequestLineSwitch(in ButtonType buttonType)
    {
        if (buttonType == ButtonType.SwitchToHeavenLineButton)
        {
            SwitchLine?.Invoke(this, Line.HeavenLine);
        }
        else
        {
            SwitchLine?.Invoke(this, Line.HellLine);
        }
    }

    private void DeliverNextSoul(in ButtonType buttonType)
    {
        var soulDeliveringArgs = new SoulDeliveringArgs();
        if (buttonType == ButtonType.HeavenButton)
        {
            soulDeliveringArgs.Destination = Destination.Heaven;
            soulDeliveringArgs.SoulsLine = Line.HeavenLine;
        }
        else
        {
            soulDeliveringArgs.Destination = Destination.Hell;
            soulDeliveringArgs.SoulsLine = Line.HellLine;
        }
        NextSoul?.Invoke(this, soulDeliveringArgs);
    }
}
