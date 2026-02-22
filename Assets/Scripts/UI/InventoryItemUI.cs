using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryItemUI : MonoBehaviour
{
    [Header("UI Components")]
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI quantityText;
    public TextMeshProUGUI rarityText;
    public Button removeButton;
    public Button detailsButton;
    public Image backgroundImage;

    private InventoryItem inventoryItem;
    private InventoryController controller;

    /// <summary>
    /// Configura el UI con la información del item
    /// </summary>
    public void Setup(InventoryItem invItem, InventoryController ctrl)
    {
        this.inventoryItem = invItem;
        this.controller = ctrl;

        // Configurar textos
        if (nameText != null)
            nameText.text = invItem.item.nombre;
        else
            Debug.LogWarning("nameText no está asignado en el prefab InventoryItemUI");

        if (quantityText != null)
            quantityText.text = invItem.item.es_acumulable ? $"x{invItem.cantidad}" : "";
        else
            Debug.LogWarning("quantityText no está asignado en el prefab InventoryItemUI");

        if (rarityText != null)
            rarityText.text = invItem.item.rareza;
        else
            Debug.LogWarning("rarityText no está asignado en el prefab InventoryItemUI");

        // Color según rareza
        Color rarityColor = GetRarityColor(invItem.item.rareza);
        if (backgroundImage != null)
            backgroundImage.color = rarityColor;
        else
            Debug.LogWarning("backgroundImage no está asignado en el prefab InventoryItemUI");

        if (rarityText != null)
            rarityText.color = rarityColor;

        // Cargar icono desde Resources si existe
        // if (iconImage != null)
        //     iconImage.sprite = Resources.Load<Sprite>("Icons/" + invItem.item.icono);

        // Configurar botones
        if (removeButton != null)
        {
            removeButton.onClick.RemoveAllListeners();
            removeButton.onClick.AddListener(OnRemoveClick);
        }
        else
            Debug.LogWarning("removeButton no está asignado en el prefab InventoryItemUI");

        if (detailsButton != null)
        {
            detailsButton.onClick.RemoveAllListeners();
            detailsButton.onClick.AddListener(OnDetailsClick);
        }
        else
            Debug.LogWarning("detailsButton no está asignado en el prefab InventoryItemUI");
    }

    /// <summary>
    /// Retorna el color según la rareza del item
    /// </summary>
    private Color GetRarityColor(string rareza)
    {
        switch (rareza.ToLower())
        {
            case "común":
                return new Color(0.8f, 0.8f, 0.8f, 0.3f); // Gris
            case "rara":
                return new Color(0.2f, 0.5f, 1f, 0.3f); // Azul
            case "épica":
                return new Color(0.6f, 0.2f, 1f, 0.3f); // Púrpura
            case "legendaria":
                return new Color(1f, 0.5f, 0f, 0.3f); // Naranja
            default:
                return Color.white;
        }
    }

    /// <summary>
    /// Maneja el click en el botón de eliminar
    /// </summary>
    private void OnRemoveClick()
    {
        controller.RemoveItem(inventoryItem);
    }

    /// <summary>
    /// Maneja el click en el botón de detalles
    /// </summary>
    private void OnDetailsClick()
    {
        controller.ShowItemDetails(inventoryItem);
    }
}
