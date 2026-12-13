using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class WheelScreen : MonoBehaviour
{
    public Animator screenAnimations;
    public GameObject coreSpinner;
    public TMP_Text rolledAbilityText;
    public Image rolledAbilityIcon;
    public TMP_Text rolledAbilityTextDesc;
    public List<Image> abilityCrossIconList;
    public bool canLeave;
    public AudioSource aud;
    public AudioClip tickSFX, resultSFX;

    void OnEnable()
    {
        canLeave = false;
        coreSpinner.transform.rotation = Quaternion.identity;
        StartCoroutine(WheelSpin());
        if (screenAnimations != null)
        {
            screenAnimations.updateMode = AnimatorUpdateMode.UnscaledTime;
            screenAnimations.ResetTrigger("ShowSpinResult");
            screenAnimations.ResetTrigger("Close");
        }
    }
    IEnumerator WheelSpin()
    {
        // Animation
        List<int> possibleResults = new List<int>();
        for (int i = 0; i < AbilityManagement.abilityMan.allAbilities.Count; i++)
        {
            if (!AbilityManagement.abilityMan.UnlockCheck(i))
            {
                possibleResults.Add(i);
            }
        }
        float startZ = coreSpinner.transform.localEulerAngles.z;
        int sectionIndex = possibleResults[Random.Range(0, possibleResults.Count)];
        if (AbilityManagement.abilityMan.TotalAbilitiesUnlocked() == 10 && !AbilityManagement.abilityMan.UnlockCheck(11))
        {
            // Guarantees that by the final boss you have regen unlocked
            sectionIndex = 11;
        }
        float targetNormalizedZ = Mathf.Repeat(((sectionIndex * 18f) + 9f + Random.Range(-6f, 6f)), 360f);
        int extraSpins = Random.Range(5, 8);
        float totalRotation = (360f * extraSpins) + Mathf.Repeat(targetNormalizedZ - startZ, 360f);
        yield return new WaitForSecondsRealtime(1.5f);
        float spinDuration = 3.5f;
        float elapsed = 0f;
        while (elapsed < spinDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / spinDuration);
            float currentZ = startZ + (totalRotation * (1f - Mathf.Pow(1f - t, 3f)));
            coreSpinner.transform.localEulerAngles = new Vector3(0f, 0f, currentZ);
            yield return null;
        }
        coreSpinner.transform.localEulerAngles = new Vector3(0f, 0f, startZ + totalRotation);   
        // Set up text and display stuff
        AbilityManagement.abilityMan.UnlockAbility(sectionIndex);
        rolledAbilityText.text = AbilityManagement.abilityMan.allAbilities[sectionIndex].abilityName;
        rolledAbilityTextDesc.text = AbilityManagement.abilityMan.allAbilities[sectionIndex].abilityDesc;
        rolledAbilityIcon.sprite = AbilityManagement.abilityMan.allAbilities[sectionIndex].icon;
        yield return new WaitForSecondsRealtime(0.5f);
        screenAnimations.SetTrigger("ShowSpinResult");
        yield return new WaitForSecondsRealtime(0.5f);
        aud.PlayOneShot(resultSFX);
        yield return new WaitForSecondsRealtime(0.5f);
        canLeave = true;
        yield break;
    }
    void Update()
    {
        if (canLeave && Input.GetButtonDown("Pause"))
        {
            StartCoroutine(WheelClose());
        }
    }
    IEnumerator WheelClose()
    {
        screenAnimations.SetTrigger("Close");
        canLeave = false;
        yield return new WaitForSecondsRealtime(0.5f);
        Time.timeScale = 1;
        GameController.gameController.inWheel = false;
        gameObject.SetActive(false);
        yield break;
    }
}
