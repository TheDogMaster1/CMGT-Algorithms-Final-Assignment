using UnityEngine;

/// <summary>
/// Changes the color for the circle around a dog.
/// </summary>
public class DogVFXController : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer vfxSprite;
    [SerializeField]
    private Color normalColor = Color.green;
    [SerializeField]
    private Color alertColor = Color.yellow;
    [SerializeField]
    private Color redColor = Color.red;

    public void SetNormalColor()
    {
        vfxSprite.color = normalColor;
    }

    public void SetAlertColor()
    {
        vfxSprite.color = alertColor;
    }

    public void SetAttackColor()
    {
        vfxSprite.color = redColor;
    }
}
