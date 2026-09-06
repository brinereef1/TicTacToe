using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class HostClientUI : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject linesParent;
    [SerializeField] private NetworkManager networkManager;

    private bool isInitialized;

    private void Awake()
    {
        if (networkManager == null)
        {
            networkManager = GetComponent<NetworkManager>();
        }

        if (networkManager == null)
        {
            networkManager = NetworkManager.Singleton;
        }

        if (linesParent != null)
        {
            linesParent.SetActive(false);
        }

        SetMenuPanelVisible(true);
    }

    private void OnEnable()
    {
        TryInitialize();
    }

    private void Start()
    {
        TryInitialize();
    }

    private void TryInitialize()
    {
        if (isInitialized)
        {
            return;
        }

        if (networkManager == null)
        {
            networkManager = GetComponent<NetworkManager>();
        }

        if (networkManager == null)
        {
            networkManager = NetworkManager.Singleton;
        }

        if (networkManager == null)
        {
            Debug.LogError("HostClientUI requires a NetworkManager in the scene.");
            return;
        }

        if (hostButton == null || clientButton == null)
        {
            Debug.LogError("Assign both Host Button and Client Button on HostClientUI.");
            return;
        }

        Debug.Log("HostClientUI listening to Host='" + hostButton.name + "', Client='" + clientButton.name + "'.");
        hostButton.onClick.AddListener(StartHostFromButton);
        clientButton.onClick.AddListener(StartClientFromButton);
        networkManager.OnClientConnectedCallback += NetworkManager_OnClientConnected;
        networkManager.OnClientDisconnectCallback += NetworkManager_OnClientDisconnected;
        isInitialized = true;
        RefreshButtons();
    }

    private void OnDisable()
    {
        if (hostButton != null && isInitialized)
        {
            hostButton.onClick.RemoveListener(StartHostFromButton);
        }

        if (clientButton != null && isInitialized)
        {
            clientButton.onClick.RemoveListener(StartClientFromButton);
        }

        if (networkManager != null && isInitialized)
        {
            networkManager.OnClientConnectedCallback -= NetworkManager_OnClientConnected;
            networkManager.OnClientDisconnectCallback -= NetworkManager_OnClientDisconnected;
        }

        isInitialized = false;
    }

    public void StartHostFromButton()
    {
        if (networkManager == null || networkManager.NetworkConfig.NetworkTransport == null)
        {
            Debug.LogError("Cannot start host: assign a transport to NetworkManager.");
            return;
        }

        Debug.Log("Host button pressed on NetworkManager: " + networkManager.name);

        if (networkManager.IsListening)
        {
            return;
        }

        if (networkManager.StartHost())
        {
            RefreshButtons();
        }
        else
        {
            Debug.LogError("Could not start the host.");
            RefreshButtons();
        }
    }

    public void StartClientFromButton()
    {
        if (networkManager == null || networkManager.NetworkConfig.NetworkTransport == null)
        {
            Debug.LogError("Cannot start client: assign the same transport to NetworkManager on host and client.");
            return;
        }

        Debug.Log("Client button pressed on NetworkManager: " + networkManager.name);

        if (networkManager.IsListening)
        {
            return;
        }

        if (networkManager.StartClient())
        {
            RefreshButtons();
        }
        else
        {
            Debug.LogError("Could not start the client.");
            RefreshButtons();
        }
    }

    public void StartClient()
    {
        StartClientFromButton();
    }

    public void StartHost()
    {
        StartHostFromButton();
    }

    private void NetworkManager_OnClientConnected(ulong clientId)
    {
        Debug.Log("Network client connected: " + clientId);
        RefreshButtons();
    }

    private void NetworkManager_OnClientDisconnected(ulong clientId)
    {
        Debug.LogWarning("Network client disconnected: " + clientId + ". Check the host address and transport settings.");
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        if (networkManager == null)
        {
            return;
        }

        bool isHost = networkManager.IsHost;
        bool isClientOnly = networkManager.IsClient && !isHost;
        bool canStart = !networkManager.IsListening;
        bool bothPlayersConnected = isHost
            ? networkManager.ConnectedClientsList.Count >= 2
            : isClientOnly && networkManager.IsConnectedClient;

        hostButton.gameObject.SetActive(!isClientOnly && canStart);
        clientButton.gameObject.SetActive(!isHost && canStart);

        if (linesParent != null)
        {
            linesParent.SetActive(bothPlayersConnected);
        }

        SetMenuPanelVisible(true);
    }

    private void SetMenuPanelVisible(bool isVisible)
    {
        if (menuPanel != null && menuPanel != gameObject)
        {
            menuPanel.SetActive(isVisible);
        }
    }
}
