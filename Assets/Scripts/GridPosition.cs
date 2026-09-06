using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class GridPosition : MonoBehaviour
{
    [SerializeField] private int x;
    [SerializeField] private int y;

    void OnMouseDown()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsConnectedClient)
        {
            Debug.Log("Start or join a network game before clicking the board.");
            return;
        }

        Debug.Log("Clicked " + x + " " + y);
        GameManager.Instance.ClickedOnGridPositionRpc(x, y, GameManager.Instance.GetPlayerType());
    }
}