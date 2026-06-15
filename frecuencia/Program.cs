using System;

class program
{
    static void Main()
    {
        Console.Write("Ingrese la cantidad de numeros: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] num = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("Numero " + (1 + i) + ": ");
            num[i] = Convert.ToInt32(Console.ReadLine());
        }

        for (int i = 0; i < n; i++)
        {
            int cont = 0;

            for (int w = 0; w < n; w++)
            {
                if (num[i] == num[w])
                {
                    cont++;
                }
            }

            Console.WriteLine(num[i] + " Aparece " + cont + " veces");
        }
    }
}