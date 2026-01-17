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

public class PeerManager : MonoBehaviour
{
    private PlayerStats playerStats;
    private TrapSpawner trapSpawner;

    private void Start()
    {
        trapSpawner = FindObjectOfType<TrapSpawner>();
        playerStats = FindObjectOfType<PlayerStats>();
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
                    break;

                case "slow-speed":
                    // float percent = msg.x.HasValue ? msg.x.Value : 0f;
                    playerStats.BoostSpeed(-0.1f);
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
                    break;

                case "decrease-damage":
                    playerStats.BoostDamage(-0.1f);
                    break;
            }
        }

        catch (System.Exception e)
        {
            Debug.LogError($"[PeerManager] Failed to parse message: {e.Message}");
        }
    }

    public void OnPeerReady(string peerId)
    {
        Debug.Log($"[PeerJS] Ready with ID: {peerId}");
    }

    public void OnRoomReady(string roomId)
    {
        Debug.Log($"[Room] Room ready with ID: {roomId}");
        // You can store room ID here if needed for game logic
    }

    public string GetRoomId()
    {
        // This would return the room ID if stored
        // For now, this is just a placeholder
        return "unknown";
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
}


