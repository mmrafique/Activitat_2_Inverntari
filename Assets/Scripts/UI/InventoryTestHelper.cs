using UnityEngine;

/// <summary>
/// Script de ayuda para testing del sistema de inventario
/// Añade este componente a cualquier GameObject en la escena de inventario
/// </summary>
public class InventoryTestHelper : MonoBehaviour
{
    [Header("Testing Options")]
    [Tooltip("Auto-añadir items de prueba al iniciar")]
    public bool addTestItemsOnStart = false;

    [Tooltip("ID del usuario para testing (1 por defecto)")]
    public int testUserId = 1;

    private InventoryDAO inventoryDAO;
    private ItemDAO itemDAO;

    void Start()
    {
        inventoryDAO = new InventoryDAO();
        itemDAO = new ItemDAO();

        if (addTestItemsOnStart)
        {
            AddTestItems();
        }
    }

    /// <summary>
    /// Añade items de prueba al inventario del usuario
    /// </summary>
    public void AddTestItems()
    {
        Debug.Log("=== Añadiendo items de prueba ===");

        // Obtener algunos items del catálogo
        Item healthPotion = itemDAO.GetItemByName("Poción de Salud");
        Item manaPotion = itemDAO.GetItemByName("Poción de Maná");
        Item ironSword = itemDAO.GetItemByName("Espada de Hierro");
        Item woodShield = itemDAO.GetItemByName("Escudo de Madera");

        if (healthPotion != null)
        {
            inventoryDAO.AddItemToInventory(testUserId, healthPotion.id_item, 5);
            Debug.Log("✓ Añadidas 5 Pociones de Salud");
        }

        if (manaPotion != null)
        {
            inventoryDAO.AddItemToInventory(testUserId, manaPotion.id_item, 3);
            Debug.Log("✓ Añadidas 3 Pociones de Maná");
        }

        if (ironSword != null)
        {
            inventoryDAO.AddItemToInventory(testUserId, ironSword.id_item, 1);
            Debug.Log("✓ Añadida Espada de Hierro");
        }

        if (woodShield != null)
        {
            inventoryDAO.AddItemToInventory(testUserId, woodShield.id_item, 1);
            Debug.Log("✓ Añadido Escudo de Madera");
        }

        Debug.Log("=== Items de prueba añadidos ===");
    }

    /// <summary>
    /// Limpia todo el inventario del usuario
    /// </summary>
    public void ClearInventory()
    {
        DatabaseManager.Instance.ExecuteNonQuery(
            "DELETE FROM inventarios WHERE id_usuario = @userId",
            new Mono.Data.Sqlite.SqliteParameter("@userId", testUserId)
        );

        Debug.Log("Inventario limpiado");
    }

    /// <summary>
    /// Muestra información de todos los items en consola
    /// </summary>
    public void ListAllItems()
    {
        Debug.Log("=== CATÁLOGO DE ITEMS ===");

        var allItems = itemDAO.GetAllItems();

        foreach (Item item in allItems)
        {
            Debug.Log($"[{item.id_item}] {item.nombre} - {item.tipo} ({item.rareza}) - {item.precio_base} oro - {item.peso} kg");
        }

        Debug.Log($"Total items: {allItems.Count}");
    }

    /// <summary>
    /// Muestra el inventario actual en consola
    /// </summary>
    public void ShowCurrentInventory()
    {
        Debug.Log("=== INVENTARIO ACTUAL ===");

        var inventory = inventoryDAO.GetUserInventory(testUserId);

        if (inventory.Count == 0)
        {
            Debug.Log("Inventario vacío");
            return;
        }

        foreach (InventoryItem invItem in inventory)
        {
            string equipped = invItem.equipado ? "[EQUIPADO]" : "";
            Debug.Log($"{invItem.item.nombre} x{invItem.cantidad} {equipped}");
        }

        float weight = inventoryDAO.GetTotalWeight(testUserId);
        int value = inventoryDAO.GetTotalValue(testUserId);

        Debug.Log($"Peso total: {weight:F1} kg");
        Debug.Log($"Valor total: {value} oro");
        Debug.Log($"Items únicos: {inventory.Count}");
    }
}
