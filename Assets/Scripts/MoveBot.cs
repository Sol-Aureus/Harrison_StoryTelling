using UnityEngine;

public class MoveBot : MonoBehaviour
{
    private Vector3 botPosition = new Vector3(0, -3, 30);

    private void Update()
    {
        transform.position = Vector3.Lerp(transform.position, botPosition, Time.deltaTime);
    }

    public void ReadyBot()
    {
        Debug.Log("Bot is ready");
        botPosition = new Vector3(0, 0, 30);
    }

    public void HideBot()
    {
        botPosition = new Vector3(0, -3, 30);
    }
}
