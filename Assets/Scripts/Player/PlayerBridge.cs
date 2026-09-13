using UnityEngine;
using FantasyMerchant.Player;

public static class PlayerBridge
{
    private static PlayerStats _cached;

    public static PlayerStats Get()
    {
        if (_cached != null) return _cached;

        // Try by type first
        _cached = UnityEngine.Object.FindFirstObjectByType<PlayerStats>();
        if (_cached != null)
        {
            return _cached;
        }

        // Try by tag
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            _cached = p.GetComponent<PlayerStats>();
            if (_cached != null)
            {
                return _cached;
            }
        }

        Debug.LogError("PlayerBridge: PlayerStats NOT FOUND!");
        return null;
    }

    public static void DamagePlayer(int amount)
    {
        var ps = Get();
        if (ps != null)
        {
            ps.TakeDamage(amount);
        }
    }
}
