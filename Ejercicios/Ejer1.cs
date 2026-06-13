namespace Examen_Unidad1.Ejercicios
{
    public class Ejer1
    {
        public void ejer1()
        {
            string nombreProducto = "Fertilizante NPK";
            double precioPorKg = 35.75;
            int cantidadKg = 12;
            int descuentoPorcentaje = 10;

            double subtotal = precioPorKg * cantidadKg;
            double descuento = subtotal * descuentoPorcentaje / 100;
            double totalFinal = subtotal - descuento;


            Console.Write("==FACTURA AGROCOPRAN==\n");
            Console.Write($"Producto : {nombreProducto}\n");
            Console.Write($"Cantidad : {cantidadKg}\n");
            Console.Write($"Precio/kg : {precioPorKg}\n");
            Console.Write($"Subtotal : {subtotal}\n");
            Console.Write($"Descuento : {descuento}\n");
            Console.Write($"Total : {totalFinal}\n");
        }
    }
}