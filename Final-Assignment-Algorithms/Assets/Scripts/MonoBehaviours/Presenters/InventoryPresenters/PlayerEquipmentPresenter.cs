using UnityEngine;
using UnityEngine.UI;
using CMGTSA.Inventory;
using System;
using TMPro;

public class PlayerEquipmentPresenter : MonoBehaviour
{
    [SerializeField]
    private Image swordIcon;
    [SerializeField]
    private Image armorIcon;
    [SerializeField]
    private TextMeshProUGUI swordText;
    [SerializeField]
    private TextMeshProUGUI armorText;
    private SwordItem currentSword;
    private ArmorItem currentArmor;

    public static Action getEquipment;

    private void OnEnable()
    {
        PlayerController.sendEquipment += PresentEquipment;
        getEquipment?.Invoke();
    }

    private void OnDisable()
    {
        PlayerController.sendEquipment -= PresentEquipment;
    }

    private void PresentEquipment(SwordItem currentSword, ArmorItem currentArmor)
    {
        swordIcon.sprite = currentSword.itemIcon;
        armorIcon.sprite = currentArmor.itemIcon;

        swordText.text = "Name: " + currentSword.ItemName;
        if (currentSword.Attack > 0) swordText.text += "\nAttack: " + currentSword.Attack;

        armorText.text = "Name: " + currentArmor.ItemName;
        if (currentArmor.Defense > 0) armorText.text += "\nDefense: " + currentArmor.Defense;
    }
}
