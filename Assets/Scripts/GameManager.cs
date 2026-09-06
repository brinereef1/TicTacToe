using System;
using UnityEngine;
using Unity.Netcode;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    // Notifies other scripts when a board position is clicked.
    public event EventHandler<OnClickedOnPositionEventArgs> onClickedOnGridPosition;
    public event EventHandler OnGameStarted;
    public event EventHandler OnTurnChange;

    // Stores the coordinates and player symbol for the clicked board position.
    public class OnClickedOnPositionEventArgs : EventArgs
    {
        public int x;
        public int y;
        public PlayerType playerType;
    }

    public enum PlayerType
    {
        None,
        Circle,
        Cross,
    }

    private PlayerType localPlayerType;
    private NetworkVariable<PlayerType> currentPlayablePlayerType = new NetworkVariable<PlayerType>(PlayerType.None);
    private NetworkVariable<bool> gameStarted = new NetworkVariable<bool>(false);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("More than one GameManager instance detected. Destroying duplicate.");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        Debug.Log("Network id : " + NetworkManager.Singleton.LocalClientId);
        currentPlayablePlayerType.OnValueChanged += CurrentPlayablePlayerType_OnValueChanged;
        gameStarted.OnValueChanged += GameStarted_OnValueChanged;
        if (NetworkManager.Singleton.LocalClientId == 0)
        {
            localPlayerType = PlayerType.Cross;
        } else
        {
            localPlayerType = PlayerType.Circle;
        }

        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += NetworkManager_OnClientConnectedCallBack;
            
        }
    }

    private void CurrentPlayablePlayerType_OnValueChanged(PlayerType previousValue, PlayerType newValue)
    {
        OnTurnChange?.Invoke(this, EventArgs.Empty);
    }

    private void GameStarted_OnValueChanged(bool previousValue, bool newValue)
    {
        if (newValue)
        {
            OnGameStarted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void NetworkManager_OnClientConnectedCallBack(ulong obj)
    {
        if (NetworkManager.Singleton.ConnectedClientsList.Count == 2)
        {
            currentPlayablePlayerType.Value = PlayerType.Cross;
            gameStarted.Value = true;
        }
    }
    // Sends the clicked coordinates and local player's symbol to every listener.
    [Rpc(SendTo.Server)]
    public void ClickedOnGridPositionRpc(int x, int y, PlayerType playerType)
    {
        Debug.Log("ClickedOnGridPosition: " + x + " " + y);

        if (playerType != currentPlayablePlayerType.Value)
        {
            return;
        }
        
        onClickedOnGridPosition?.Invoke(this, new OnClickedOnPositionEventArgs
        {
            x = x,
            y = y,
            playerType = playerType,
        });

        switch(currentPlayablePlayerType.Value)
        {
            default:
            case PlayerType.Cross:
                currentPlayablePlayerType.Value = PlayerType.Circle;
                break;
            case PlayerType.Circle:
                currentPlayablePlayerType.Value = PlayerType.Cross;
                break;
        }
    }

    // Returns the symbol assigned to the local network player.
    public PlayerType GetPlayerType()
    {
        return localPlayerType;
    }

    public PlayerType GetCurrentPlayablePlayerType()
    {
        return currentPlayablePlayerType.Value;
    }

    public bool IsGameStarted()
    {
        return gameStarted.Value;
    }
}
