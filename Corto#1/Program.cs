using System;
using System.Collections;

class Program
{
    static ArrayList productos = new ArrayList() { "Leche", "Carne", "Jabon", "Rizo" };
    static ArrayList ID = new ArrayList() { "4321", "1234", "4561", "0987"};
    static ArrayList tipo = new ArrayList() { "Alimentos", "Alimentos", "cuidado personal", "Lavanderia" };
    static ArrayList cantidad = new ArrayList() {"4", "3", "8", "7"};
    static ArrayList precio = new ArrayList() { "7", "4", "2", "1" };
    static ArrayList fechadevencimiento = new ArrayList() { "04/09/2026", "07/10/2026", "04/12/2026", "03/05/2026" };

    public static void Main(string[] args)
    {
        Admin();

        static void MenuCommand()
        {
            int opcionMenu = 0;
            do
            {
                Console.WriteLine("====MENU de opciones==== \nEscoja una opción");
                Console.WriteLine("1. Mostrar todos los productos");
                Console.WriteLine("2. Calcular promedio de los precios");
                Console.WriteLine("3. Mostrar productos con mayor precio");
                Console.WriteLine("4. Mostrar productos con menor precio");
                Console.WriteLine("5. Mostrar productos próximo a vencer");
                Console.WriteLine("6. Buscar productos por nombre, ID y caterogía");
                Console.WriteLine("7. Salir");

                string input = Console.ReadLine();
                if (int.TryParse(input, out opcionMenu) && (opcionMenu >= 1 && opcionMenu <= 7))
                {
                    switch (opcionMenu)
                    {
                        case 1:
                            Mostrarproducto();
                            break;
                        case 2:
                            Calcularpromedio();
                            break;
                        case 3:
                            MostrarMayorPrecio();
                            break;
                        case 4:
                            MostrarMenorPrecio();
                            break;
                        case 5:
                            MostrarProximoVencer();
                            break;
                        case 6:
                            BuscarProducto();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Opción no válida. Por favor, ingrese un número entre 1 y 7.");
                }
            } while (opcionMenu != 7);
        }

        static void Mostrarproducto()
        {
            Console.WriteLine("Lista de productos:");
            for (int i = 0; i < productos.Count; i++)
            {
                Console.WriteLine($"ID: {ID[i]}, Nombre: {productos[i]}, Tipo: {tipo[i]}, Cantidad: {cantidad[i]}, Precio:$ {precio[i]}, Fecha de vencimiento: {fechadevencimiento[i]}");
            }
        }

        static void Calcularpromedio()
        {
            if (precio.Count == 0)
            {
                Console.WriteLine("No hay productos para calcular el promedio.");
                return;
            }
            double suma = 0;
            for (int i = 0; i < precio.Count; i++)
            {
                suma += Convert.ToDouble(precio[i]);
            }
            double promedio = suma / precio.Count;
            Console.WriteLine($"El precio promedio de los productos es:  {promedio}");
        }

        static void MostrarMayorPrecio()
        {
            if (precio.Count == 0)
            {
                Console.WriteLine("No hay productos para mostrar.");
                return;
            }
            double mayorPrecio = Convert.ToDouble(precio[0]);
            int indiceMayor = 0;
            for (int i = 1; i < precio.Count; i++)
            {
                double precioActual = Convert.ToDouble(precio[i]);
                if (precioActual > mayorPrecio)
                {
                    mayorPrecio = precioActual;
                    indiceMayor = i;
                }
            }
            Console.WriteLine($"El producto con mayor precio es: ID: {ID[indiceMayor]}, Nombre: {productos[indiceMayor]}, Tipo: {tipo[indiceMayor]}, Cantidad: {cantidad[indiceMayor]}, Precio: {precio[indiceMayor]}, Fecha de vencimiento: {fechadevencimiento[indiceMayor]}");
        }

        static void MostrarMenorPrecio()
        {
            if (precio.Count == 0)
            {
                Console.WriteLine("No hay productos para mostrar.");
                return;
            }
            double menorPrecio = Convert.ToDouble(precio[0]);
            int indiceMenor = 0;
            for (int i = 1; i < precio.Count; i++)
            {
                double precioActual = Convert.ToDouble(precio[i]);
                if (precioActual < menorPrecio)
                {
                    menorPrecio = precioActual;
                    indiceMenor = i;
                }
            }
            Console.WriteLine($"El producto con menor precio es: ID: {ID[indiceMenor]}, Nombre: {productos[indiceMenor]}, Tipo: {tipo[indiceMenor]}, Cantidad: {cantidad[indiceMenor]}, Precio: {precio[indiceMenor]}, Fecha de vencimiento: {fechadevencimiento[indiceMenor]}");
        }

        static void MostrarProximoVencer()
        {
            if (fechadevencimiento.Count == 0)
            {
                Console.WriteLine("No hay productos para mostrar.");
                return;
            }
            DateTime fechaActual = DateTime.Now;
            int indiceProximoVencer = -1;
            DateTime fechaProximoVencer = DateTime.MaxValue;
            for (int i = 0; i < fechadevencimiento.Count; i++)
            {
                DateTime fechaVencimientoActual = Convert.ToDateTime(fechadevencimiento[i]);
                if (fechaVencimientoActual > fechaActual && fechaVencimientoActual < fechaProximoVencer)
                {
                    fechaProximoVencer = fechaVencimientoActual;
                    indiceProximoVencer = i;
                }
            }
            if (indiceProximoVencer != -1)
            {
                Console.WriteLine($"El producto próximo a vencer es: ID: {ID[indiceProximoVencer]}, Nombre: {productos[indiceProximoVencer]}, Tipo: {tipo[indiceProximoVencer]}, Cantidad: {cantidad[indiceProximoVencer]}, Precio: {precio[indiceProximoVencer]}, Fecha de vencimiento: {fechadevencimiento[indiceProximoVencer]}");
            }
            else
            {
                Console.WriteLine("No hay productos próximos a vencer.");
            }
        }

        static void BuscarProducto()
        {
            Console.WriteLine("Ingrese el nombre, ID o categoría del producto a buscar:");
            string busqueda = Console.ReadLine();
            bool encontrado = false;
            for (int i = 0; i < productos.Count; i++)
            {
                if (productos[i].ToString().Equals(busqueda, StringComparison.OrdinalIgnoreCase) ||
                    ID[i].ToString().Equals(busqueda, StringComparison.OrdinalIgnoreCase) ||
                    tipo[i].ToString().Equals(busqueda, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Producto encontrado: ID: {ID[i]}, Nombre: {productos[i]}, Tipo: {tipo[i]}, Cantidad: {cantidad[i]}, Precio:$ {precio[i]}, Fecha de vencimiento: {fechadevencimiento[i]}");
                    encontrado = true;
                }
            }
            if (!encontrado)
            {
                Console.WriteLine("No se encontró ningún producto con esa información.");
            }
        }

        static void Admin()
        {
            int opcionAdmin = 0;
            do
            {

                Console.WriteLine("Bienvenido al sistema de gestión de productos");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Listar productos");
                Console.WriteLine("3. Calcular el valor total del inventario");
                Console.WriteLine("4. Salir y Continuar al menú principal");

                string input = Console.ReadLine();
                if (int.TryParse(input, out opcionAdmin) && (opcionAdmin >= 1 && opcionAdmin <= 4))
                {
                    switch (opcionAdmin)
                    {
                        case 1:
                            AgregarProducto();
                            break;
                        case 2:
                            Listarproductos();
                            break;
                        case 3:
                            Calcularinventario();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Opción no válida. Por favor, ingrese un número valido");
                }

            } while (opcionAdmin != 4);

            MenuCommand();
        }

        static void AgregarProducto()
        {
            Console.WriteLine("Ingrese el nombre del producto");
            string nombreProducto = Console.ReadLine();
            Console.WriteLine("Ingrese el precio del producto");
            double precioProducto;
            while (true)
            {
                string input = Console.ReadLine();
                if (double.TryParse(input, out precioProducto) && precioProducto > 0)
                    break;
                Console.WriteLine("Precio no válido. Por favor, ingrese un número valido");
            }
            Console.WriteLine("Ingrese la cantidad del producto");
            int stockProducto;
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out stockProducto) && stockProducto >= 0)
                    break;
                Console.WriteLine("Cantidad no válida. Por favor, ingrese un número valido");
            }
            Console.WriteLine("Ingrese el ID del producto");
            int IDProducto;
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out IDProducto) && IDProducto >= 0)
                    break;
                Console.WriteLine("Error: Por favor, ingrese un número valido");
            }

            Console.WriteLine("Ingrese el tipo de producto");
            string tipoProducto = Console.ReadLine();

            Console.WriteLine("Ingrese la fecha de vencimineto del producto");
            string fechavencimiento = Console.ReadLine();


            productos.Add(nombreProducto);
            precio.Add(precioProducto);
            cantidad.Add(stockProducto);
            ID.Add(IDProducto);
            tipo.Add(tipoProducto);
            fechadevencimiento.Add(fechavencimiento);
            Console.WriteLine("Producto agregado exitosamente");
        }

        static void Listarproductos()
        {
            Console.WriteLine("Lista de productos:");
            for (int i = 0; i < productos.Count; i++)
            {
                Console.WriteLine($"ID: {ID[i]}, Nombre: {productos[i]}, Tipo: {tipo[i]}, Cantidad: {cantidad[i]}, Precio:$ {precio[i]}, Fecha de vencimiento: {fechadevencimiento[i]}");
            }
        }

        static void Calcularinventario()
        {
            double valorTotal = 0;
            for (int i = 0; i < productos.Count; i++)
            {
                valorTotal += Convert.ToDouble(precio[i]) * Convert.ToInt32(cantidad[i]);
            }
            Console.WriteLine($"El valor total del inventario es: {valorTotal}");
        }
    }
}
