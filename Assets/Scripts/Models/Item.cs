using System;

[Serializable]
public class Item
{
    public int id_item;
    public string nombre;
    public string descripcion;
    public string tipo;
    public string rareza;
    public int precio_base;
    public bool es_acumulable;
    public string icono;
    public float peso;

    public Item() { }

    public Item(int id, string nombre, string desc, string tipo, string rareza, int precio, bool acumulable, string icono, float peso)
    {
        this.id_item = id;
        this.nombre = nombre;
        this.descripcion = desc;
        this.tipo = tipo;
        this.rareza = rareza;
        this.precio_base = precio;
        this.es_acumulable = acumulable;
        this.icono = icono;
        this.peso = peso;
    }
}
