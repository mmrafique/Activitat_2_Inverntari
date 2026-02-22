using System;

[Serializable]
public class Category
{
    public int id_categoria;
    public string nombre_categoria;
    public string descripcion_categoria;
    public string bonus_categoria;

    public Category() { }

    public Category(int id, string nombre, string desc, string bonus)
    {
        this.id_categoria = id;
        this.nombre_categoria = nombre;
        this.descripcion_categoria = desc;
        this.bonus_categoria = bonus;
    }
}
