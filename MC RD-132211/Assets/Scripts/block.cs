using UnityEngine;

public class block : MonoBehaviour
{
    public static block instance;
    public Material grass;
    public Material stone;
    private Renderer renderer;

    // Make the script accessible anywhere
    private void Awake()
    {
        instance = this;
        renderer = GetComponent<Renderer>();
    }

    void Start()
    {
        if (this.transform.position.y == 0)
        {
            renderer.material = grass;
        }
        else
        {
            renderer.material = stone;
        }
    }
}
