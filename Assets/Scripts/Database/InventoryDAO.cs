using System.Collections.Generic;
using System.Data;
using Mono.Data.Sqlite;
using UnityEngine;

public class InventoryDAO
{
    private ItemDAO itemDAO = new ItemDAO();

    /// <summary>
    /// Carga el inventario completo de un usuario
    /// </summary>
    public List<InventoryItem> GetUserInventory(int userId)
    {
        List<InventoryItem> inventory = new List<InventoryItem>();

        string query = @"
            SELECT inv.id_inventario, inv.id_usuario, inv.id_item, inv.cantidad,
                   inv.equipado, inv.fecha_adquisicion
            FROM inventarios inv
            WHERE inv.id_usuario = @userId
            ORDER BY inv.fecha_adquisicion DESC";

        IDataReader reader = DatabaseManager.Instance.ExecuteQuery(query,
            new SqliteParameter("@userId", userId));

        while (reader.Read())
        {
            int idItem = reader.GetInt32(2);
            Item item = itemDAO.GetItemById(idItem);

            InventoryItem invItem = new InventoryItem(
                reader.GetInt32(0), // id_inventario
                reader.GetInt32(1), // id_usuario
                item,
                reader.GetInt32(3), // cantidad
                reader.GetInt32(4) == 1, // equipado
                reader.GetString(5) // fecha_adquisicion
            );

            inventory.Add(invItem);
        }

        reader.Close();
        return inventory;
    }

    /// <summary>
    /// Añade un item al inventario del usuario
    /// Si el item ya existe y es acumulable, suma la cantidad
    /// </summary>
    public bool AddItemToInventory(int userId, int itemId, int cantidad = 1)
    {
        try
        {
            // Verificar si el item existe
            Item item = itemDAO.GetItemById(itemId);
            if (item == null)
            {
                Debug.LogError("Item no existe!");
                return false;
            }

            // Verificar si ya existe en el inventario
            string checkQuery = @"
                SELECT id_inventario, cantidad
                FROM inventarios
                WHERE id_usuario = @userId AND id_item = @itemId";

            IDataReader reader = DatabaseManager.Instance.ExecuteQuery(checkQuery,
                new SqliteParameter("@userId", userId),
                new SqliteParameter("@itemId", itemId));

            if (reader.Read())
            {
                // Ya existe, actualizar cantidad si es acumulable
                if (item.es_acumulable)
                {
                    int currentCantidad = reader.GetInt32(1);
                    int newCantidad = currentCantidad + cantidad;
                    reader.Close();

                    UpdateItemQuantity(userId, itemId, newCantidad);
                    Debug.Log($"Item {item.nombre} cantidad actualizada a {newCantidad}");
                    return true;
                }
                else
                {
                    reader.Close();
                    Debug.LogWarning("Item no acumulable ya existe en inventario");
                    return false;
                }
            }
            else
            {
                reader.Close();

                // No existe, insertar nuevo
                string insertQuery = @"
                    INSERT INTO inventarios (id_usuario, id_item, cantidad, equipado)
                    VALUES (@userId, @itemId, @cantidad, 0)";

                DatabaseManager.Instance.ExecuteNonQuery(insertQuery,
                    new SqliteParameter("@userId", userId),
                    new SqliteParameter("@itemId", itemId),
                    new SqliteParameter("@cantidad", cantidad));

                Debug.Log($"Item {item.nombre} añadido al inventario");
                return true;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error añadiendo item: " + e.Message);
            return false;
        }
    }

    /// <summary>
    /// Actualiza la cantidad de un item en el inventario
    /// Si la cantidad es 0 o menor, elimina el item
    /// </summary>
    public bool UpdateItemQuantity(int userId, int itemId, int newQuantity)
    {
        try
        {
            if (newQuantity <= 0)
            {
                return RemoveItemFromInventory(userId, itemId);
            }

            string query = @"
                UPDATE inventarios
                SET cantidad = @cantidad
                WHERE id_usuario = @userId AND id_item = @itemId";

            DatabaseManager.Instance.ExecuteNonQuery(query,
                new SqliteParameter("@cantidad", newQuantity),
                new SqliteParameter("@userId", userId),
                new SqliteParameter("@itemId", itemId));

            Debug.Log($"Cantidad actualizada a {newQuantity}");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error actualizando cantidad: " + e.Message);
            return false;
        }
    }

    /// <summary>
    /// Elimina completamente un item del inventario
    /// </summary>
    public bool RemoveItemFromInventory(int userId, int itemId)
    {
        try
        {
            string query = @"
                DELETE FROM inventarios
                WHERE id_usuario = @userId AND id_item = @itemId";

            DatabaseManager.Instance.ExecuteNonQuery(query,
                new SqliteParameter("@userId", userId),
                new SqliteParameter("@itemId", itemId));

            Debug.Log("Item eliminado del inventario");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error eliminando item: " + e.Message);
            return false;
        }
    }

    /// <summary>
    /// Equipa o desequipa un item
    /// </summary>
    public bool ToggleEquipItem(int userId, int itemId)
    {
        try
        {
            string query = @"
                UPDATE inventarios
                SET equipado = CASE WHEN equipado = 0 THEN 1 ELSE 0 END
                WHERE id_usuario = @userId AND id_item = @itemId";

            DatabaseManager.Instance.ExecuteNonQuery(query,
                new SqliteParameter("@userId", userId),
                new SqliteParameter("@itemId", itemId));

            Debug.Log("Estado de equipo cambiado");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error equipando item: " + e.Message);
            return false;
        }
    }

    /// <summary>
    /// Obtiene el peso total del inventario del usuario
    /// </summary>
    public float GetTotalWeight(int userId)
    {
        try
        {
            string query = @"
                SELECT COALESCE(SUM(i.peso * inv.cantidad), 0)
                FROM inventarios inv
                INNER JOIN items i ON inv.id_item = i.id_item
                WHERE inv.id_usuario = @userId";

            float weight = DatabaseManager.Instance.ExecuteScalar<float>(query,
                new SqliteParameter("@userId", userId));

            return weight;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error calculando peso: " + e.Message);
            return 0f;
        }
    }

    /// <summary>
    /// Obtiene el valor total del inventario del usuario
    /// </summary>
    public int GetTotalValue(int userId)
    {
        try
        {
            string query = @"
                SELECT COALESCE(SUM(i.precio_base * inv.cantidad), 0)
                FROM inventarios inv
                INNER JOIN items i ON inv.id_item = i.id_item
                WHERE inv.id_usuario = @userId";

            int value = DatabaseManager.Instance.ExecuteScalar<int>(query,
                new SqliteParameter("@userId", userId));

            return value;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error calculando valor: " + e.Message);
            return 0;
        }
    }

    /// <summary>
    /// Obtiene el número total de items en el inventario
    /// </summary>
    public int GetTotalItemCount(int userId)
    {
        try
        {
            string query = @"
                SELECT COUNT(*)
                FROM inventarios
                WHERE id_usuario = @userId";

            int count = DatabaseManager.Instance.ExecuteScalar<int>(query,
                new SqliteParameter("@userId", userId));

            return count;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error contando items: " + e.Message);
            return 0;
        }
    }
}
