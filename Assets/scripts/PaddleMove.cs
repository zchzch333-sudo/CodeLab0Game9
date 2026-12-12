using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleMove : MonoBehaviour
{
    public float minX = -7;
    public float maxX = 7;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(
            Mouse.current.position.ReadValue());

        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 mousePosition = ray.GetPoint(distance);

            if (mousePosition.x > minX && mousePosition.x < maxX)
            {
                transform.position = new Vector3(
                    mousePosition.x,
                    transform.position.y,
                    transform.position.z);
            }
        }
    }
}