using CMGTSA.Inventory;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private PlayerData playerData;
    [Header("PlayerEquipment")]
    [SerializeField]
    private SwordItemData initalSword;
    [SerializeField]
    private ArmorItemData initalArmor;
    [SerializeField]
    private SwordItem sword;
    [SerializeField]
    private ArmorItem armor;

    [Header("PlayerDamageStats")]
    [SerializeField]
    private DamageData initialDamageData;
    private DamageData damageData;

    public static event Action<PlayerData, Vector3, int> onPlayerHit;
    public static event Action<PlayerData> onLevelUp;
    public static event Action<PlayerData> onHeal;

    public static Action onInteract;
    public static Action onAttack;
    public static Action onGameOver;
    public static Action<SwordItem, ArmorItem> getEquipment;

    private void Start()
    {
        damageData = initialDamageData;
        if (initalSword != null) sword = new SwordItem(initalSword);
        else Debug.LogError("No inital sword set");
        if (initalArmor != null) armor = new ArmorItem(initalArmor);
        else Debug.LogError("No inital armor set");
        playerData.currentHp = playerData.maxHp;
    }

    private void GetHit(PlayerHitEvent playerHitEvent)
    {
        if (!playerData.invulnerable)
        {
            int damageTaken = (playerHitEvent.damage - armor.Defense);
            if (damageTaken < 0)
            {
                damageTaken = 0;
            }
            playerData.currentHp -= damageTaken;
            if (playerData.currentHp <= 0)
            {
                onGameOver?.Invoke();
            }
            Debug.Log("Damaged");
            playerData.invulnerable = true;
            Invoke(nameof(StopInvulnerability), playerData.invulnerabilityTime);
        }
        onPlayerHit?.Invoke(playerData, playerHitEvent.hitPos, playerHitEvent.damage);
    }

    private void UseConsumableItem(ConsumableItem item)
    {
        if (playerData.currentHp == playerData.maxHp) return;
        playerData.currentHp += item.Healing;
        if (playerData.currentHp > playerData.maxHp)
        {
            playerData.currentHp = playerData.maxHp;
        }
        SingletonPlayerInventoryController.Instance.RemoveConsumableItem(item);
        onHeal?.Invoke(playerData);
    }

    private void EquipItem(EquipmentItem item)
    {
        switch (item)
        {
            case SwordItem pSword:
                SingletonPlayerInventoryController.Instance.AddEquipmentItem(sword);
                sword = pSword;
                SingletonPlayerInventoryController.Instance.RemoveEquipmentItem(sword);
                break;
            case ArmorItem pArmor:
                SingletonPlayerInventoryController.Instance.AddEquipmentItem(armor);
                armor = pArmor;
                SingletonPlayerInventoryController.Instance.RemoveEquipmentItem(armor);
                break;
        }
    }

    private void OnLevelUp(int level)
    {
        playerData.maxHp += 1;
        playerData.currentHp += 1;
        onLevelUp?.Invoke(playerData);
    }

    public void Interact(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        onInteract?.Invoke();
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        onAttack?.Invoke();
    }

    public int GetDamage()
    {
        return damageData.damage + sword.Attack;
    }

    public void GetEquipment()
    {
        getEquipment?.Invoke(sword, armor);
    }

    private void StopInvulnerability()
    {
        playerData.invulnerable = false;
    }

    private void OnEnable()
    {
        EventBus<PlayerHitEvent>.OnEventPublished += GetHit;
        PlayerLevelController.onLevelUp += OnLevelUp;
        PlayerEquipmentPresenter.getEquipment += GetEquipment;
        ItemInfoDisplayer.consumeItem += UseConsumableItem;
        ItemInfoDisplayer.equipItem += EquipItem;
    }

    private void OnDisable()
    {
        EventBus<PlayerHitEvent>.OnEventPublished -= GetHit;
        PlayerLevelController.onLevelUp -= OnLevelUp;
        PlayerEquipmentPresenter.getEquipment -= GetEquipment;
        ItemInfoDisplayer.consumeItem -= UseConsumableItem;
        ItemInfoDisplayer.equipItem -= EquipItem;
    }
}
