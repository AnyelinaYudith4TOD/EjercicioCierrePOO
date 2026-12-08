using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp20
{
    public class Producto
    {
        public int Id_Product { get; }
        private string NomProduct;
        private double CostProduct;
        private int CantProduct;

        public Producto(int ID_Product, string NOMProduct, double COSTProduct, int CANTProduct)
        {
            Id_Product = ID_Product;
            AsignarNombre(NOMProduct);
            Precio = COSTProduct;
            Existencia(CANTProduct);


        }

        public void AsignarNombre(string nombre)
        {
            if (nombre == null || nombre == "")
            {
                Console.WriteLine("Amigo ,No puedes dejar el nombre vacio ni nulo");
            }
            else if (nombre.Contains(' '))
            {
                Console.WriteLine("No puedes ponerle espacios al nombre");
            }
            else
            {
                NomProduct = nombre;
            }
        }

        public double Precio
        {
            get { return CostProduct; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("El producto no puede costar 0 o menos");
                }
                else
                {
                    CostProduct = value;
                }
            }
        }


        public void Existencia(int cantidad)
        {
            if (cantidad < 0)
            {
                Console.WriteLine("No puedes ponerle una existencia negativa");
            }
            else
            {
                CantProduct = cantidad;
            }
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
                Console.WriteLine("No se puede anadir una cantidad igual a 0 y mucho menos negativa");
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
