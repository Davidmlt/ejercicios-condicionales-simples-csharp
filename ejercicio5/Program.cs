namespace ejercicio5;

class Program
{
    static void Main(string[] args)
    {
        //Hacer un programa para ingresar cuatro números y 
        // luego mostrar por pantalla cuáles son mayores a 100.

        int n, n2, n3, n4;

        Console.WriteLine("Ingrese un numero");
        n = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo numero");
        n2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el tercer numero: ");
        n3 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el cuarto numero: ");
        n4 = int.Parse(Console.ReadLine());

        if (n > 100)
        {
            Console.WriteLine("El numero: " + n + " es mayor a 100");
        }
        if (n2 > 100)
        {
            Console.WriteLine("El numero: " + n2 + " es mayor a 100");
        }
        if (n3 > 100)
        {
            Console.WriteLine("El numero: " + n3 + " es mayor a 100");
        }
        if (n4 > 100)
        {
            Console.WriteLine("El numero: " + n4 + " es mayor a 100");
        }
    }
}
