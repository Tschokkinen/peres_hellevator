using UnityEngine;
using System;

public class Soul : MonoBehaviour
{
    GameManager gameManager;
    [SerializeField] private int id;
    [SerializeField] private int currentPos;

    // Soul type (set in Inspector)
    [SerializeField] private SoulType soulType;

    // Used to check if soul isn't already sent to heaven or hell.
    [SerializeField] private bool alreadyDelivered;
    [SerializeField] private Line line;
    public static event EventHandler<Line> SoulDelivered;

    // Set up soul on enable
    private void OnEnable()
    {
        // gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        GameManager.MoveSoulsForward += GetNextPos; // Subscribe to moveSoulsForward brodcast
        Controls.NextSoul += AmINext; // Subscribe to nextSoul broadcast
        // SetReady();
    }

    // Set soul ready
    public void SetReady(GameManager gameManager)
    {
        this.gameManager = gameManager;
        id = gameManager.AssignID();
        line = gameManager.GetLine(); // Get line of choise for soul: heaven (true) or hell (false).
        // id = GameManager.Instance.AssignID();
        // line = GameManager.Instance.GetLine(); // Get line of choise for soul: heaven (true) or hell (false).
        GetPlaceInLine(line);
        alreadyDelivered = false;
    }

    public void GetPlaceInLine(in Line line)
    {
        this.line = line;
        currentPos = gameManager.AssignPos(line) - 1;
        if (currentPos == 99)
        {
            Debug.Log("Destroying object that has no place in line.");
            Destroy(this.gameObject);
        }
        else
        {
            Debug.Log($"currentPos sent to SetPos: {currentPos}");
            transform.position = gameManager.SetPos(currentPos, line);
            if (transform.position.x > 0.2)
            {
                gameObject.GetComponent<SpriteRenderer>().flipX = true;
            }
            else
            {
                gameObject.GetComponent<SpriteRenderer>().flipX = false;
            }
        }
    }

    // Receive event for next position if a soul has been delivered
    public void GetNextPos(object sender, Line line)
    {
        if (line == this.line) // Is Soul on line from which soul was delivered.
        {
            currentPos--;
            if (currentPos < 0) // Prevent currentPos from going out of range
            {
                currentPos = 0;
            }
            else
            {
                transform.position = gameManager.SetPos(currentPos, this.line);
            }
        }
    }

    // Get new position: used when shuffling the line.
    public void GetNewPos(in int newPos, in Line line)
    {
        currentPos = newPos;
        transform.position = gameManager.SetPos(currentPos, line);
    }

    // Broadcast that a soul has been delivered
    private void SoulDeliveredBroadcast(Line line)
    {
        SoulDelivered?.Invoke(this, line);
    }

    // Receive broadcast for next soul in line to be delivered
    private void AmINext(object sender, SoulDeliveringArgs args)
    {
        if (line == args.SoulsLine)
        {
            if (currentPos == 0 && !alreadyDelivered)
            {
                transform.position = gameManager.SendToHeavenOrHell(args.Destination);
                alreadyDelivered = true;
            }
        }
    }

    // De-subscribe to broadcasts on disable
    private void OnDisable()
    {
        Controls.NextSoul -= AmINext;
        GameManager.MoveSoulsForward -= GetNextPos;
    }

    private void OnDestroy()
    {
        gameManager.FreeAssignedID(id);
        gameManager.DecrementPos(line); // Decrement posInt

        // Broadcast a notification that a soul has been delivered.
        SoulDeliveredBroadcast(line);
    }

    // Detect collision with hell or heaven trigger when a soul has been delivered
    void OnTriggerEnter(Collider collider)
    {
        if (collider.name == Common.HellTargetName && (soulType == SoulType.HellSoul || soulType == SoulType.AnythingGoesSoul))
        {
            gameManager.PointCounter(Common.NormalPlusPoint);
        }
        else if (collider.name == Common.HellTargetName && soulType == SoulType.HeavenSoul)
        {
            gameManager.PointCounter(Common.NormalMinusPoint);
        }
        else if (collider.name == Common.HeavenTargetName && (soulType == SoulType.HeavenSoul || soulType == SoulType.AnythingGoesSoul))
        {
            gameManager.PointCounter(Common.NormalPlusPoint);
        }
        else if (collider.name == Common.HeavenTargetName && soulType == SoulType.HellSoul)
        {
            gameManager.PointCounter(Common.NormalMinusPoint);
        }

        if (this.gameObject != null) Destroy(this.gameObject, 0.5f);
        Debug.Log("Soul delivered");
    }
}
