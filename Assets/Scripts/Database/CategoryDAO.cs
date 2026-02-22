using System.Collections.Generic;
using System.Data;
using Mono.Data.Sqlite;
using UnityEngine;

public class CategoryDAO
{
    /// <summary>
    /// Obtiene todas las categorías disponibles
    /// </summary>
    public List<Category> GetAllCategories()
    {
        List<Category> categories = new List<Category>();
        string query = "SELECT * FROM categorias ORDER BY nombre_categoria";

        IDataReader reader = DatabaseManager.Instance.ExecuteQuery(query);

        while (reader.Read())
        {
            Category cat = new Category(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3)
            );
            categories.Add(cat);
        }

        reader.Close();
        return categories;
    }

    /// <summary>
    /// Obtiene todas las categorías asignadas a un item específico
    /// </summary>
    public List<Category> GetCategoriesForItem(int itemId)
    {
        List<Category> categories = new List<Category>();

        string query = @"
            SELECT c.id_categoria, c.nombre_categoria, c.descripcion_categoria, c.bonus_categoria
            FROM categorias c
            INNER JOIN item_categorias ic ON c.id_categoria = ic.id_categoria
            WHERE ic.id_item = @itemId";

        IDataReader reader = DatabaseManager.Instance.ExecuteQuery(query,
            new SqliteParameter("@itemId", itemId));

        while (reader.Read())
        {
            Category cat = new Category(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3)
            );
            categories.Add(cat);
        }

        reader.Close();
        return categories;
    }

    /// <summary>
    /// Obtiene todos los items que pertenecen a una categoría
    /// </summary>
    public List<Item> GetItemsByCategory(int categoryId)
    {
        List<Item> items = new List<Item>();
        ItemDAO itemDAO = new ItemDAO();

        string query = @"
            SELECT i.id_item
            FROM items i
            INNER JOIN item_categorias ic ON i.id_item = ic.id_item
            WHERE ic.id_categoria = @catId
            ORDER BY i.nombre";

        IDataReader reader = DatabaseManager.Instance.ExecuteQuery(query,
            new SqliteParameter("@catId", categoryId));

        while (reader.Read())
        {
            int itemId = reader.GetInt32(0);
            Item item = itemDAO.GetItemById(itemId);
            if (item != null)
                items.Add(item);
        }

        reader.Close();
        return items;
    }

    /// <summary>
    /// Obtiene una categoría por su ID
    /// </summary>
    public Category GetCategoryById(int categoryId)
    {
        string query = "SELECT * FROM categorias WHERE id_categoria = @id";
        IDataReader reader = DatabaseManager.Instance.ExecuteQuery(query,
            new SqliteParameter("@id", categoryId));

        Category category = null;
        if (reader.Read())
        {
            category = new Category(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3)
            );
        }

        reader.Close();
        return category;
    }

    /// <summary>
    /// Asigna un item a una categoría
    /// </summary>
    public bool AssignItemToCategory(int itemId, int categoryId)
    {
        try
        {
            string query = @"
                INSERT OR IGNORE INTO item_categorias (id_item, id_categoria)
                VALUES (@itemId, @categoryId)";

            DatabaseManager.Instance.ExecuteNonQuery(query,
                new SqliteParameter("@itemId", itemId),
                new SqliteParameter("@categoryId", categoryId));

            Debug.Log("Item asignado a categoría");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error asignando categoría: " + e.Message);
            return false;
        }
    }

    /// <summary>
    /// Remueve un item de una categoría
    /// </summary>
    public bool RemoveItemFromCategory(int itemId, int categoryId)
    {
        try
        {
            string query = @"
                DELETE FROM item_categorias
                WHERE id_item = @itemId AND id_categoria = @categoryId";

            DatabaseManager.Instance.ExecuteNonQuery(query,
                new SqliteParameter("@itemId", itemId),
                new SqliteParameter("@categoryId", categoryId));

            Debug.Log("Item removido de categoría");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error removiendo categoría: " + e.Message);
            return false;
        }
    }
}
