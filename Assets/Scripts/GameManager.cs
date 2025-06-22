using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.SceneManagement;
using System.Linq;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    // public static GameManager Instance { get; private set; }

    [SerializeField]
    private List<int> assignedIDs = new();
    [SerializeField] private GameObject[] movePointsHeaven; // Move points for souls
    [SerializeField] private GameObject[] movePointsHell; // Move points for souls
    [SerializeField] private GameObject soulToHell;
    [SerializeField] private GameObject soulToHeaven;
    [SerializeField] private GameObject soulToUnknown;
    [SerializeField] private GameObject soulToAnywhere;
    [SerializeField] private GameObject overcrowdedGO;
    [SerializeField] private bool gameOverTimerStarted;
    [SerializeField] private GameObject gameOverTimerPanel;
    [SerializeField] private GameOverTimer gameOverTimer;
    [SerializeField] private GameObject restartPanel;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private int currentHeavenPosInt; // Position for next soul in heaven line
    [SerializeField] private int currentHellPosInt; // Position for next soul in hell line
    [SerializeField] private TMP_Text pointsText; // Current points text
    [SerializeField] private int points; // Current points counter value
    [SerializeField] private GameObject gameOver;
    [SerializeField] private bool preventSpawn;
    [SerializeField] private int overCrowdingRemovePoints;
    [SerializeField] private bool overCrowdingBool;

    [Header("Interval given as a float")]

    [SerializeField] private float instantiateInterval;
    [SerializeField] private GameObject hellTarget; // Hell transform
    [SerializeField] private GameObject heavenTarget; // Heaven transform
    [SerializeField] private bool lineSwitchSpawnLock;

    public static event EventHandler<Line> MoveSoulsForward;

    // Instantiates souls at given interval
    private IEnumerator SoulInstantiater()
    {
        while (true)
        {
            CheckOverCrowding();
            double rnd = UnityEngine.Random.Range(0.0f, 15.0f);
            if (!preventSpawn && !lineSwitchSpawnLock)
            {
                Spawn(rnd);
            }
            // CheckOverCrowding();
            yield return new WaitForSeconds(instantiateInterval);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        SetTimeScale(1);
        gameOverTimerPanel.SetActive(false);
        gameOverTimerStarted = false;
        overcrowdedGO.SetActive(false);
        gameOver.SetActive(false);
        pauseMenuPanel.SetActive(false);
        currentHeavenPosInt = 0;
        currentHellPosInt = 0;
        // Get move points for souls
        movePointsHeaven = new GameObject[4];
        movePointsHeaven[0] = GameObject.Find("/Heaven_side/Heaven_line_pos_1");
        movePointsHeaven[1] = GameObject.Find("/Heaven_side/Heaven_line_pos_2");
        movePointsHeaven[2] = GameObject.Find("/Heaven_side/Heaven_line_pos_3");
        movePointsHeaven[3] = GameObject.Find("/Heaven_side/Heaven_line_pos_4");

        movePointsHell = new GameObject[4];
        movePointsHell[0] = GameObject.Find("/Hell_side/Hell_line_pos_1");
        movePointsHell[1] = GameObject.Find("/Hell_side/Hell_line_pos_2");
        movePointsHell[2] = GameObject.Find("/Hell_side/Hell_line_pos_3");
        movePointsHell[3] = GameObject.Find("/Hell_side/Hell_line_pos_4");

        // Get hell and heaven game object
        hellTarget = GameObject.Find("HellTarget");
        heavenTarget = GameObject.Find("HeavenTarget");
        gameOverTimer = GameObject.Find("GameOverTimer").GetComponent<GameOverTimer>();
        pointsText = GameObject.Find("/Canvas/Points").GetComponent<TMP_Text>();

        Soul.SoulDelivered += SoulDelivered; // Subscribe to soul delivered
        Controls.SwitchLine += SwitchLine;
        Controls.ShuffleLine += ShuffleLine;
        Controls.PeaceAndQuiet += PeaceAndQuiet;
        GameOverTimer.GameOver += GameOver;
        ButtonEvent.onClick += OnClickManager;
        Controls.Pause += Pause;

        StartCoroutine(SoulInstantiater());
    }

    public void RestartGame()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    // Soul spawner
    void Spawn(in double rnd)
    {
        GameObject nextSoul = null;
        if (rnd < 5.0f)
        {
            nextSoul = soulToHeaven;
        }
        else if (rnd > 5.0f && rnd < 11.0f)
        {
            nextSoul = soulToHell;
        }
        else if (rnd > 10.0f && rnd < 16.0f)
        {
            nextSoul = soulToAnywhere;
        }
        // else if (rnd > 15.0f)
        // {
        //     nextSoul = soulToUnknown;
        // }
        GameObject soul = Instantiate(nextSoul);
        Soul soulScript = soul.GetComponent<Soul>();
        soulScript.SetReady(this);
    }

    // Get new unique ID for soul
    public int AssignID()
    {
        int newID;
        bool existingIDFound;
        do
        {
            newID = UnityEngine.Random.Range(0, 1000);
            existingIDFound = assignedIDs.Contains(newID);
        }
        while (existingIDFound);

        assignedIDs.Add(newID);

        return newID;
    }

    public void FreeAssignedID(in int id)
    {
        assignedIDs.Remove(id);
    }

    private void CheckOverCrowding()
    {
        bool overCrowded = currentHeavenPosInt == 4 && currentHellPosInt == 4;
        // UnityEngine.Debug.Log("OverCroded bool: " + overCrowded);
        if (overCrowded && !gameOverTimerStarted)
        {
            overCrowdingBool = true;
            gameOverTimerStarted = true;
            preventSpawn = true;
            overcrowdedGO.SetActive(true);
            // UnityEngine.Debug.Log("OVERCRODED: TRIGGER CHAOS");

            gameOverTimerPanel.SetActive(true);

            // Use event to trigger timer
            gameOverTimer.StartTimer();
        }
        else if (!overCrowded)
        {
            RemoveSpawnStop();
            if (overCrowdingRemovePoints > 4)
            {
                RemoveOvercrowdingAlert();
            }
        }

        // if (overCrowdingRemovePoints > 4)
        // {
        //     RemoveOvercrowdingAlert();
        // }
    }

    private void RemoveSpawnStop()
    {
        preventSpawn = false;
    }

    private void RemoveOvercrowdingAlert()
    {
        overCrowdingBool = false;
        overCrowdingRemovePoints = 0;
        gameOverTimerStarted = false;
        preventSpawn = false;
        overcrowdedGO.SetActive(false);
        gameOverTimerPanel.SetActive(false);
        gameOverTimer.StopTimer();
    }

    private void GameOver(object sender, EventArgs e)
    {
        // Time.timeScale = 0;
        SetTimeScale(0);
        StartCoroutine(GameOverProcess());
    }

    private IEnumerator GameOverProcess()
    {
        gameOver.SetActive(true);
        yield return new WaitForSecondsRealtime(2.0f);
        gameOver.SetActive(false);
        restartPanel.SetActive(true);
    }

    private void Pause(object sender, EventArgs e)
    {
        SetTimeScale(0);
        pauseMenuPanel.SetActive(true);
    }

    private void Restart(object sender, EventArgs e)
    {
        SetTimeScale(0);
        restartPanel.SetActive(true);
    }

    private void SetTimeScale(int timeScale)
    {
        Time.timeScale = timeScale;
    }

    private void OnClickManager(object sender, GameObject buttonName)
    {
        if (buttonName.name == "RestartButton")
        {
            Scene scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.name);
        }
        else if (buttonName.name == "ResumeButton")
        {
            pauseMenuPanel.SetActive(false);
            SetTimeScale(1);
        }
    }

    // Give an instantiated soul a point in line.
    public Vector3 SetPos(in int assignedPos, in Line line)
    {
        Debug.Log($"SetPos: {assignedPos}");
        if (line == Line.HeavenLine)
        {
            return movePointsHeaven[assignedPos].transform.position;
        }
        else
        {
            return movePointsHell[assignedPos].transform.position;
        }
    }

    // Assign next free position to a new soul
    public int AssignPos(in Line line)
    {
        if (line == Line.HeavenLine && currentHeavenPosInt < 4) // If soul is in heaven line.
        {
            currentHeavenPosInt++;
            return currentHeavenPosInt;
        }
        else if (line == Line.HellLine && currentHellPosInt < 4) // Soul is in hell line.
        {
            currentHellPosInt++;
            return currentHellPosInt;
        }
        else
        {
            Debug.Log("Lines are full. Returning place 100.");
            return 100;
        }
    }

    // Decrement pos when a soul has been delivered
    public void DecrementPos(in Line line)
    {
        if (line == Line.HeavenLine) // If soul is in heaven line.
        {
            currentHeavenPosInt--;
            currentHeavenPosInt = currentHeavenPosInt < 0 ? 0 : currentHeavenPosInt;
        }
        else // If soul is in hell line.
        {
            currentHellPosInt--;
            currentHellPosInt = currentHellPosInt < 0 ? 0 : currentHellPosInt;
        }
    }

    public Line GetLine()
    {
        // bool soulToHeavenLine;
        Line line;

        // Check if one of the lines is full.
        bool spaceInHeavenLine = currentHeavenPosInt < 4;
        bool spaceInHellLine = currentHellPosInt < 4;

        // If one line is full and the other has space, direct soul to line that one automatically.
        if (!spaceInHeavenLine && spaceInHellLine)
        {
            line = Line.HellLine;
        }
        else if (spaceInHeavenLine && !spaceInHellLine)
        {
            line = Line.HeavenLine;
        }
        else
        {
            double rnd = UnityEngine.Random.Range(0, 10.0f);
            if (rnd < 5.0f && currentHeavenPosInt < 4)
            {
                line = Line.HeavenLine;
            }
            else
            {
                line = Line.HellLine;
            }
        }
        return line;
    }

    // Return heaven or hell vector3
    public Vector3 SendToHeavenOrHell(in Destination destination)
    {
        if (destination == Destination.Heaven)
        {
            return heavenTarget.transform.position;
        }
        else
        {
            return hellTarget.transform.position;
        }
    }

    // Receive soul delivered broadcast from soul
    private void SoulDelivered(object sender, Line line)
    {
        MoveSoulsForwardBroadcast(line); // Call without arguments
    }

    // When a soul has been delivered, send a broadcast to souls
    // that they can move forward one position 
    private void MoveSoulsForwardBroadcast(in Line line)
    {
        MoveSoulsForward?.Invoke(this, line);
    }

    public void SwitchLine(object sender, Line targetLine)
    {
        lineSwitchSpawnLock = true;

        if (targetLine == Line.HeavenLine)
        {
            if (currentHeavenPosInt <= 3)
            {
                TryToMoveSoul(
                    movePointsHeaven[currentHeavenPosInt],
                    movePointsHell[0],
                    Line.HeavenLine,
                    Line.HellLine
                );
            }
        }
        else if (targetLine == Line.HellLine)
        {
            if (currentHellPosInt <= 3)
            {
                TryToMoveSoul(
                    movePointsHell[currentHellPosInt],
                    movePointsHeaven[0],
                    Line.HellLine,
                    Line.HeavenLine
                );
            }
        }

        lineSwitchSpawnLock = false;
    }

    private void TryToMoveSoul(
        in GameObject targetMovePoint,
        in GameObject objectToMove,
        in Line newLine,
        in Line oldLine
        )
    {
        int maxColliders = 1;
        Collider[] hitColliders = new Collider[maxColliders];
        int numColliders = Physics.OverlapSphereNonAlloc(targetMovePoint.transform.position, 0.2f, hitColliders);

        // If no Soul detected in last assigned position plus one.
        if (numColliders == 0)
        {
            Collider[] hitCollider = new Collider[1];
            int hit = Physics.OverlapSphereNonAlloc(objectToMove.transform.position, 0.2f, hitCollider);
            for (int i = 0; i < hit; i++)
            {
                hitCollider[i].gameObject.GetComponent<Soul>().GetPlaceInLine(newLine);
                DecrementPos(oldLine);
                MoveSoulsForwardBroadcast(oldLine);
            }
        }
    }

    private void ShuffleLine(object sender, Line line)
    {
        if (line == Line.HeavenLine)
        {
            Shuffle(
                Vector3.left,
                currentHeavenPosInt,
                line
            );
        }
        else
        {
            Shuffle(
                Vector3.right,
                currentHellPosInt,
                line
            );
        }
    }

    private void Shuffle(in Vector3 rayDirection, in int currentPosInt, in Line line)
    {
        int maxHits = 4;
        RaycastHit[] hits = new RaycastHit[maxHits];

        Vector3 rayOrigin = new(0.0f, -4.0f, 0.0f);

        int hitCount = Physics.RaycastNonAlloc(rayOrigin, rayDirection, hits, 40.0f);

        GameObject[] hitSouls = new GameObject[hitCount];

        for (int i = 0; i < hitCount; i++)
        {
            hitSouls[i] = hits[i].collider.gameObject;
        }

        ShuffleHitTargets(hitSouls);

        for (int i = 0; i < currentPosInt; i++)
        {
            if (i < hitSouls.Length)
            {
                hitSouls[i].GetComponent<Soul>().GetNewPos(i, line);
            }
        }
    }

    private void ShuffleHitTargets<T>(T[] array)
    {
        System.Random random = new();
        int n = array.Length;
        for (int i = n - 1; i > 0; i--)
        {
            int j = random.Next(0, i + 1);
            (array[j], array[i]) = (array[i], array[j]);
        }
    }

    private void PeaceAndQuiet(object sender, EventArgs e)
    {
        GameObject[] allSoulsInScene = GameObject.FindGameObjectsWithTag("Soul");
        foreach (GameObject go in allSoulsInScene)
        {
            Destroy(go);
        }

        DeductPointCounter(allSoulsInScene.Length);
        RemoveOvercrowdingAlert();
    }

    // Point counter
    public void PointCounter(in int point)
    {
        points += point;
        if (overCrowdingBool && (point == 1)) overCrowdingRemovePoints++;
        UpdatePointsText();
        UnityEngine.Debug.Log($"Current points {points}.");
        if (points < 20)
        {
            instantiateInterval = 0.8f;
        }
        else if (points > 20)
        {
            instantiateInterval = 0.4f;
        }
        // else if (points > 50)
        // {
        //     instantiateInterval = 0.2f;
        // }
    }

    private void DeductPointCounter(in int points)
    {
        this.points -= points;
        UpdatePointsText();
        UnityEngine.Debug.Log($"Current points {points}.");
    }

    // Update points text after point increment / decrement
    private void UpdatePointsText()
    {
        pointsText.text = "Points: " + points.ToString();
    }

    private void OnDisable()
    {
        Soul.SoulDelivered -= SoulDelivered;
        Controls.SwitchLine -= SwitchLine;
        Controls.ShuffleLine -= ShuffleLine;
        Controls.PeaceAndQuiet -= PeaceAndQuiet;
        GameOverTimer.GameOver -= GameOver;
        ButtonEvent.onClick -= OnClickManager;
        Controls.Pause -= Pause;
    }
}
