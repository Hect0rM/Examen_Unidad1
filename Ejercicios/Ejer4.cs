using System.Dynamic;

namespace Examen_Unidad1.Ejercicios
{
    public class Ejer4
    {
        public string Nombre{get;set;}

        public decimal Precio {get;set;}

        public int Stock {get;set;}


        public string ObtenerInfo (string nombre, decimal precio, int stock)
        {
            Nombre = nombre;
            Precio = precio;
            Stock = stock;

            return $"{nombre} — Precio: L. {precio} — Stock: {stock} unidades";
        }

        public decimal CalcularValorInvetario (decimal precio, int stock)
        {
            
            Precio = precio;
            Stock = stock;

            decimal valor = precio*stock;

            return valor;
        }
        public void AplicarDescuento (decimal porcentaje, decimal valor)
        {

            decimal totaldes = valor;

        }
    }
}