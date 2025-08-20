using System;
using System.Globalization;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n= int.Parse(Console.ReadLine());
            double[,] Matriz = new double[n, n];
            double Soma = 0;
            for (int i = 0; i < n; i++){
                string[] s = Console.ReadLine().Split(' ');
                for (int j = 0; j < n; j++)
                {
                    Matriz[i, j] = double.Parse(s[j], CultureInfo.InvariantCulture);
                }
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (Matriz[i,j] >= 0) { 
                    Soma = Soma +Matriz[i, j];
                    }
                }
            }
            Console.WriteLine("Soma dos Positivos:" + Soma.ToString("F1"));

            int L= int.Parse(Console.ReadLine());
            Console.Write("LINHA ESCOLHIDA ");
            for (int j = 0; j < n; j++)
            {
                 Console.Write(Matriz[L, j].ToString("F1")+" ");
            }
            Console.WriteLine();

            int C = int.Parse(Console.ReadLine());
            Console.Write("COLUNA ESCOLHIDA: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(Matriz[i, C].ToString("F1") + " ");
            }
            Console.WriteLine();
            Console.Write("Diagonal Principal: ");
            for (int i = 0;i < n; i++)
            {
                Console.Write(Matriz[i, i].ToString("F1") + " ");

            }
            Console.WriteLine();
            for (int i = 0;i<n ; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (Matriz[i, j] < 0)
                    {
                        Matriz[i, j] = Matriz[i, j] * Matriz[i, j];
                    }
                }
            }
            Console.WriteLine("MATRIZ ALTERADA:");


            for (int i = 0; i < n; i++){
                for (int j = 0; j < n; j++)
                {
                    Console.Write(Matriz[i, j].ToString("F1") + " ");
                }
                Console.WriteLine();
            }
        }
    }
}