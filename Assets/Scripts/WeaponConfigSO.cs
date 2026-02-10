using UnityEngine;

[CreateAssetMenu(fileName = "WeaponConfig", menuName = "Demo/Weapon Config")]
public class WeaponConfigSO : ScriptableObject
{
    [Header("Identity")]
    public string weaponName = "Weapon";

    [Header("Combat")]
    public float baseDamage = 10f;
    public float fireRate = 2f;
    public int debuffPerHit = 0;
    public int stackCap = 10;
    public float stackDecayInterval = 1.5f;
    public float payoffBonusPerStack = 0f;
    public bool consumeStacksOnPayoff = false;

    [Header("Feedback")]
    public Color muzzleColor = Color.white;
    public Color hitMarkerColor = Color.white;
    public float recoilKick = 0.02f;
}
