using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FirstBridgePuzzle : MonoBehaviour
{
    [Header("Targets & Required Hit Order")]
    public List<PuzzleTarget> allTargets = new();
    public List<string> requiredOrder = new() { "Sun", "Eagle", "Moon", "Serpent" };

    [Header("Drawbridge & Chains")]
    public Transform drawbridgePivot;
    public List<GameObject> bridgeChains = new();
    public float raisedAngle = -90f;
    public float loweredAngle = 0f;
    public float dropSpeed = 180f;

    [Header("Status Text")]
    public TextMeshProUGUI statusText;

    private int currentStep = 0;
    private bool solved = false;

    private void Start()
    {
        if (drawbridgePivot != null)
        {
            drawbridgePivot.localEulerAngles = new Vector3(0f, 0f, raisedAngle);
        }

        foreach (var target in allTargets)
        {
            if (target != null) target.Init(this);
        }

        SetStatus("Simon says: 'Break the bridge latches in the right order!'");
    }

    public void RegisterTargetHit(PuzzleTarget hitTarget)
    {
        if (solved) return;

        if (hitTarget.targetID == requiredOrder[currentStep])
        {
            if (currentStep < bridgeChains.Count && bridgeChains[currentStep] != null)
            {
                bridgeChains[currentStep].SetActive(false);
            }

            currentStep++;
            SetStatus($"Latch broken! ({currentStep}/{requiredOrder.Count})");

            if (currentStep >= requiredOrder.Count)
            {
                solved = true;
                SetStatus("CRASH! All latches broken—the drawbridge drops!");
                StartCoroutine(DropBridgeRoutine());
            }
        }
        else
        {
            SetStatus($"Wrong target ({hitTarget.targetID})! The latches re-engage.");
            ResetAllTargets();
        }
    }

    private IEnumerator DropBridgeRoutine()
    {
        if (drawbridgePivot == null) yield break;

        float currentAngle = raisedAngle;
        while (!Mathf.Approximately(currentAngle, loweredAngle))
        {
            currentAngle = Mathf.MoveTowards(currentAngle, loweredAngle, dropSpeed * Time.deltaTime);
            drawbridgePivot.localEulerAngles = new Vector3(0f, 0f, currentAngle);
            yield return null;
        }
    }

    private void ResetAllTargets()
    {
        currentStep = 0;
        foreach (var target in allTargets)
        {
            if (target != null) target.ResetTarget();
        }
        foreach (var chain in bridgeChains)
        {
            if (chain != null) chain.SetActive(true);
        }
    }

    private void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
        Debug.Log(msg);
    }
}