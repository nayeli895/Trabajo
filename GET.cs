using System;

class Producto
{
    // Atributos privados
    private string codigo;
    private string descripcion;
    private double precio;

    // Métodos públicos get y set
    public string GetCodigo()
    {
        return codigo;
    }

    public void SetCodigo(string codigo)
    {
        this.codigo = codigo;
    }

    public string GetDescripcion()
    {
        return descripcion;
    }

    public void SetDescripcion(string descripcion)
    {
        this.descripcion = descripcion;
    }

    public double GetPrecio()
    {
        return precio;
    }

    public void SetPrecio(double precio)
    {
        this.precio = precio;
    }
}

// Clase conductora
class Program
{
    static void Main(string[] args)
    {
        Producto p = new Producto();

        p.SetCodigo("001");
        p.SetDescripcion("Producto A");
        p.SetPrecio(10.5);

        Console.WriteLine(p.GetCodigo());
        Console.WriteLine(p.GetDescripcion());
        Console.WriteLine(p.GetPrecio());
    }
}
