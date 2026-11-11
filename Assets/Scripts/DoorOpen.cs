using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    private Vector3 doorPosition;

    private void Start()
    {
        doorPosition = transform.position;
    }

    private void Update()
    {
        transform.position = Vector3.Lerp(transform.position, doorPosition, Time.deltaTime / 2f);
    }

    public void OpenSeseme()
    {
        Debug.Log(doorPosition);
        doorPosition = doorPosition + new Vector3(0, -5, 0);

        Debug.Log(doorPosition);
    }
}
