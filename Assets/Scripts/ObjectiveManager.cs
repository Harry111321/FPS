using UnityEngine;
using TMPro;

public enum ObjectiveType
{
    GasContainer,
    Painting,
    Enemy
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

    public Objective[] objectives;

    void Start()
    {
        UpdateAllObjectives();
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
        foreach (Objective objective in objectives)
        {
            if (objective.itemsCollected < objective.itemsNeeded)
            {
                return;
            }
        }

        Debug.Log("ALL OBJECTIVES COMPLETED!");
    }
}