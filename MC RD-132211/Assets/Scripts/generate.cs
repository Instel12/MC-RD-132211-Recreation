using System.Text;
using UnityEngine;

public class generate : MonoBehaviour
{
    public static generate instance;
    public GameObject blockPrefab;
    public GameObject world;

    [Header("The full sized world lagged way too much, if you want to try it, go ahead.")]
    public int width = 64;
    public int height = 32;
    public int depth = 64;


    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (PlayerPrefs.HasKey("world"))
        {
            loadexisting();
        }
        else
        {
            createnew();
        }
    }

    void createnew()
    {
        for (int i = 0; i < height; i++)
        {
            for (int e = 0; e < width; e++)
            {
                for (int j = 0; j < depth; j++)
                {
                    Instantiate(blockPrefab, new Vector3(e, -i, j), Quaternion.identity, world.transform);
                }
            }
        }
    }

    public void saveworld()
    {
        StringBuilder sb = new StringBuilder();

        foreach (Transform block in world.transform)
        {
            Vector3 p = block.position;
            sb.Append(p.x).Append(",").Append(p.y).Append(",").Append(p.z).Append("|");
        }

        PlayerPrefs.SetString("world", sb.ToString());
        PlayerPrefs.Save();

        Debug.Log("World Saved");
    }

    void loadexisting()
    {
        string data = PlayerPrefs.GetString("world");

        string[] blocks = data.Split('|');

        foreach (string b in blocks)
        {
            if (string.IsNullOrEmpty(b)) continue;

            string[] v = b.Split(',');

            float x = float.Parse(v[0]);
            float y = float.Parse(v[1]);
            float z = float.Parse(v[2]);

            Instantiate(blockPrefab, new Vector3(x, y, z), Quaternion.identity, world.transform);
        }
    }
}
