using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Startbutton : MonoBehaviour
{
    public Button startbutton;
    // Start is called before the first frame update
    void Start()
    {
        startbutton.onClick.AddListener(switchtogame);
    }

    void switchtogame()
    {
        SceneManager.LoadScene(0);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
