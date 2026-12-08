

namespace ConsoleApp20
{

    class Program
    {
        static void Main(string[] args)


        {

            Producto primerproducto = new Producto(1, "Mabis", 40, 65);
            primerproducto.MostrarProducto();

            Producto segundoproducto = new Producto(2, "GalletasDino", 25, 65);
            segundoproducto.MostrarProducto();

            Producto tercerproducto = new Producto(3, "Sandwitch", 150, 25);
            tercerproducto.MostrarProducto();

            Producto cuartoproducto = new Producto(4, "Oreos", -35, 75);

            Producto quintoproducto = new Producto(5, "", 35, 100);

            primerproducto.vender(70);

        }
    }
}