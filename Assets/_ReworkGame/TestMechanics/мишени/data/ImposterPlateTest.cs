using TMPro;
using UnityEngine;

public class ImposterPlateTest : MonoBehaviour, IDamagable
{
    public TextMeshPro text;

    public void TakeDamage(DamageInfo value)
    {
        text.text = value.RawAmount.ToString();
    }
}
