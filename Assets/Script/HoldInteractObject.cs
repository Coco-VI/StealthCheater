using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using TMPro;

public class HoldInteractObject : MonoBehaviour, IInteractable
{
    [Header("Hold Settings")]
    public float holdDuration = 10f;

    [Header("UI Elements")]
    public GameObject cheatMessage;
    public GameObject copyingMessage;

    [Header("Book Visual")]
    public GameObject bookPrefab;
    public float bookHeightOffset = 1.1f;
    public float forwardOffset = 0.4f;   

    private GameObject spawnedBook;


    private bool isCompleted = false;
    private bool isHolding = false;

    void Awake()
    {
        enabled = false;

        if (copyingMessage != null)
            copyingMessage.SetActive(false);

        if (cheatMessage != null)
            cheatMessage.SetActive(false);
    }

    public void ActivateAsCheatTable()
    {
        enabled = true;

        if (cheatMessage != null)
            cheatMessage.SetActive(true);

        if (bookPrefab == null)
        {
            Debug.LogError("BOOK PREFAB NULL !");
            return;
        }

        Renderer rend = GetComponentInChildren<Renderer>();

        if (rend != null)
        {
            float tableTop = rend.bounds.max.y;

            Vector3 spawnPos = new Vector3(
                transform.position.x,
                tableTop + 0.05f,
                transform.position.z + 0.5f
            );

            Quaternion spawnRot =
                transform.rotation * Quaternion.Euler(0f, 0f, 90f);

            spawnedBook = Instantiate(bookPrefab, spawnPos, spawnRot);

            Debug.Log("Livre instancié sur : " + gameObject.name);
        }
    }

    public void Interact()
    {
        if (!isCompleted && !isHolding)
        {
            StartCoroutine(HoldRoutine());
        }
    }

    IEnumerator HoldRoutine()
    {
        isHolding = true;

        if (copyingMessage != null)
            copyingMessage.SetActive(true);

        float timer = 0f;

        while (timer < holdDuration)
        {
            if (!Keyboard.current.eKey.isPressed)
            {
                if (copyingMessage != null)
                    copyingMessage.SetActive(false);

                isHolding = false;
                yield break;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        CompleteInteraction();
    }

    void CompleteInteraction()
    {
        isCompleted = true;

        if (GameManager.Instance != null)
            GameManager.Instance.ObjectCompleted();

        if (cheatMessage != null)
            cheatMessage.SetActive(false);

        if (spawnedBook != null)
            Destroy(spawnedBook);

        enabled = false;
    }
}