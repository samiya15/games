using UnityEngine;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;

    public NPCTask currentTask;
    public bool hasItem = false;
    public string itemName = "";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AcceptTask(NPCTask task)
    {
        currentTask = task;
        Debug.Log("Accepted Task: " + task.taskName);
    }

    public void PickUpItem(string item)
    {
        hasItem = true;
        itemName = item;
        Debug.Log("Picked up: " + item);
    }

    public void DeliverItem()
    {
        hasItem = false;
        itemName = "";
        Debug.Log("Item Delivered");
    }
}