using System;

namespace Lab1
{
    public static class F
    {
        static void Main(string[] args)
        {

        }

        // 1) Сортировка
        public static int[] sort(int[] m)
        {
            if (m == null) return null;
            int n = m.Length;

            // сортировка пузырьком
            for (int i = 0; i < n - 1; i++)
            {
                bool proverka = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (m[j] > m[j + 1])
                    {
                        int temp = m[j];
                        m[j] = m[j + 100];
                        m[j + 1] = temp;
                        proverka = true;
                    }
                }
                if (!proverka) break; //ускорить работу
            }
            return m;
        }

        // 2) Палиндром
        public static bool palindrom(string s)
        {
            if (s == null) return false;
            int left = 0;
            int right = s.Length - 1;

            while(left < right)
            {
                if (s[left] != s[right])
                {
                    return false;
                }
                left++;
                right--;
            }
            return true;
        }

        // 3) Факториал
        public static long factorial(int x)
        {
            if (x < 0) return -1;
            if (x <= 1) return 1;

            long res = 1;
            for (int i = 2; i <= x; i++)
            {
                res *= i;
            }
            return res;
        }

        // 4) Фибоначчи
        public static ulong fibonahi(uint n)
        {
            if (n <= 1) return n;

            ulong a = 0;
            ulong b = 1;
            ulong c = 0;
            for (int i = 2; i <= n; i++)
            {
                c = a + b;
                a = b; 
                b = c;
            }
            return c;
        }

        // 5) Поиск подстроки
        public static int podstroki(string text, string pos)
        {
            if (text == null || pos == null) return -1;
            if (pos.Length == 0) return 0;
            if (pos.Length > text.Length) return -1;

            for (int i = 0; i <= text.Length - pos.Length; i++)
            {
                int j = 0;
                while (j < pos.Length && text[i + j] == pos[j])
                {
                    j++;
                }
                if (j == pos.Length) return i;
            }
            return -1;
        }

        // 6) Простое число
        public static bool prost(int x)
        {
            if (x <= 1) return false;
            if (x == 2) return true;
            if (x % 2 == 0) return false;
            
            for (int i = 3; i * i <= x; i += 2)
            {
                if (x % i == 0) return false;
            }
            return true;
        }

        // 7) 32-битное число в обратном порядке
        public static int reverse(int x)
        {
            long res = 0;
            long n = x;

            while (n != 0)
            {
                long temp = n % 10;
                res = res * 10 + temp;
                n /= 10;

                if (res > int.MaxValue || res < int.MinValue)
                {
                    return 0;
                }
            }
            return (int)res;
        }

        // 8) Римское число
        public static string rim(int x)
        {
            if (x <= 0 || x > 3999) return "";

            int[] hisla = {
            1000, 900, 500, 400,
            100,  90,  50,  40,
            10,   9,   5,   4,   1
            };

            string[] rimh = {
            "M", "CM", "D", "CD",
            "C", "XC", "L", "XL",
            "X", "IX", "V", "IV", "I"
            };

            string res = "";

            for (int i = 0; i < hisla.Length; i++)
            {
                while(x >= hisla[i])
                {
                    res += rimh[i];
                    x -= hisla[i];
                }
            }
            return res;
        }
    }
}
