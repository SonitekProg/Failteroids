using UnityEngine;

public class JSONExample : MonoBehaviour
{
    private void Start()
    {
        SampleData sample = new SampleData();
        sample.name = "Dave";
        sample.score = -5;

        string data = JsonUtility.ToJson(sample, true);
        Debug.Log(data);

        string JSON = "{\n\t\"name\": \"Alice\",\n\t\"score\": 90.34\n}";
        SampleData sample2 = JsonUtility.FromJson(JSON, typeof(SampleData)) as SampleData;
        sample2 = JsonUtility.FromJson<SampleData>(JSON);
    }
}
