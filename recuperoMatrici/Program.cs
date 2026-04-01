using System.Numerics;
using System.Reflection.Metadata.Ecma335;

namespace recuperoMatrici
  {
      internal class Program
      {
            static bool verifica(int[,] M)
            {
                for (int i = 0; i < M.GetLength(0) - 1; i++)
                {
                    for (int j = 0; j < M.GetLength(1) - 1; j++)
                    {
                        if (M[i, j] != M[i + 1, j])
                        {
                            return false;
                        }
                    }
                }

                return true;
            }

           static int lettere(char[,] M2, char lettera)
           {
              int c = 0;

              for (int i = 0;i < M2.GetLength(0); i++)
              {
                 for (int j = 0; j < M2.GetLength(1); j++)
                 {
                    if (M2[i,j] == lettera)
                    {
                        c++;
                    }
                 }
              }
            return c;
           }

           static string posizione(int[,] M, int x, int y)
        {
            int x1 = 0, y1 = 0;

            for (int i = 0; i < M.GetLength(0); i++)
            {
                for (int j = 0; j < M.GetLength(1); j++)
                {
                    if (M[i,j] == 1)
                    {
                        x1 = i;
                        y1 = j;
                    }

                    if (y1 > y)
                    {
                        return "destra";
                    }

                    else if (y1 < y)
                    {
                        return "sinistra";
                    }

                    else if (y1 == y && x1 != x)
                    {
                        return "stessa";
                    }

                    else if (y1 == y && x1 == x)
                    {
                        return "trovato";
                    }
                }
            }
            return "";
        }

            static void Main(string[] args)
            {
                int[,] M = { { 0, 0, 1, 1, 1 }, { 0, 0, 1, 1, 1 }, { 0, 0, 1, 1, 1 }, { 0, 0, 1, 1, 1 }, { 0, 0, 1, 1, 1 } };
               

                for (int i = 0; i < M.GetLength(0); i++)
                {
                    Console.WriteLine();
                    for (int j = 0; j < M.GetLength(1); j++)
                    {
                        Console.Write(M[i, j]);
                    }
                }

                if (verifica(M) == true)
                {
                    Console.WriteLine("\nmatrice tutta uguale");
                }

                else
                {
                    Console.WriteLine("\nmetrice diversa");
                }

                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();

                char[,] M2 = { {'G','A','L','E','G'}, {'R','G','K','N','O'}, {'M','E','L','E','S'}, {'C','G','N','I','S'} };
                char lettera;
                
            for (int i = 0; i < M2.GetLength(0); i++)
            {
                Console.WriteLine();
                for (int j = 0; j < M2.GetLength(1); j++)
                {
                    Console.Write(M[i, j]);
                }
            }
            Console.WriteLine("\n\ndimmi una lettera");
            lettera = Convert.ToChar(Console.ReadLine());

            int es3 = 0;

            es3 = lettere(M2, lettera);
            Console.WriteLine(es3);

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            int[,] M3 = { { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 1, 0 }, { 0, 0, 0, 0 } };

            for (int i = 0; i < M3.GetLength(0); i++)
            {
                Console.WriteLine();
                for (int j = 0; j < M3.GetLength(1); j++)
                {
                    Console.Write(M3[i, j]);
                }
            }
            Console.WriteLine("\n\ncoordinate x");
            int x = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("coordinate y");
            int y = Convert.ToInt32(Console.ReadLine());

            string es4;
            es4 = posizione(M3, x, y);
            Console.WriteLine(es4);

        }
      }
  }
    
