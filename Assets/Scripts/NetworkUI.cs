using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkUI : MonoBehaviour
{
    private string ipAddress = "127.0.0.1";

    private GUIStyle panelStyle;
    private GUIStyle labelStyle;
    private GUIStyle fieldStyle;
    private GUIStyle hostButtonStyle;
    private GUIStyle clientButtonStyle;
    private bool stylesReady = false;

    void BuildStyles()
    {
        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.normal.background = MakeTexture(new Color(0.08f, 0.08f, 0.1f, 0.85f));

        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.normal.textColor = Color.white;
        labelStyle.fontSize = 14;

        fieldStyle = new GUIStyle(GUI.skin.textField);
        fieldStyle.fontSize = 14;

        hostButtonStyle = new GUIStyle(GUI.skin.button);
        hostButtonStyle.fontSize = 16;
        hostButtonStyle.fontStyle = FontStyle.Bold;
        hostButtonStyle.normal.textColor = Color.white;
        hostButtonStyle.normal.background = MakeTexture(new Color(0.16f, 0.55f, 0.28f));
        hostButtonStyle.hover.background = MakeTexture(new Color(0.20f, 0.68f, 0.34f));
        hostButtonStyle.hover.textColor = Color.white;

        clientButtonStyle = new GUIStyle(GUI.skin.button);
        clientButtonStyle.fontSize = 16;
        clientButtonStyle.fontStyle = FontStyle.Bold;
        clientButtonStyle.normal.textColor = Color.white;
        clientButtonStyle.normal.background = MakeTexture(new Color(0.16f, 0.38f, 0.70f));
        clientButtonStyle.hover.background = MakeTexture(new Color(0.22f, 0.48f, 0.85f));
        clientButtonStyle.hover.textColor = Color.white;

        stylesReady = true;
    }

    Texture2D MakeTexture(Color color)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return tex;
    }

    void OnGUI()
    {
        if (NetworkManager.Singleton == null) return;
        if (!stylesReady) BuildStyles();

        if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
        {
            float panelWidth = 260;
            float panelHeight = 190;
            float panelX = (Screen.width - panelWidth) / 2f;
            float panelY = Screen.height - panelHeight - 40;

            GUI.Box(new Rect(panelX, panelY, panelWidth, panelHeight), "", panelStyle);

            GUI.Label(new Rect(panelX + 20, panelY + 15, 100, 20), "IP Address:", labelStyle);
            ipAddress = GUI.TextField(new Rect(panelX + 110, panelY + 13, 130, 24), ipAddress, fieldStyle);

            if (GUI.Button(new Rect(panelX + 20, panelY + 55, 220, 45), "Start Host", hostButtonStyle))
                NetworkManager.Singleton.StartHost();

            if (GUI.Button(new Rect(panelX + 20, panelY + 110, 220, 45), "Start Client", clientButtonStyle))
            {
                var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
                if (transport != null)
                {
                    transport.ConnectionData.Address = ipAddress;
                }
                NetworkManager.Singleton.StartClient();
            }
        }
        else
        {
            GUI.Label(new Rect(20, 20, 300, 30),
                $"Mode: {(NetworkManager.Singleton.IsHost ? "Host" : "Client")}", labelStyle);
        }
    }
}