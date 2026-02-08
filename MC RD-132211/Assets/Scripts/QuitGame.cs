using System.Collections;
using UnityEngine;
using UnityEditor;

public class QuitGame : MonoBehaviour
{
    public static QuitGame instance;

    // Make the script accessible anywhere
    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            generate.instance.saveworld();
            StartCoroutine(waituntilclosething());
        }
    }
    private IEnumerator waituntilclosething()
    {
        yield return null;
        Application.Quit();
        EditorApplication.isPlaying = false;
    }

}
