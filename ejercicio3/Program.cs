namespace ejercicio3;

class Program
{
    static void Main(string[] args)
    {
        //Una casa de video juegos otorga un descuento dependiendo del importe de la compra realizada
        //  según los siguientes valores:

        //Si el importe es menor a ARS 1000, no hay descuento.
        //Si el importe es ARS 1000 o más pero menor a ARS 5000, aplica un descuento del 10%.
        //Si el importe es ARS 5000 o más, aplica un descuento del 18%.
        //Hacer un programa para ingresar un importe de venta y luego muestre por pantalla el importe final 
        // con el descuento que corresponda.

        float importeVenta;

        Console.WriteLine("Ingrese el importe de la venta: ");
        importeVenta = float.Parse(Console.ReadLine());

        if (importeVenta >= 5000)
        {
            importeVenta = importeVenta * 0.82F;
            Console.WriteLine("El importe final es: " + importeVenta + " $ con un descuento del 18 %");
        }
        else if (importeVenta >= 1000)
        {
            importeVenta = importeVenta * 0.90F;
            Console.WriteLine("El importe final es: " + importeVenta +  " $ con un descuento del 10 % ");
        }
        else
        {
            Console.WriteLine("El importe final es: " + importeVenta + " $ no a tenido descuento");
        }

    }
}
