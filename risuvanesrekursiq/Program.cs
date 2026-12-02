namespace risuvanesrekursiq
{
    internal class Program
    {
        static void DrawTriangle(int n)
        {
            if (n <= 0)
            {
                return;
            }
            Console.WriteLine(new string('*',n));
            DrawTriangle(n-1);
        }
        static void DrawTriangle2(int n)
        {
            if (n <= 0)
            {
                return;
            }
            DrawTriangle2(n - 1);
            Console.WriteLine(new string('*', n));
        }
        static int Suma(int n)
        {
            if (n < 10) return n;
            return n%10+Suma(n/10);
        }
        static int Pr(int n)
        {
            if (n < 10) return n;
            return n%10*Pr(n/10);
        }
        static int Count(int n)
        {
            if (n < 10) return 1;
            return 1+Count(n/10);
        }
        static bool ISFind(int n,int k)
        {
            if (n < 10) return n == k;
            if (n % 10 == k)
            {
                return true;
            }
            return ISFind(n / 10, k);
        }
        static void Main(string[] args)
        {
           //DrawTriangle(20);
           //DrawTriangle2(20);
            Console.WriteLine(Suma(12345));
            Console.WriteLine(Pr(12345));
            Console.WriteLine(Count(12345));
            Console.WriteLine(ISFind(12345,3));
            Console.WriteLine(ISFind(12345,0));
        }
    }
}
