namespace Examen_Unidad1.Ejercicios
{
    public class Ejer2
    {
        public void ejer2()
        {
            decimal saldo = decimal.Parse(Console.ReadLine()!);
            string basico = "Basico";
            string mensaje = "Abra un CDT para mejorar su categoría.";

            string plata = "Plata";
            string mensaje2 = "Tiene acceso a tarjeta de débito sin comisión.";

            string oro = "Oro";
            string mensaje3 = "¡Felicidades! Accede a tasas preferenciales.";

            string platino = "Platino";
            string mensaje4 = "¡Cliente VIP! Accede a todos los beneficios del banco.";


            if (saldo < 1001 && saldo > 0)
            {
                Console.Write($"Saldo : {saldo}\n");
                Console.Write($"Categoria asignada : {basico}\n");
                Console.Write($"{mensaje}\n");
            }
            else if (saldo < 5000)
            {
                Console.Write($"Saldo : {saldo}\n");
                Console.Write($"Categoria asignada : {plata}\n");
                Console.Write($"{mensaje2}\n");
            }
            else if (saldo < 20000)
            {
                Console.Write($"Saldo : {saldo}\n");
                Console.Write($"Categoria asignada : {oro}\n");
                Console.Write($"{mensaje3}\n");
            }
            else if (saldo > 20000 )
            {
                Console.Write($"Saldo : {saldo}\n");
                Console.Write($"Categoria asignada : {platino}\n");
                Console.Write($"{mensaje4}\n");
            }


        }
    }
}