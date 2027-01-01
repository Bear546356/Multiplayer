using System;
using Steamworks;
using UnityEngine;
using Session = PurrNet.Cheetah.Session;

public class SteamLobby : MonoBehaviour
{
    private static SteamLobby instance;

    private string room;

    private Callback<LobbyCreated_t> lobbyCreated;
    private Callback<GameLobbyJoinRequested_t> joinRequested;
    private Callback<LobbyEnter_t> lobbyEntered;
    
    private void Awake()
    {

        if (instance)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);


        if(!SteamAPI.Init())
        {
            Debug.LogError($"Steam isn't running", this);
            enabled = false;
            return;
        }

        Debug.Log($"Successfully connected as: {SteamFriends.GetPersonaName()}");
        lobbyCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
        joinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnJoinRequested);
        lobbyEntered= Callback<LobbyEnter_t>.Create(OnLobbyEntered);
    }

    void Update()
    {
        SteamAPI.RunCallbacks();
    }

    private void OnDestroy()
    {
        if (instance == this)
            SteamAPI.Shutdown();
    }

    private void OnLobbyCreated(LobbyCreated_t created)
    {
        Debug.Log($"Lobby Created: {created.m_eResult}");

        if (created.m_eResult != EResult.k_EResultOK)
            return;

        var lobby = new CSteamID(created.m_ulSteamIDLobby);
        SteamMatchmaking.SetLobbyData(lobby, "room", room);
    }

    private void OnJoinRequested(GameLobbyJoinRequested_t param)
    {
        SteamMatchmaking.JoinLobby(param.m_steamIDLobby);
    }

    private async void OnLobbyEntered(LobbyEnter_t param)
    {
        var lobby = new CSteamID(param.m_ulSteamIDLobby);
        Debug.Log($"Players in lobby: {SteamMatchmaking.GetNumLobbyMembers(lobby)}");

        if (SteamMatchmaking.GetLobbyOwner(lobby) == SteamUser.GetSteamID())
            return;

        room = SteamMatchmaking.GetLobbyData(lobby, "room");
        var result = await Session.JoinAsync(room);
        if (!result.ok)
            Debug.LogError(result.message);
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Host"))
        {
            Host();
        }
    }

    private async void Host()
    {
        var result = await Session.OpenAsync();
        if (!result.ok)
        {
            Debug.LogError(result.message);
            return;
        }

        room = result.room;
        SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, 4);
    }
}

