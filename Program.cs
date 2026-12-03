using ListaEnlazada.Logica;
internal class Program
{
    private static void Main(string[] args)
    {
        MiListaEnlazada lista = new MiListaEnlazada();
        Console.WriteLine("Lista creada. Canridad: " + lista.Cantidad);
        Console.ReadKey();
    }
}