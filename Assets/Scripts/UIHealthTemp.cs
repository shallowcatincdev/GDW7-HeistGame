using TMPro;
using UnityEngine;

public class UIHealthTemp : MonoBehaviour
{
    public Health h;
    public TextMeshProUGUI t;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        h = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        t = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (h != null && t != null)
        {
            t.text = h.hp.ToString();
        }
    }
}
