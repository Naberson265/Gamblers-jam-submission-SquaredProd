using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AbilityManagement : MonoBehaviour
{
    public static AbilityManagement abilityMan { get; private set; }
    public List<AbilityData> allAbilities;
    public List<bool> abilitiesUnlocked;
    void Awake()
    {
        abilityMan = this;
    }
    void Start()
    {
        // If an ability was unlocked and saved as a pref, re-unlock it now
        abilitiesUnlocked = new List<bool>(new bool[allAbilities.Count]);
        for (int i = 0; i < allAbilities.Count; i++)
        {
            abilitiesUnlocked[i] = PlayerPrefs.GetInt($"MoveUnlocked{i}", 0) == 1;
        }
        print($"all moves loaded");
    }
    void Update()
    {
        
    }
    public bool UnlockCheck(int abilityID)
    {
        // return abilitiesUnlocked[abilityID];
        return true;
        // test
    }
    public void UnlockAbility(int abilityID)
    {
        abilitiesUnlocked[abilityID] = true;
        PlayerPrefs.SetInt($"MoveUnlocked{abilityID}", 1);
        print($"move {abilityID}unlocked");
    }
}
