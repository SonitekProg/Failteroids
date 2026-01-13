using UnityEngine;

public class ScriptableObjectTest : MonoBehaviour
{
    public ScriptableObjectSample sample;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(sample.objectName + sample.score + sample.startPosition);
    }
}
