namespace _20250821_TypesDemo
{
    internal class Program
    {
        const double EPS = 0.0001;

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region ---===   double / float / long demo   ===---

            {
                double a = 0.1;
                double b = 0.09;

                if (a == b)
                {
                    Console.WriteLine(":)");
                }
                else
                {
                    Console.WriteLine(":(");
                }

                if (Math.Abs(a - b) < EPS)
                {
                    Console.WriteLine(":)");
                }
                else
                {
                    Console.WriteLine(":(");
                }

            }

            Console.ForegroundColor = ConsoleColor.Yellow;

            {
                double a = 0.1;
                double b = 0.09999;

                if (a == b)
                {
                    Console.WriteLine(":)");
                }
                else
                {
                    Console.WriteLine(":(");
                }

                if (Math.Abs(a - b) < EPS)
                {
                    Console.WriteLine(":)");
                }
                else
                {
                    Console.WriteLine(":(");
                }

            }

            //    4bytes  <=   8bytes
            //float f1 = 9.1;
            float f1 = 9.1f;

            // 8bytes  <=  4bytes
            long k = 124;

            long k2 = 124L;
            //long k3 = 124l;    // :(

            int a1 = 10;
            int b1 = 3;

            //float res1  = (float)a1 / b1;
            //float res1 = a1 / (float)b1;
            float res1 = 1.0f * a1 / b1;

            Console.WriteLine("res1: {0}", res1);
            Console.WriteLine($"res1: {res1}");

            #endregion

            int a2 = 12;

            int b2 = 32;

            Console.Write("x? : ");
            int x = int.Parse(Console.ReadLine());

            bool flagXMoreThanA2 = x > a2;

            // bool f34 = 0;

            Console.WriteLine($"flagXMoreThanA2: {flagXMoreThanA2}");

            //bool flagXInFromA2ToB2  = x > a2 && x < b2;
            bool flagXInFromA2ToB2 = (x > a2) && (x < b2);

            Console.WriteLine($"{x} in ({a2},{b2}): {flagXInFromA2ToB2}");

            bool flagXNotInFromA2ToB2 = (x < a2) || (x > b2);

            Console.WriteLine($"{x} not in ({a2},{b2}): {flagXNotInFromA2ToB2}");
        }
    }
}
