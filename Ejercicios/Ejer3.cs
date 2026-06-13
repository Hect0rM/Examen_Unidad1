using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Examen_Unidad1.Ejercicios
{
    public class Ejer3
    {
        public void ejer3()
        {
            Console.Write("Ingrese el Numero a multiplicar: ");
            int mult = int.Parse(Console.ReadLine()!);

            Console.Write("Ingrese hasta que numero va a Multiplicar: ");
            int cant = int.Parse(Console.ReadLine()!);

            int i;

            Console.Write($"La tabla del {mult} al {cant} es: \n");
            Console.Write("=================================\n");


            if ( cant > 0 || mult > 0)
            {
                    for ( i = 0 ; i<= cant; i++ )
                {
                    int sol = i*mult;
                    Console.Write($"{mult} X {i} = {sol} \n");
                }
            }
            else
            {
                Console.Write("EL Numero Ingresado debe ser mayor a 0");
            }
        }
    }
}