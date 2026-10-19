using TMPro;
using Unity.Mathematics.Geometry;
using Unity.VisualScripting;
using UnityEngine;

public class Clicker : MonoBehaviour
{
    [SerializeField] private float clickCounts;
    [SerializeField] private TextMeshProUGUI countClicks;
    void Start()
    {
        
    }

    void Update()
    {
        countClicks.text = clickCounts.ToString();
        clickCounts = Mathf.FloorToInt(clickCounts);
    }

    public void Click()
    {
        clickCounts += 1 * Time.deltaTime;
    }

}
