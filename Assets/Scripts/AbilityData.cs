using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewMove", menuName = "Moveset Additions")]
public class AbilityData : ScriptableObject 
{
    public string abilityName;
    public Sprite icon;
    public string abilityDesc;
    public List<string> combinationButtons;
}