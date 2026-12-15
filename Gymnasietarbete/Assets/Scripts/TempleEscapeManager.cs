using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TempleEscapeManager : MonoBehaviour
{
    [Header("Escape Timer")]
    public float escapeDuration = 30f;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI statusText;

    [Header("Camera Shake")]
    public Transform cameraTransform;
    public float shakeIntensity = 0.12f;

    [Header("Falling Debris Spawners")]
    public GameObject fallingRockPrefab;
    public List<Transform> rockSpawnPoints = new();
    public float rockSpawnInterval = 0.8f;

    [Header("Exit Door")]
    public GameObject exitGate;
    public ItemDefinition requiredIdolItem;

    private float timeRemaining;
    private bool escaping = false;
    private bool escaped = false;
    private Vector3 originalCamLocalPos;
    public PlayerMovement player;
    public GameObject boulderTrigger;
    public GameObject boulder;

    private void Start()
    {
        if (timerText != null) timerText.gameObject.SetActive(false);
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    public void StartEscapeSequence()
    {
        if (escaping) return;

        escaping = true;
        timeRemaining = escapeDuration;

        if (timerText != null) timerText.gameObject.SetActive(true);
        if (statusText != null)
        {
            statusText.text = "<color=#F59E0B><b>SIMON SAYS:</b></color> 'Run, explorer! Thirty seconds until the roof caves in!'";
        }

        if (cameraTransform != null)
        {
            originalCamLocalPos = cameraTransform.localPosition;
        }
<<<<<<< HEAD
<<<<<<< HEAD
        player.moveSpeed = 5f;
        exitGate.SetActive(true);
        boulderTrigger.SetActive(true);
=======

>>>>>>> parent of 7df0d22 (quality fixes)
=======

>>>>>>> parent of 7df0d22 (quality fixes)
        StartCoroutine(SpawnRocksRoutine());
    }

    private void Update()
    {
        if (!escaping || escaped) return;

        timeRemaining -= Time.deltaTime;

        if (timerText != null)
        {
            timerText.text = $"COLLAPSE IN: {Mathf.Max(0f, timeRemaining):F1}s";
            if (timeRemaining <= 10f) timerText.color = Color.red;
        }

        // Subtle continuous rumble shake
        if (cameraTransform != null)
        {
            Vector2 offset = Random.insideUnitCircle * shakeIntensity;
            cameraTransform.localPosition = originalCamLocalPos + new Vector3(offset.x, offset.y, 0f);
        }

        if (timeRemaining <= 0f)
        {
            TriggerCollapseFailure();
        }
       
    }

    private IEnumerator SpawnRocksRoutine()
    {
        while (escaping && !escaped)
        {
            if (fallingRockPrefab != null && rockSpawnPoints.Count > 0)
            {
                Transform spawn = rockSpawnPoints[Random.Range(0, rockSpawnPoints.Count)];
                Instantiate(fallingRockPrefab, spawn.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(rockSpawnInterval);
        }
    }

    public void CompleteEscape(Inventory playerInventory)
    {
        if (!escaping || escaped) return;

        escaped = true;
        escaping = false;

        if (cameraTransform != null) cameraTransform.localPosition = originalCamLocalPos;
        if (timerText != null) timerText.gameObject.SetActive(false);
        if (exitGate != null) exitGate.SetActive(false);

        if (statusText != null)
        {
            statusText.text = "YOU ESCAPED WITH THE IDOL! Simon's trap failed!";
        }
    }

    private void TriggerCollapseFailure()
    {
        escaping = false;
        if (cameraTransform != null) cameraTransform.localPosition = originalCamLocalPos;
        if (statusText != null) statusText.text = "BURIED IN THE TEMPLE! Restarting...";
        Invoke(nameof(ReloadScene), 1.5f);
        player.moveSpeed = 5f;
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}