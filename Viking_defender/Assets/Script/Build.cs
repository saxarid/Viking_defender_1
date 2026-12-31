using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class Build : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private Tilemap targetTilemap; // Сюда перетащить Tilemap со сцены
    [SerializeField] private TileBase tileToPlace;  // Сюда перетащить ассет тайла из проекта

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        // Проверяем, подключена ли мышь
        if (Mouse.current == null) return;

        // Левая кнопка мыши (удерживание или нажатие) — ставим тайл
        if (Mouse.current.leftButton.isPressed)
        {
            ModifyTile(tileToPlace);
        }
        // Правая кнопка мыши — удаляем тайл (передаем null)
        else if (Mouse.current.rightButton.isPressed)
        {
            ModifyTile(null);
        }
    }

    private void ModifyTile(TileBase tile)
    {
        // 1. Получаем координаты курсора на экране через новый Input System
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        // 2. Переводим экранные координаты в мировые
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f; // Обнуляем Z, так как у нас 2D

        // 3. Переводим мировые координаты в координаты сетки (ячейки Tilemap)
        Vector3Int cellPosition = targetTilemap.WorldToCell(mouseWorldPos);

        // 4. Устанавливаем или удаляем тайл, если ячейка еще не занята этим же тайлом
        if (targetTilemap.GetTile(cellPosition) != tile)
        {
            targetTilemap.SetTile(cellPosition, tile);
        }
    }
}