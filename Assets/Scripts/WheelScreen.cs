using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class WheelScreen : MonoBehaviour
{
    public Animator screenAnimations;
    public GameObject coreSpinner;
    public float spinStartVelocity;
    public TMP_Text rolledAbilityText;
    public Image rolledAbilityIcon;
    public TMP_Text rolledAbilityTextDesc;
    public List<AbilityData> abilityList;
    void OnEnable()
    {
        coreSpinner.transform.rotation = Quaternion.identity;
        StartCoroutine(WheelSpin());
    }
    IEnumerator WheelSpin()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        spinStartVelocity = Random.Range(720f, 1080f);
        float currentVelocity = 0f;
        while (currentVelocity < spinStartVelocity)
        {
            currentVelocity += 600f * Time.unscaledDeltaTime;
            coreSpinner.transform.Rotate(0f, 0f, currentVelocity * Time.unscaledDeltaTime);
            yield return null;
        }
        currentVelocity = spinStartVelocity;
        while (currentVelocity > 0f)
        {
            currentVelocity -= 130f * Time.unscaledDeltaTime;
            coreSpinner.transform.Rotate(0f, 0f, currentVelocity * Time.unscaledDeltaTime);
            yield return null;
        }
        currentVelocity = 0;
        float finalAngle = Mathf.DeltaAngle(0f, coreSpinner.transform.localEulerAngles.z);
        finalAngle = Mathf.Repeat(finalAngle + 180f, 360f);
        int sectionIndex = Mathf.FloorToInt(finalAngle / 18f);
        yield return new WaitForSecondsRealtime(0.5f);
        AbilityManagement.abilityMan.UnlockAbility(sectionIndex);
        rolledAbilityText.text = AbilityManagement.abilityMan.allAbilities[sectionIndex].abilityName;
        rolledAbilityTextDesc.text = AbilityManagement.abilityMan.allAbilities[sectionIndex].abilityDesc;
        rolledAbilityIcon.sprite = AbilityManagement.abilityMan.allAbilities[sectionIndex].icon;
        yield break;
    }
    void Update()
    {
        
    }
}
