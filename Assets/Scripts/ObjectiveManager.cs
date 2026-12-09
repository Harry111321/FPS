using UnityEngine;
using TMPro;

public enum ObjectiveType
{
    GasContainer,
    Painting,
}

public class ObjectiveManager : MonoBehaviour
{
    [System.Serializable]
    public class Objective
    {
        public ObjectiveType objectiveType;
        public string objectiveName;

        public int itemsNeeded;
        public int itemsCollected;

        public TextMeshProUGUI objectiveText;
    }

    [SerializeField] Objective[] objectives;

    [SerializeField] GameObject victoryPanel;

    [SerializeField] GameAudioManager audioManager;

    bool gameWon = false;

    void Start()
    {
        UpdateAllObjectives();

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    public void CompleteObjective(ObjectiveType type)
    {
        foreach (Objective objective in objectives)
        {
            if (objective.objectiveType == type)
            {
                if (objective.itemsCollected < objective.itemsNeeded)
                {
                    objective.itemsCollected++;

                    UpdateObjective(objective);
                }

                break;
            }
        }

        CheckAllObjectivesComplete();
    }

    void UpdateAllObjectives()
    {
        foreach (Objective objective in objectives)
        {
            UpdateObjective(objective);
        }
    }

    void UpdateObjective(Objective objective)
    {
        if (objective.itemsCollected >= objective.itemsNeeded)
        {
            objective.objectiveText.text =
                objective.objectiveName + " COMPLETE!";
        }
        else
        {
            objective.objectiveText.text =
                objective.objectiveName + ": " +
                objective.itemsCollected + " / " +
                objective.itemsNeeded;
        }
    }

    void CheckAllObjectivesComplete()
    {
        if (gameWon)
        {
            return;
        }

        foreach (Objective objective in objectives)
        {
            if (objective.itemsCollected < objective.itemsNeeded)
            {
                return;
            }
        }

        // All objectives completed!
        gameWon = true;

        audioManager.PlayVictoryMusic();

        Debug.Log("YOU WIN!");

        // Display Victory UI
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        // Pause the game
        Time.timeScale = 0f;

        // Unlock mouse cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}