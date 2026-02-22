using System;

[Serializable]
public class InventoryItem
{
    public int id_inventario;
    public int id_usuario;
    public Item item; // Referencia al item completo
    public int cantidad;
    public bool equipado;
    public string fecha_adquisicion;

    public InventoryItem() { }

    public InventoryItem(int idInv, int idUser, Item item, int cant, bool equip, string fecha)
    {
        this.id_inventario = idInv;
        this.id_usuario = idUser;
        this.item = item;
        this.cantidad = cant;
        this.equipado = equip;
        this.fecha_adquisicion = fecha;
    }
}
