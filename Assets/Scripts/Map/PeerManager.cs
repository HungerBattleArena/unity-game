using System.Runtime.InteropServices;
using UnityEngine;

[System.Serializable]
public class PeerMessage
{
    public string type;
    public string viewerId;
    public float? x;
    public float? y;
}

[System.Serializable]
public class PeerMessageWithRoomId
{
    public string message;
    public string roomId;
    public string viewerId;
}

public class PeerManager : MonoBehaviour
{
    private PlayerStats playerStats;
    private TrapSpawner trapSpawner;
    private BuffBag buffBag;
    private string currentRoomId = null;
    private string currentViewerId = null;

    private void Start()
    {
        trapSpawner = FindFirstObjectByType<TrapSpawner>();
        playerStats = FindFirstObjectByType<PlayerStats>();
        buffBag = FindFirstObjectByType<BuffBag>();
    }

    // --- JS → Unity entry point (called from JavaScript with SendMessage) ---
    public void OnPeerMessage(string json)
    {
        try
        {
            PeerMessage msg = JsonUtility.FromJson<PeerMessage>(json);
            if (playerStats == null) return;

            switch (msg.type)
            {
                case "boost-speed":
                    // float percent = msg.x.HasValue ? msg.x.Value : 0f;
                    playerStats.BoostSpeed(0.1f);
                    IncrementBuff("SpeedUp");
                    break;

                case "slow-speed":
                    // float percent = msg.x.HasValue ? msg.x.Value : 0f;
                    playerStats.BoostSpeed(-0.1f);
                    IncrementBuff("SpeedDown");
                    break;

                case "heal":
                    //Fixed 10% health
                    playerStats.Heal(0.1f);
                    break;

                case "add-shield":
                    playerStats.AddShield();
                    break;

                case "trap":
                    trapSpawner.SpawnAroundPlayer();
                    break;

                case "fog":
                    playerStats.ActivateFogForDuration();
                    break;

                case "increase-damage":
                    playerStats.BoostDamage(0.1f);
                    IncrementBuff("AtkUp");
                    break;

                case "decrease-damage":
                    playerStats.BoostDamage(-0.1f);
                    IncrementBuff("AtkDown");
                    break;
            }
        }

        catch (System.Exception e)
        {
            Debug.LogError($"[PeerManager] Failed to parse message: {e.Message}");
        }
    }

    private void IncrementBuff(string buffName)
    {
        if (buffBag == null) return;

        Buff targetBuff = buffBag.buffList.Find(buff => buff != null && buff.name == buffName);
        
        if (targetBuff != null)
        {
            targetBuff.buffAmount++;
            Debug.Log($"{buffName} buff increased to: {targetBuff.buffAmount}");
            UpdateBuffUI();
        }
        else
        {
            Debug.LogWarning($"Buff '{buffName}' not found in BuffBag");
        }
    }

    private void UpdateBuffUI()
    {
        BuffItemUI[] buffUIs = FindObjectsByType<BuffItemUI>(FindObjectsSortMode.None);
        for (int i = 0; i < buffUIs.Length && i < buffBag.buffList.Count; i++)
        {
            buffUIs[i].SetupBuffItem(buffBag.buffList[i]);
        }
    }

    public void OnPeerReady(string peerId)
    {
        Debug.Log($"[PeerJS] Ready with ID: {peerId}");
        currentViewerId = peerId;
        SendGameLoaded();
    }

    public void OnRoomReady(string roomId)
    {
        Debug.Log($"[Room] Room ready with ID: {roomId}");
        currentRoomId = roomId;
    }

    public string GetRoomId()
    {
        return currentRoomId ?? "unknown";
    }

    public void SendMessageWithRoomId(string message)
    {
        if (string.IsNullOrEmpty(currentRoomId))
        {
            Debug.LogWarning("[PeerManager] Cannot send message with room ID: room ID not set yet");
            return;
        }

        // Create a message object that includes the room ID and viewer ID
        PeerMessageWithRoomId msgWithRoom = new PeerMessageWithRoomId
        {
            message = message,
            roomId = currentRoomId,
        };

        string jsonMessage = JsonUtility.ToJson(msgWithRoom);
        SendToPeer(jsonMessage);
    }


    // --- Unity → JS bridge (we only wire the C# side here) ---

#if !UNITY_EDITOR && UNITY_WEBGL
    // This expects a JS function named SendToPeerFromUnity(string) to exist
    // in the WebGL page or a .jslib plugin.
    [DllImport("__Internal")]
    private static extern void SendToPeerFromUnity(string message);
#else
    // In editor and non-WebGL builds, provide a safe stub so calls don't break.
    private static void SendToPeerFromUnity(string message)
    {
        Debug.Log($"[PeerManager] (Editor/Non-WebGL) Would send to peer: {message}");
    }
#endif

    public void SendToPeer(string message)
    {
        SendToPeerFromUnity(message);
    }

    private void SendGameLoaded()
    {
        Debug.Log("[PeerManager] Sending game-loaded message to JS: " + json);
        SendToPeer("game-loaded");
    }

    public void SendEvent(string msg)
{
    Debug.Log("🚀 Unity sending message: " + msg);

    #if UNITY_WEBGL && !UNITY_EDITOR
        SendToPeerFromUnity(msg);
    #endif
}
}


