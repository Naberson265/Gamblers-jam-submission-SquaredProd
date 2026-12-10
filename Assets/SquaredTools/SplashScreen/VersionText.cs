using UnityEngine;
using TMPro;

public class VersionText : MonoBehaviour
{
    void Update()
    {
        GetComponent<TMP_Text>().text = $"v{Application.version.ToString()}";
    }
}
