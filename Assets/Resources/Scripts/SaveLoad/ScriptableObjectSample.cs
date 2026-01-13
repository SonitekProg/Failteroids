using UnityEngine;

[CreateAssetMenu(fileName = "DataSample", menuName = "Guillaume's Data/Create Sample ScriptableObject", order = 1)]
public class ScriptableObjectSample : ScriptableObject
{
    public string objectName;
    public string score;
    public Vector2 startPosition;
}
