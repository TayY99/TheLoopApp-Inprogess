using UnityEngine;

public class TapTester : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 3f);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                Debug.Log("Hit: " + hit.collider.gameObject.name);
            }
            else
            {
                Debug.Log("Hit nothing");
            }
        }
    }
}
