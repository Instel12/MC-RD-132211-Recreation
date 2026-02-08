using System.Collections;
using UnityEngine;

public class PlaceStuff : MonoBehaviour
{
    public static PlaceStuff instance;

    public GameObject block;
    public Transform _camera;
    public float reach = 6f;
    public LayerMask blockMask;
    public GameObject world;

    private void Awake()
    {
        instance = this;
    }

    void Update()
    {
        Ray ray = new Ray(_camera.position, _camera.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, reach))
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 placePos = hit.point + hit.normal * 0.5f;

                placePos.x = Mathf.Round(placePos.x);
                placePos.y = Mathf.Round(placePos.y);
                placePos.z = Mathf.Round(placePos.z);

                if (!Physics.CheckBox(placePos, Vector3.one * 0.45f, Quaternion.identity, blockMask, QueryTriggerInteraction.Ignore))
                {
                    Instantiate(block, placePos, Quaternion.identity, world.transform);
                }
            }

            if (Input.GetMouseButtonDown(1))
            {
                Destroy(hit.collider.transform.parent.gameObject);
            }
        }
    }
}
