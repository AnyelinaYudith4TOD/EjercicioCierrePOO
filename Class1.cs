using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp20
{
    public class Producto
    {
        public int Id_Product { get; }
        private string NomProduct;
        public string nombreproducto
        {
            get { return NomProduct; }
        }
        private double CostProduct;
        private int CantProduct;

        public int cantidadproducto
        {
            get { return CantProduct; }
        }
       

        public Producto(int ID_Product, string NOMProduct, double COSTProduct, int CANTProduct)
        {
            Id_Product = ID_Product;
            NomProduct = NOMProduct;
            CostProduct = COSTProduct;
            CantProduct = CANTProduct;


        }

        public void vender(int cantidad)
        {
            if (cantidad > CantProduct)
            {
                Console.WriteLine("No se puede vender mas de lo que tienes");
            }
            else if (cantidad <= 0)
            {
                Console.WriteLine("No puedes vender una cantidad igual a 0 tampoco negativa");
            }
            else
            {
                CantProduct = CantProduct - cantidad;
            }
        }

        public void surtir(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("Amigo No se puede anadir una cantidad igual a 0 y mucho menos negativa");
            }
            else
            {
                CantProduct = CantProduct + cantidad;
            }
        }

        public void MostrarProducto()
        {
            Console.WriteLine($"Codigo: {Id_Product}\nNombre: {NomProduct}\nPrecio: {CostProduct}\nExistencia: {CantProduct}\n");
        }


    }

}
