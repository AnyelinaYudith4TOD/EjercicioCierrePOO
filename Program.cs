namespace ConsoleApp20
{

    class Program
    {
        static void Main(string[] args)


        {
            int Opcion = 0;
            
            List < Producto > Listaproductos = new List<Producto>();
            do
            {
                Console.WriteLine("=============================");
                Console.WriteLine("    Opciones de la tienda    ");
                Console.WriteLine("=============================");
                Console.WriteLine("Opcion 0 :Salir");
                Console.WriteLine("Opcion 1 :Agregar un producto");
                Console.WriteLine("Opcion 2 :Vender un producto");
                Console.WriteLine("Opcion 3 :reabastecer un producto");
                Console.WriteLine("Opcion 4 :Mostrar informacion de un producto");

                Console.WriteLine("escoje la que desees hacer");
                Opcion = Convert.ToInt32(Console.ReadLine());


                switch (Opcion)
                {


                    case 0:
                        Console.WriteLine("Gracias por entar");
                        break;
                    case 1:
                        Console.WriteLine("Escogiste agregar un producto");
                        Console.WriteLine("Escribe el ID del producto: ");
                        string textoId = Console.ReadLine();
                        int id;

                        while (!int.TryParse(textoId, out id))
                        {
                            Console.WriteLine("Amigo, solo se aceptan numeros.");
                            Console.Write("Escribe el ID otra vez: ");
                            textoId = Console.ReadLine();
                        }

                        
                        Console.Write("Escribe el nombre del producto: ");
                        string nombre = Console.ReadLine();

                        while (nombre == null || nombre == "")
                        {
                            Console.WriteLine("Hey por favor escribe, no puedes dejar el nombre vacio ni nulo");
                            Console.Write("Escribe el nombre otra vez: ");
                            nombre = Console.ReadLine();
                        }

                        
                        Console.Write("Escribe el costo del producto: ");
                        string textoCosto = Console.ReadLine();
                        double costo;

                        while (!double.TryParse(textoCosto, out costo) || costo <= 0)
                        {
                            Console.WriteLine("El producto no puede costar 0 o menos ni llevar letras.");
                            Console.Write("Escribe el costo otra vez: ");
                            textoCosto = Console.ReadLine();
                        }

                        int cantidad;
                        Console.Write("Ingresa la cantidad del producto : ");
                        string textoCantidad = Console.ReadLine();

                        while (!int.TryParse(textoCantidad, out cantidad) || cantidad <= 0)
                        {
                            Console.Write("Error. La cantidad debe ser mayor a 0: ");
                            textoCantidad = Console.ReadLine();
                        }


                        Producto producto1 = new Producto(id, nombre, costo, cantidad);
                        Listaproductos.Add(producto1);
                         Console.WriteLine("Producto agregado exitosamente.");
                        break;
                    case 2:
                       
                        for (int i = 0; i < Listaproductos.Count; i++)
                        {
                            Console.WriteLine($"{i} - {Listaproductos[i].nombreproducto} (Disponibles: {Listaproductos[i].cantidadproducto})");
                        }

                        Console.WriteLine("Ingrese el número del producto a vender: ");
                        int indice = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Ingrese la cantidad que desea vender: ");
                        int Cantidad = Convert.ToInt32(Console.ReadLine());

                        Listaproductos[indice].vender(Cantidad);
                        Console.WriteLine("Venta realizada exitosamente.");
                        break;

                    case 3:
                        for (int i = 0; i < Listaproductos.Count; i++)
                        {
                            Console.WriteLine($"{i} - {Listaproductos[i].nombreproducto} (Disponibles: {Listaproductos[i].cantidadproducto})");
                        }

                        Console.WriteLine("Ingrese el número del producto a surtir: ");
                        int indiceSurtir = Convert.ToInt32(Console.ReadLine());

                        if (indiceSurtir >= 0 && indiceSurtir < Listaproductos.Count)
                        {
                            Console.WriteLine("Ingrese la cantidad que desea surtir: ");
                            int cantidadSurtir = Convert.ToInt32(Console.ReadLine());

                            Listaproductos[indiceSurtir].surtir(cantidadSurtir);
                            Console.WriteLine("Surtido realizado exitosamente.");
                        }
                        else
                        {
                            Console.WriteLine("Ese número de producto no existe.");
                        }
                        break;
                    case 4:
                    
                        for (int i = 0; i < Listaproductos.Count; i++)
                        {
                            Console.WriteLine($"{i} - {Listaproductos[i].nombreproducto}");
                        }

                        Console.WriteLine("Ingrese el número del producto que desea ver: ");
                        int indiceMostrar = Convert.ToInt32(Console.ReadLine());

                        if (indiceMostrar >= 0 && indiceMostrar < Listaproductos.Count)
                        {
                            Listaproductos[indiceMostrar].MostrarProducto();
                        }
                        else
                        {
                            Console.WriteLine("amiguito , ese indice de producto no existe.");
                        }
                        break;
                        default:
                        Console.WriteLine("Opción no válida. Elige un número entre 0 y 4.");
                        break;

                }
            } while (Opcion != 0);
        }
    }
}
