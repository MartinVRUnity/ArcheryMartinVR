using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio; // Required to use the AudioMixer!
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BowStringController : MonoBehaviour
{
    [SerializeField]
    private BowString bowStringRenderer;

    private XRGrabInteractable interactable;

    [SerializeField]
    private Transform midPointGrabObject, midPointVisualObject, midPointParent;

    [SerializeField]
    private float bowStringStretchLimit = 0.3f;

    private Transform interactor;

    private float strength, previousStrength;

    [SerializeField]
    private float stringSoundThreshold = 0.001f;

    [SerializeField]
    private AudioSource audioSource;

    [Header("Audio Focus Settings")]
    [SerializeField]
    private AudioMixer audioMixer; // Drag your MainMixer here in the Inspector!

    [Tooltip("How quiet the environment gets at full pull (in decibels). -15dB is a soft whisper, -80dB is silent.")]
    [SerializeField]
    private float targetFocusedVolumedB = -15f;

    public UnityEvent OnBowPulled;
    public UnityEvent<float> OnBowReleased;

    private void Awake()
    {
        interactable = midPointGrabObject.GetComponent<XRGrabInteractable>();
    }

    private void Start()
    {
        interactable.selectEntered.AddListener(PrepareBowString);
        interactable.selectExited.AddListener(ResetBowString);
    }

    private void ResetBowString(SelectExitEventArgs arg0)
    {
        OnBowReleased?.Invoke(strength);
        strength = 0;
        previousStrength = 0;
        audioSource.pitch = 1;
        audioSource.Stop();

        interactor = null;
        midPointGrabObject.localPosition = Vector3.zero;
        midPointVisualObject.localPosition = Vector3.zero;

        // Reset the environment volume back to full (0dB) when released
        SetEnvironmentVolume(0f);

        // FIXED: Passing the position here prevents a null reference error on release
        if (bowStringRenderer != null)
        {
            bowStringRenderer.CreateString(midPointVisualObject.position);
        }
    }

    private void PrepareBowString(SelectEnterEventArgs arg0)
    {
        interactor = arg0.interactorObject.transform;
        OnBowPulled?.Invoke();
    }

    private void Update()
    {
        if (interactor != null)
        {
            //convert bow string mid point position to the local space of the MidPoint
            Vector3 midPointLocalSpace =
                midPointParent.InverseTransformPoint(midPointGrabObject.position); // localPosition

            //get the offset
            float midPointLocalZAbs = Mathf.Abs(midPointLocalSpace.z);

            previousStrength = strength;

            HandleStringPushedBackToStart(midPointLocalSpace);

            HandleStringPulledBackTolimit(midPointLocalZAbs, midPointLocalSpace);

            HandlePullingString(midPointLocalZAbs, midPointLocalSpace);

            bowStringRenderer.CreateString(midPointVisualObject.position);

            // DYNAMIC AUDIO FOCUS:
            // This maps your exact 'strength' value to smoothly lower the volume of the Environment group
            float currentVolume = Mathf.Lerp(0f, targetFocusedVolumedB, strength);
            SetEnvironmentVolume(currentVolume);
        }
    }

    private void SetEnvironmentVolume(float volumeDb)
    {
        if (audioMixer != null)
        {
            // Changes the volume slider on the "EnvVolume" parameter we exposed
            audioMixer.SetFloat("EnvVolume", volumeDb);
        }
    }

    private void HandlePullingString(float midPointLocalZAbs, Vector3 midPointLocalSpace)
    {
        // FIXED: Changed to > 0 so the string tracks along the positive Z axis toward you
        if (midPointLocalSpace.z > 0 && midPointLocalZAbs < bowStringStretchLimit)
        {
            if (audioSource.isPlaying == false && strength <= 0.01f)
            {
                audioSource.Play();
            }

            strength = Remap(midPointLocalZAbs, 0, bowStringStretchLimit, 0, 1);
            midPointVisualObject.localPosition = new Vector3(0, 0, midPointLocalSpace.z);

            PlaySringPullinSound();
        }
    }

    private void PlaySringPullinSound()
    {
        //Check if we have moved the string enought to play the sound unpause it
        if (Mathf.Abs(strength - previousStrength) > stringSoundThreshold)
        {
            if (strength < previousStrength)
            {
                //Play string sound in reverse if we are pusing the string towards the bow
                audioSource.pitch = -1;
            }
            else
            {
                //Play the sound normally
                audioSource.pitch = 1;
            }
            audioSource.UnPause();
        }
        else
        {
            //if we stop moving Pause the sounds
            audioSource.Pause();
        }
    }

    private float Remap(float value, int fromMin, float fromMax, int toMin, int toMax)
    {
        return (value - fromMin) / (fromMax - fromMin) * (toMax - toMin) + toMin;
    }

    private void HandleStringPulledBackTolimit(float midPointLocalZAbs, Vector3 midPointLocalSpace)
    {
        // FIXED: Changed to > 0 and positive stretch limit to cap the movement cleanly
        if (midPointLocalSpace.z > 0 && midPointLocalZAbs >= bowStringStretchLimit)
        {
            audioSource.Pause();
            strength = 1;
            midPointVisualObject.localPosition = new Vector3(0, 0, bowStringStretchLimit);
        }
    }

    private void HandleStringPushedBackToStart(Vector3 midPointLocalSpace)
    {
        // FIXED: Changed to <= 0 to instantly clamp it if pushed toward the wood
        if (midPointLocalSpace.z <= 0)
        {
            audioSource.pitch = 1;
            audioSource.Pause();
            strength = 0;
            midPointVisualObject.localPosition = Vector3.zero;
        }
    }
}