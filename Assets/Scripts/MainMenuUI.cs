using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recordUI;
    public static MainMenuUI instance;


    void Start()
    {
        instance = this;
    }


    void Update()
    {
       recordUI.text = $"Record:{PlayerManager.instance.scoreRecord}"; 
    }
}
