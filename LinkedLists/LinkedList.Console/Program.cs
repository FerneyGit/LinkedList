using System;
using LinkedList.Core;

Console.WriteLine("");
Console.Write("Ingrese el tipo de dato que va a usar (1 = string, 2 = int): ");
var tipo = Console.ReadLine();

if (tipo == "2")
{
    var list = new SinglyLinkedList<int>();
    MenuInt(list);
}
else
{
    var list = new SinglyLinkedList<string>();
    MenuString(list);
}

static void MenuString(SinglyLinkedList<string> list)
{
    string opc;
    do
    {
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("1. Adicionar.");
        Console.WriteLine("2. Mostar hacia adelante.");
        Console.WriteLine("3. Mostar hacia atrás.");
        Console.WriteLine("4. Ordenar decentemente.");
        Console.WriteLine("5. Mostrar la(s) moda(s).");
        Console.WriteLine("6. Mostrar gráfico.");
        Console.WriteLine("7. Existe.");
        Console.WriteLine("8. Eliminar una ocurrencia.");
        Console.WriteLine("9. Eliminar todas las ocurrencias.");
        Console.WriteLine("0. Salir");
        Console.Write("Opción: ");
        opc = Console.ReadLine()!;

        switch (opc)
        {
            case "1":
                Console.Write("Ingrese el valor: ");
                var val = Console.ReadLine()!;
                list.InsertOrdered(val);
                break;
            case "2":
                Console.WriteLine("Mostrando hacia adelante:");
                list.PrintForward();
                break;
            case "3":
                Console.WriteLine("Mostrando hacia atrás:");
                list.PrintBackward();
                break;
            case "4":
                list.ReverseOrder();
                Console.WriteLine("Orden invertido.");
                break;
            case "5":
                var modes = list.Modes();
                if (modes.Count == 0) Console.WriteLine("Lista vacía.");
                else
                {
                    Console.WriteLine("Moda(s): " + string.Join(", ", modes));
                }
                break;
            case "6":
                Console.WriteLine("Gráfico de ocurrencias:");
                list.PrintGraph();
                break;
            case "7":
                Console.Write("Valor a buscar: ");
                var q = Console.ReadLine()!;
                Console.WriteLine(list.Exists(q) ? "Existe" : "No existe");
                break;
            case "8":
                Console.Write("Valor a eliminar (primera ocurrencia): ");
                var rem = Console.ReadLine()!;
                Console.WriteLine(list.RemoveFirstOccurrence(rem) ? "Eliminado" : "No encontrado");
                break;
            case "9":
                Console.Write("Valor a eliminar (todas las ocurrencias): ");
                var remAll = Console.ReadLine()!;
                var count = list.RemoveAllOccurrences(remAll);
                Console.WriteLine($"Eliminadas: {count}");
                break;
            case "0":
                Console.WriteLine("Saliendo...");
                break;
            default:
                Console.WriteLine("Opción inválida");
                break;
        }
    } while (opc != "0");
}

static void MenuInt(SinglyLinkedList<int> list)
{
    string opc;
    do
    {
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("1. Adicionar.");
        Console.WriteLine("2. Mostar hacia adelante.");
        Console.WriteLine("3. Mostar hacia atrás.");
        Console.WriteLine("4. Ordenar decentemente.");
        Console.WriteLine("5. Mostrar la(s) moda(s).");
        Console.WriteLine("6. Mostrar gráfico.");
        Console.WriteLine("7. Existe.");
        Console.WriteLine("8. Eliminar una ocurrencia.");
        Console.WriteLine("9. Eliminar todas las ocurrencias.");
        Console.WriteLine("0. Salir");
        Console.Write("Opción: ");
        opc = Console.ReadLine()!;

        switch (opc)
        {
            case "1":
                Console.Write("Ingrese el valor (entero): ");
                if (int.TryParse(Console.ReadLine(), out int v))
                    list.InsertOrdered(v);
                else
                    Console.WriteLine("Valor inválido.");
                break;
            case "2":
                Console.WriteLine("Mostrando hacia adelante:");
                list.PrintForward();
                break;
            case "3":
                Console.WriteLine("Mostrando hacia atrás:");
                list.PrintBackward();
                break;
            case "4":
                list.ReverseOrder();
                Console.WriteLine("Orden invertido.");
                break;
            case "5":
                var modes = list.Modes();
                if (modes.Count == 0) Console.WriteLine("Lista vacía.");
                else Console.WriteLine("Moda(s): " + string.Join(", ", modes));
                break;
            case "6":
                Console.WriteLine("Gráfico de ocurrencias:");
                list.PrintGraph();
                break;
            case "7":
                Console.Write("Valor a buscar (entero): ");
                if (int.TryParse(Console.ReadLine(), out int q))
                    Console.WriteLine(list.Exists(q) ? "Existe" : "No existe");
                else
                    Console.WriteLine("Valor inválido.");
                break;
            case "8":
                Console.Write("Valor a eliminar (primera ocurrencia) entero: ");
                if (int.TryParse(Console.ReadLine(), out int rem))
                    Console.WriteLine(list.RemoveFirstOccurrence(rem) ? "Eliminado" : "No encontrado");
                else
                    Console.WriteLine("Valor inválido.");
                break;
            case "9":
                Console.Write("Valor a eliminar (todas las ocurrencias) entero: ");
                if (int.TryParse(Console.ReadLine(), out int remAll))
                {
                    var c = list.RemoveAllOccurrences(remAll);
                    Console.WriteLine($"Eliminadas: {c}");
                }
                else
                    Console.WriteLine("Valor inválido.");
                break;
            case "0":
                Console.WriteLine("Saliendo...");
                break;
            default:
                Console.WriteLine("Opción inválida");
                break;
        }
    } while (opc != "0");
}
