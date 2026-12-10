using System;
namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sesion 25: Introducción a la recursividad
            int producto = 1;
            // Inicializacion
            int i =4;
            while (i>=1) // Expresion
            {
                producto *= i ;
                i -=1;            
            }
            Console.WriteLine($"Factorial: {producto}");
            // Recursividad: Cualidad de recursivo.
            //Recursivo: [Algo] que se contiene a sí mismo un número indefinido de veces.
            // Función recursiva: Función que se contiene a si misma.
            // Sintaxis: Función recursiva
            /*
            tipo_dato_devuelto identificados_función(parámetros)
            {
                Caso base
                Caso recursivo
            */
            // Ejemplo 1: Función Recursiva
            int factorial(int n)
            {
                if(n == 1)
                {
                    return 1;
                }
                else
                {
                    return n*factorial(n-1);
                }
            }
            Console.WriteLine($"factorial: {factorial(5)}");

            int Función(int a, int b)
            {
                if (b==0)
                {
                    return 1;
                }
                else
                {
                    return a*Función(a, b-1);
                }
            }
            Console.WriteLine($"Devolución: {Función(3,4)}");

            /*
            Evaluaciones       Invocaciones        Devoluciones
            3*27=81            potencia(3, 4)      3 * potencia(3, 3)
            3*9=27             potencia(3, 3)      3 * potencia(3, 2)
            3*3=9              potencia(3, 2)      3 * potencia(3, 1)
            3*1=3              potencia(3, 1)      3 * potencia(3, 0)
            1                  potencia(3, 0)      1
            
            Evaluaciones       Invocaciones        Devoluciones
            5*24=120           Factorial(5)        5 * Factorial(4)
            4*6=24             Factorial(4)        4 * Factorial(3)
            3*2=6              Factorial(3)        3 * Factorial(2)
            2*1=2              Factorial(2)        2 * Factorial(1)
            1*1=1              Factorial(1)        1 * Factorial(0)
            1                  Factorial(0)        1
            */

            // Sesión 26: Funciones recursivas
            // Oscar Noé Fuentes Rabago 331-11
            int m = 8;
            // Definición
            int FunciónR(int m, int i)
            {
                // Bloque de instrucciones
                if (i == 1) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FunciónR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FunciónR(m, i - 1);
                    }
                }
            }
            // Invocación e impresión
            Console.WriteLine($"Devolución: {FunciónR(m, m)}");

            /*
            Invocaciones        Devoluciones          Evaluaciónes
            FunciónR(8, 8)      1 + FunciónR(8, 7)    1 + 3 = 4
            FunciónR(8, 7)      0 + FunciónR(8, 6)    0 + 3 = 3
            FunciónR(8, 6)      0 + FunciónR(8, 5)    0 + 3 = 3
            FunciónR(8, 5)      0 + FunciónR(8, 4)    0 + 3 = 3
            FunciónR(8, 4)      1 + FunciónR(8, 3)    1 + 2 = 3
            FunciónR(8, 3)      0 + FunciónR(8, 2)    0 + 2 = 2
            FunciónR(8, 2)      1 + FunciónR(8, 1)    1 + 1 = 2
            FunciónR(8, 1)      1 
           ¿
            */

            // Sesion 27: Escribir las invocaciones, devoluciones y Evaluaciones para obtener la devolución impresa.
            int a = 8, b = 9;
            int FunciónS(int a, int b)
            {
                if (a == 0 && b == 0)
                {
                    return 0;
                }
                else
                {
                    if (a > 0)
                    {
                        return a + FunciónS(a - 1, b);
                    }
                    else
                    {
                        return b + FunciónS(a, b - 1);
                    }
                }
            }
            Console.WriteLine($"Devolución: {FunciónS(a,b)}");

            /*
            Invocaciones          Devoluciones          Evaluaciones
            FunciónS(8, 9)        8 + FunciónS(7, 9)    8 + 73 = 81   
            FunciónS(7, 9)        7 + FunciónS(6, 9)    7 + 66 = 73
            FunciónS(6, 9)        6 + FunciónS(5, 9)    6 + 60 = 66
            FunciónS(5, 9)        5 + FunciónS(4, 9)    5 + 55 = 60
            FunciónS(4, 9)        4 + FunciónS(3, 9)    4 + 51 = 55
            FunciónS(3, 9)        3 + FunciónS(2, 9)    3 + 48 = 51
            FunciónS(2, 9)        2 + FunciónS(1, 9)    2 + 46 = 48
            FunciónS(1, 9)        1 + FunciónS(0, 9)    1 + 45 = 46
            FunciónS(0, 9)        9 + FunciónS(0, 8)    9 + 36 = 45
            FunciónS(0, 8)        8 + FunciónS(0, 7)    8 + 28 = 36
            FunciónS(0, 7)        7 + FunciónS(0, 6)    7 + 21 = 28
            FunciónS(0, 6)        6 + FunciónS(0, 5)    6 + 15 = 21
            FunciónS(0, 5)        5 + FunciónS(0, 4)    5 + 10 = 15
            FunciónS(0, 4)        4 + FunciónS(0, 3)    4 + 6 = 10
            FunciónS(0, 3)        3 + FunciónS(0, 2)    3 + 3 = 6
            FunciónS(0, 2)        2 + FunciónS(0, 1)    2 + 1 = 3
            FunciónS(0, 1)        1 + FunciónS(0, 0)    0 + 1 = 1
            FunciónS(0, 0)        0                     0    
            */
           /*
           1 + 3 = 4          FunciónR(8, 8)      1 + FunciónR(8, 7)
           0 + 3 = 3          FunciónR(8, 7)      0 + FunciónR(8, 6)
           0 + 3 = 3          FunciónR(8, 6)      0 + FunciónR(8, 5)
           0 + 3 = 3          FunciónR(8, 5)      0 + FunciónR(8, 4)
           1 + 2 = 3          FunciónR(8, 4)      1 + FunciónR(8, 3)
           0 + 2 = 2          FunciónR(8, 3)      0 + FunciónR(8, 2)
           1 + 1 = 2          FunciónR(8, 2)      1 + FunciónR(8, 1)
           1                  FunciónR(8, 1)

           tipo_dato_devuelto identificador_funcioon(parametros)
           {
             caso base
             caso recursivo
           }
           */    

           int NumeroPerfecto(int n, int p)
            {
                if (n-1 == 1)
                {
                    return n - 1;
                }
                else
                {
                    if (p% (n-1) == 0)
                    {
                        return (n-1) + NumeroPerfecto(n-1, p);
                    }
                    else
                    {
                        return (n - n) + NumeroPerfecto(n - 1, p);
                    }
                }
            }
            Console.WriteLine($"NúmeroPerfecto: {NumeroPerfecto(28, 28)}");

            /*   Oscar Noé Fuentes Rabago 331-11
            Invocaciónes                    Devoluciónes                    Evaluaciónes
            NumeroPerfecto(28, 28)          0 + NumeroPerfecto(27, 28)      0 + 28 = 28
            NumeroPerfecto(27, 28)          0 + NumeroPerfecto(26, 28)      0 + 28 = 28
            NumeroPerfecto(26, 28)          0 + NumeroPerfecto(25, 28)      0 + 28 = 28
            NumeroPerfecto(25, 28)          0 + NumeroPerfecto(24, 28)      0 + 28 = 28
            NumeroPerfecto(24, 28)          0 + NumeroPerfecto(23, 28)      0 + 28 = 28
            NumeroPerfecto(23, 28)          0 + NumeroPerfecto(22, 28)      0 + 28 = 28
            NumeroPerfecto(22, 28)          0 + NumeroPerfecto(21, 28)      0 + 28 = 28
            NumeroPerfecto(21, 28)          0 + NumeroPerfecto(20, 28)      0 + 28 = 28
            NumeroPerfecto(20, 28)          0 + NumeroPerfecto(19, 28)      0 + 28 = 28
            NumeroPerfecto(19, 28)          0 + NumeroPerfecto(18, 28)      0 + 28 = 28
            NumeroPerfecto(18, 28)          0 + NumeroPerfecto(17, 28)      0 + 28 = 28
            NumeroPerfecto(17, 28)          0 + NumeroPerfecto(16, 28)      0 + 28 = 28
            NumeroPerfecto(16, 28)          0 + NumeroPerfecto(15, 28)      0 + 28 = 28
            NumeroPerfecto(15, 28)          14 + NumeroPerfecto(14, 28)     14 + 14 = 28
            NumeroPerfecto(14, 28)          0 + NumeroPerfecto(13, 28)      0 + 14 = 14
            NumeroPerfecto(13, 28)          0 + NumeroPerfecto(12, 28)      0 + 14 = 14 
            NumeroPerfecto(12, 28)          0 + NumeroPerfecto(11, 28)      0 + 14 = 14
            NumeroPerfecto(11, 28)          0 + NumeroPerfecto(10, 28)      0 + 14 = 14
            NumeroPerfecto(10, 28)          0 + NumeroPerfecto(9, 28)       0 + 14 = 14
            NumeroPerfecto(9, 28)           0 + NumeroPerfecto(8, 28)       0 + 14 = 14
            NumeroPerfecto(8, 28)           7 + NumeroPerfecto(7, 28)       7 + 7 = 14
            NumeroPerfecto(7, 28)           0 + NumeroPerfecto(6, 28)       0 + 7 = 7
            NumeroPerfecto(6, 28)           0 + NumeroPerfecto(5, 28)       0 + 7 = 7
            NumeroPerfecto(5, 28)           4 + NumeroPerfecto(4, 28)       4 + 3 = 7
            NumeroPerfecto(4, 28)           0 + NumeroPerfecto(3, 28)       0 + 3 = 3
            NumeroPerfecto(3, 28)           2 + NumeroPerfecto(2, 28)       2 + 1 = 3
            NumeroPerfecto(2, 28)           1                               1 
            */
        }
    }
}