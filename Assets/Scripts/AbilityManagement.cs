using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AbilityManagement : MonoBehaviour
{
    public static AbilityManagement abilityMan { get; private set; }
    public List<AbilityData> allAbilities;
    public List<bool> abilitiesUnlocked;
    public bool superMode;
    void Awake()
    {
        abilityMan = this;
    }
    void Start()
    {
        abilitiesUnlocked = new List<bool>(new bool[allAbilities.Count]);
        // If game was beaten, the extra mode is unlocked which allows all moves at once right
        // from the start
        if (PlayerPrefs.GetInt("GameCompleted") >= 1 && PlayerPrefs.GetInt("SuperMode") == 1)
        {
            for (int i = 0; i < allAbilities.Count; i++)
            {
                abilitiesUnlocked[i] = true;
            }
            superMode = true;
        }
        // Makes sure next time if you dont click the super mode it plays normally
        PlayerPrefs.SetInt("SuperMode", 0);
        // defaults
        abilitiesUnlocked[0] = true;
        abilitiesUnlocked[1] = true;
        print($"all moves loaded");
    }
    void Update()
    {
    }
    public int TotalAbilitiesUnlocked()
    {
        int unlockedChecked = 0;
        for (int i = 0; i < allAbilities.Count; i++)
        {
            if (abilitiesUnlocked[i])
            {
                unlockedChecked++;
            }
        }
        return unlockedChecked;
    }
    public bool UnlockCheck(int abilityID)
    {
        return abilitiesUnlocked[abilityID];
    }
    public void UnlockAbility(int abilityID)
    {
        abilitiesUnlocked[abilityID] = true;
        print($"move {abilityID}unlocked");
    }
}
