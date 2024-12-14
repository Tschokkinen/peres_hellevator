using UnityEngine;

public class Common : MonoBehaviour
{
    public static string HeavenTargetName;
    public static string HellTargetName;
    public static readonly int NormalPlusPoint = 1;
    public static readonly int NormalMinusPoint = -1;

    void Start()
    {
        HeavenTargetName = GameObject.Find("HeavenTarget").name;
        HellTargetName = GameObject.Find("HellTarget").name;
    }
}
