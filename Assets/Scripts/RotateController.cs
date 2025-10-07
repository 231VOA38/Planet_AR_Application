using UnityEngine;

public class RotateController : MonoBehaviour
{
    // this variable is used for attaching the game object
    public GameObject planetobject;
    public Vector3 RotationVector;

    // Update is called once per frame
    void Update()
    {
        planetobject.transform.Rotate(RotationVector * Time.deltaTime);
    }
}
