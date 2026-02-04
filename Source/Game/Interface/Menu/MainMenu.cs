using FlaxEditor.Content.Settings;
using FlaxEngine;
using FlaxEngine.GUI;
using FlaxEngine.Networking;

namespace Interface;

public class MainMenu : Script
{

    [Serialize, ShowInEditor] private SceneReference _gameScene;
    [Serialize, ShowInEditor] private UIControl _playButton;
    [Serialize, ShowInEditor] private UIControl _settingsButton;
    [Serialize, ShowInEditor] private UIControl _quitButton;
    [Serialize, ShowInEditor] private UIControl _addressLine;

    private TextBox _addressTextBox;

    public override void OnEnable()
    {
        _playButton.Get<Button>().ButtonClicked += OnButtonClicked;
        _settingsButton.Get<Button>().ButtonClicked += OnButtonClicked;
        _quitButton.Get<Button>().ButtonClicked += OnButtonClicked;


        NetworkManager.StateChanged += OnNetworkStateChanged;
    }

    public override void OnDisable()
    {
        _playButton.Get<Button>().ButtonClicked -= OnButtonClicked;
        _settingsButton.Get<Button>().ButtonClicked -= OnButtonClicked;
        _quitButton.Get<Button>().ButtonClicked -= OnButtonClicked;


        NetworkManager.StateChanged -= OnNetworkStateChanged;
    }

    public override void OnStart()
    {
        _addressTextBox = _addressLine.Get<TextBox>();
    }
    
    private void OnNetworkStateChanged()
    {
        switch (NetworkManager.State)
        {
            case NetworkConnectionState.Connected:
                Level.ChangeSceneAsync(_gameScene);
                Debug.Log("Connected to the server!");
                break;
        }
    }

    private void OnButtonClicked(Button button)
    {
        switch(button.Text)
        {
            case "Host":
                NetworkManager.StartHost();
                break;
            
            case "Connect":
                var networkSettings = GameSettings.Load<NetworkSettings>();
                networkSettings.Address = _addressTextBox.Text;
                GameSettings.LoadAsset<NetworkSettings>().SetInstance(networkSettings);

                NetworkManager.StartClient();
                break;

            case "Settings":

                break;
            case "Quit":

                break;
        }
    }



}
