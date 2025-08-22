// Martin Tomas Correa Pardo - 4A - Liceo Politecnico Los Arenales 
List<Dictionary<string, object>> OrdenesProduccion = new List<Dictionary<string, object>>();
while (true)
{
    Console.WriteLine("Ordenes de produccion");
    Console.WriteLine("1. Agregar id");
    Console.WriteLine("2. Obtener todos los productos");
    Console.WriteLine("3. Actualizar un producto");
    Console.WriteLine("4. Eliminar un producto");
    Console.WriteLine("5. Salir");
    string opcion = Console.ReadLine()!;
    if (opcion == "1")
    {
        Console.WriteLine("Bienvenido a agregar orden");
        Console.WriteLine("Agregar id");
        int id = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Agregar producto");
        string producto = Console.ReadLine()!;
        Console.WriteLine("Agregar cantidad");
        int cantidad = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Agregar estado");
        bool estado = bool.Parse(Console.ReadLine()!);

        var ordenproduccion = new Dictionary<string, object>();
        ordenproduccion["id"] = id;
        ordenproduccion["producto"] = producto;
        ordenproduccion["cantidad"] = cantidad;
        ordenproduccion["estado"] = estado;

        OrdenesProduccion.Add(ordenproduccion);
        Console.WriteLine("Producto agregado");
    }
    else if (opcion == "2")
    {
        Console.WriteLine("Bienvenido a obtener todos los productos");
        foreach (var item in OrdenesProduccion)
        {
            Console.WriteLine($"producto: {item["id"]} - {item["producto"]} - {item["cantidad"]} - {item["estado"]}");
        }
    }
    else if (opcion == "3")
    {
        Console.WriteLine("Bienvenido a actualizar un producto");
        Console.WriteLine("Ingrese el id del producto a actualizar: ");
        string actualizar = Console.ReadLine()!;
        var ordenproduccion = OrdenesProduccion.Find(x => x["id"].ToString() == actualizar);
        if (ordenproduccion != null)
        {
            Console.WriteLine("Ingresa nuevo id: ");
            ordenproduccion["id"] = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Ingrese nuevo producto: ");
            ordenproduccion["producto"] = Console.ReadLine()!;
            Console.WriteLine("Ingrese nueva cantidad ");
            ordenproduccion["cantidad"] = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Ingrese nuevo estado");
            ordenproduccion["estado"] = bool.Parse(Console.ReadLine()!);
            Console.WriteLine("Producto actualizado");
        }
    }
    else if (opcion == "4")
    {
        Console.WriteLine("Bienvenido a eliminar un producto");
        Console.WriteLine("Ingrese el id del producto a eliminar: ");
        string eliminar = Console.ReadLine()!;
        var ordenproduccion = OrdenesProduccion.RemoveAll(d => d["id"].ToString() == eliminar );
        Console.WriteLine("Producto eliminado");
    }
    else if (opcion == "5")
    {
        Console.WriteLine("Saliendo del programa");
        break;
    }
    else
    {
        Console.WriteLine("Opcion no valida, intenta de nuevo");
    }
}