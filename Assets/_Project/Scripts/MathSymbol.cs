using System.Collections.Generic;
using UnityEngine;

public class MathSymbol : MonoBehaviour
{

    [Header("Настройки префаба математического символа")]
    [Tooltip("Список спрайтов мат.символов")]
    public List<Sprite> symbolsSpriteList;

    [Tooltip("Рендерер спрайта")]
    [SerializeField] private SpriteRenderer rend;

    private void OnEnable()
    {
        // Защита от пустого списка, чтобы игра не упала
        if (symbolsSpriteList == null || symbolsSpriteList.Count == 0)
        {
            Debug.LogWarning($"MathSymbol: Список спрайтов пуст на объекте {gameObject.name}!");
            return;
        }

        // Рандомизация выводимого спрайта
        int randomSpriteIndex = Random.Range(0, symbolsSpriteList.Count);
        Sprite randomSprite = symbolsSpriteList[randomSpriteIndex];

        if (rend != null)
        {
            rend.sprite = randomSprite;
            Debug.Log("Спрайт символа задан!");
        }
    }

}
