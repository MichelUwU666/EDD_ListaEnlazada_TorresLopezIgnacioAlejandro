using ListaEnlazada.Logica;
using System.Linq.Expressions;
using System.Diagnostics;
internal class Program
{
    static MiListaEnlazada lista = new MiListaEnlazada();
    private static void Main(string[] args)
    {
        int opcion = 0;
        while (opcion != 15)
        {
            MostrarMenu();
            opcion = LeerEntero ("Elige una opción: ");

            try
            {
                switch (opcion)
                {
                    case 1:
                        int numero = LeerEntero("Numero: ");
                        lista.Agregar(numero);
                        Console.WriteLine("Agregado");
                        break;
                    case 2:
                        int numero2 = LeerEntero("Numero: ");
                        int posicion = LeerEntero("Posición: ");
                        lista.Insertar(numero2, posicion);
                        Console.WriteLine("Insertado");
                        break;
                    case 3:
                        int tipo = LeerEntero("1. Por posicion 2. Por valor: ");
                        if (tipo == 1)
                        {
                            int posicion2 = LeerEntero("Posición: ");
                            lista.EliminarPosicion(posicion2);
                            Console.WriteLine("Eliminado");

                        }

                        else
                        {
                            int valor67 = LeerEntero("Valor: ");
                            if (lista.EliminarValor(valor67))
                            {
                                Console.WriteLine("Eliminado");

                            }
                            else
                            {
                                Console.WriteLine("No se encontró el valor.");
                            }
                            
                        }
                        break;
                    case 4:
                        int posicion3 = LeerEntero("Posicion:");
                        int nuevo = LeerEntero("Nuevo valor: ");
                        lista.Cambiar(posicion3, nuevo);
                        Console.WriteLine("Cambiado");
                        break;
                    case 5:
                        Console.WriteLine(lista);
                        break;
                    case 6:
                        int cantidad = LeerEntero("Cuantos numeros: ");
                        int minimo = LeerEntero("Minimo: ");
                        int maximo = LeerEntero("Maximo: ");
                        lista.Llenar(cantidad, minimo, maximo);
                        Console.WriteLine("Lista llenada :) ");
                        break;
                    case 7:
                        MiListaEnlazada pares = lista.ObtenerPares();
                        Console.WriteLine("Números pares: " + pares);
                        break;
                    case 8:
                        MiListaEnlazada primos = lista.ObtenerPrimos();
                        Console.WriteLine("Números primos: " + primos);
                        break;
                    case 9:
                        int valor = LeerEntero("Valor a buscar: ");
                        Stopwatch reloj = Stopwatch.StartNew();
                        int posicion4 = lista.BusquedaSecuencial(valor);
                        reloj.Stop();

                        if(posicion4 == -1)
                        {
                            Console.WriteLine("No encontrado ");
                        }
                        else
                        {
                            Console.WriteLine("Encontrado en la posición: " + posicion4);
                        }
                        MostrarTiempo(reloj);
                        break;
                    case 10:

                        int valor2 = LeerEntero("Valor a buscar: ");
                        int comparaciones;
                        Stopwatch reloj2 = Stopwatch.StartNew();
                        int posicion5 = lista.BusquedaSecuencialMejoraada(valor2, out comparaciones);
                        reloj2.Stop();
                        if (posicion5 == -1)
                        {
                            Console.WriteLine("No encontrado ");
                        }
                        else
                        {
                            Console.WriteLine("Encontrado en la posición: " + posicion5);
                        }
                        MostrarTiempo(reloj2);
                        break;

                    case 11:
                        int valor3 = LeerEntero("Valor a buscar: ");
                        Stopwatch reloj3 = Stopwatch.StartNew();
                        MiListaEnlazada posiciones = lista.BuscarTodos(valor3);
                        reloj3.Stop();
                        
                        if (posiciones.EstaVacia)
                        {
                            Console.WriteLine("No encontrado ");
                        }
                        else
                        {
                            Console.WriteLine("Veces encontrado: : " + posiciones.Cantidad);
                            Console.WriteLine("Posiciones: ");
                            Console.WriteLine(posiciones);
                        }
                        MostrarTiempo(reloj3);
                        break;

                    case 12:
                        Console.WriteLine("Antes: ");
                        MostrarSiEsChica();

                        Stopwatch reloj4 = Stopwatch.StartNew();
                        lista.OrdenamientoBurbuja();
                        reloj4.Stop();
                        Console.WriteLine("Después: ");
                        MostrarSiEsChica();
                        MostrarTiempo(reloj4);
                        break;
                    case 13:
                        Console.WriteLine("Antes: ");
                        MostrarSiEsChica();
                        Stopwatch reloj5 = Stopwatch.StartNew();
                        lista.OrdenamientoSeleccion();
                        reloj5.Stop();
                        Console.WriteLine("Después: ");
                        MostrarSiEsChica();
                        MostrarTiempo(reloj5);
                        break;
                    case 14:
                        Console.WriteLine("Antes: ");
                        MostrarSiEsChica();
                        Stopwatch reloj6 = Stopwatch.StartNew();
                        lista.OdenamientoInsercion();
                        reloj6.Stop();
                        Console.WriteLine("Después: ");
                        MostrarSiEsChica();
                        MostrarTiempo(reloj6);
                        break;
                    case 15:
                        Console.WriteLine("Adios guapo ;)");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("\n Presiona una tecla :)");
            Console.ReadKey();
        }
        
    }

    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("MENU :D \n");
        Console.WriteLine("1. Agregar");
        Console.WriteLine("2. Insertar");
        Console.WriteLine("3. Eliminar");
        Console.WriteLine("4. Cambiar");
        Console.WriteLine("5. Mostrar Lista");
        Console.WriteLine("6. Llenar Aleatoriamente");
        Console.WriteLine("7. Obtener Pares");
        Console.WriteLine("8. Obtener Primos");
        Console.WriteLine("9. Busqueda secuencial");
        Console.WriteLine("10. Busqueda Mejorada");
        Console.WriteLine("11. Buscar todos");
        Console.WriteLine("12. Ordenamiento Burbuja");
        Console.WriteLine("13. Ordenamiento Selección");
        Console.WriteLine("14. Ordenamiento Inserción");
        Console.WriteLine("15. Salir");
    }

    static int LeerEntero(string mensaje)
    {
        int numero;
        Console.WriteLine(mensaje);
        while (!int.TryParse(Console.ReadLine(), out numero))
        {
            Console.WriteLine("Introduce un número válido.");
        }
        return numero;
    }

    static void MostrarTiempo(Stopwatch reloj) {
        double nanosTotales = reloj.ElapsedTicks * (1000000000.0 / Stopwatch.Frequency);
        long total = (long)nanosTotales;
        long minutos = total / 60000000000;
        long segundos = (total / 1000000000) % 60;
        long milisegundos = (total / 1000000) % 1000;
        long nanosegundos = total % 1000000;
        Console.WriteLine("Tiemppo: " + minutos + " min, " + segundos + " s, "+milisegundos+" ms "+ nanosegundos + "ns");
        Console.WriteLine("Total en nanosegundos: " + total);
        
    }

    static void MostrarSiEsChica()
    {
        if (lista.Cantidad <= 100)
        {
            Console.WriteLine(lista);
        }
        else
        {
            Console.WriteLine("Lista de "+ lista.Cantidad + " elementos, no se muestra ");
        }
    }
}