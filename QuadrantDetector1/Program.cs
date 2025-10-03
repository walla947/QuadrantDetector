using System;

namespace MyApp {
    internal class Program {
        static void Main(string[] args) {


            Console.WriteLine("Digite o valor de X e Y respectivamente, usando a barra de espaço entre cada um.");

            String[] valores = Console.ReadLine().Split(' ');
            int x = int.Parse(valores[0]);
            int y = int.Parse(valores[1]);

            while (x != 0 && y != 0) {
                if (x > 0 && y > 0) {
                    Console.WriteLine("Primeiro quadrante");
                }

                else if (x < 0 && y > 0) {
                    Console.WriteLine("Segundo quadrante");
                }
                else if (x < 0 && y < 0) {
                    Console.WriteLine("Terceiro quadrante");
                }
                else {
                    Console.WriteLine("Quarto Quadrante");

                }
                Console.WriteLine("Digite novamente os valores de X e Y:");
                valores = Console.ReadLine().Split(' ');
                x = int.Parse(valores[0]);
                y = int.Parse(valores[1]);

            }
        }
    }
}