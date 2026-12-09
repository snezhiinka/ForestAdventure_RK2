using UnityEngine;
using TMPro;

public class PlayerProfile : MonoBehaviour
{
    public TextMeshProUGUI nameText;

    public Color[] colors = { Color.red, Color.blue, Color.green };

    void Start()
    {
        // Показываем имя игрока
        string playerName = SaveManager.Instance.data.playerName;
        nameText.text = playerName;

        // Получаем сохранённый цвет
        int colorIndex = SaveManager.Instance.data.playerColor;

        // Красим шар
        GetComponent<Renderer>().material.color = colors[colorIndex];
    }
}