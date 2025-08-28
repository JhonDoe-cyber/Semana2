using System;

class Program
{
    static void Main()
    {
        int opcionProducto, opcionTamanio, opcionPago;
        double precio = 0, descuento = 0, incremento = 0, total = 0;

        Console.WriteLine("==== TIENDA DE JUGOS ====");
        Console.WriteLine("1. Jugo de Naranja");
        Console.WriteLine("2. Jugo de Fresas");
        Console.WriteLine("3. Jugo de Lúcuma");
        Console.WriteLine("4. Jugo de Papaya");
        Console.WriteLine("5. Jugo Surtido");
        Console.WriteLine("6. Jugo de Piña");

        Console.Write("Seleccione el producto (1-6): ");
        opcionProducto = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Ingrese tamaño (1=Large, 2=Medium, 3=Small): ");
        opcionTamanio = int.Parse(Console.ReadLine() ?? "0");

        switch (opcionProducto)
        {
            case 1: // Naranja
                if (opcionTamanio == 1) precio = 15.50;
                else if (opcionTamanio == 2) precio = 12.00;
                else if (opcionTamanio == 3) precio = 10.50;
                else { Console.WriteLine("Tamaño no válido."); return; }
                break;

            case 2: // Fresas
                if (opcionTamanio == 1) precio = 17.00;
                else if (opcionTamanio == 2) precio = 13.70;
                else if (opcionTamanio == 3) precio = 11.50;
                else { Console.WriteLine("Tamaño no válido."); return; }
                break;

            case 3: // Lúcuma
                if (opcionTamanio == 1) precio = 14.20;
                else if (opcionTamanio == 2) precio = 11.50;
                else if (opcionTamanio == 3) precio = 9.70;
                else { Console.WriteLine("Tamaño no válido."); return; }
                break;

            case 4: // Papaya
                if (opcionTamanio == 1) precio = 10.00;   // según enunciado
                else if (opcionTamanio == 2) precio = 8.50;
                else if (opcionTamanio == 3) precio = 6.50;
                else { Console.WriteLine("Tamaño no válido."); return; }
                break;

            case 5: // Surtido
                if (opcionTamanio == 1) precio = 20.00;
                else if (opcionTamanio == 2) precio = 17.00;
                else if (opcionTamanio == 3) precio = 15.00;
                else { Console.WriteLine("Tamaño no válido."); return; }
                break;

            case 6: // Piña
                if (opcionTamanio == 1) precio = 11.50;
                else if (opcionTamanio == 2) precio = 9.40;
                else if (opcionTamanio == 3) precio = 7.20;
                else { Console.WriteLine("Tamaño no válido."); return; }
                break;

            default:
                Console.WriteLine("Producto no válido.");
                return;
        }

        Console.Write("Ingrese forma de pago (1=Efectivo, 2=Electrónico): ");
        opcionPago = int.Parse(Console.ReadLine() ?? "0");

        double totalBase = precio;

        if (opcionPago == 1)
        {
            descuento = precio * 0.10;
            total = precio - descuento;
        }
        else if (opcionPago == 2)
        {
            incremento = precio * 0.05;
            total = precio + incremento;
        }
        else
        {
            Console.WriteLine("Forma de pago no válida.");
            return;
        }

        Console.WriteLine("\n=== FACTURA ===");
        Console.WriteLine($"Precio base: S/ {totalBase:0.00}");
        if (descuento > 0) Console.WriteLine($"Descuento (10%): -S/ {descuento:0.00}");
        if (incremento > 0) Console.WriteLine($"Recargo (5%): +S/ {incremento:0.00}");
        Console.WriteLine($"TOTAL A PAGAR: S/ {total:0.00}");
    }
}
