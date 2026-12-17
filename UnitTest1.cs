using NUnit.Framework;
using Lab1;

namespace Lab1Tests
{
    // 1) Сортировка
    [TestFixture]
    public class SortTest
    {
        // Тест 1: обычный массив
        [Test]
        public void sort1()
        {
            int[] input = {34, 2, 1004, 67, 68, -9};
            int[] res = F.sort(input);
            Assert.That(res, Is.EqualTo(new[] {-9, 2, 34, 67, 68, 1004}));
        }

        // Тест 2: уже отсортированный
        [Test]
        public void sort2()
        {
            int[] input = {2, 4, 67, 100, 103};
            int[] res = F.sort(input);
            Assert.That(res, Is.EqualTo(new[] {2, 4, 67, 100, 103}));
        }

        // Тест 3: Null
        [Test]
        public void sort3()
        {
            int[] input = null;
            int[] res = F.sort(input);
            Assert.That(res, Is.Null);
        }

        // Тест 4: пустой массив
        [Test]
        public void sort4()
        {
            int[] input = { };
            int[] res = F.sort(input);
            Assert.That(res, Is.Empty);
        }
    }

    // 2) Палиндром
    [TestFixture]
    public class PalindromTest
    {
        // Тест 1: обычный палиндром
        [Test]
        public void palindrom1()
        {
            bool res = F.palindrom("шалаш");
            Assert.That(res, Is.True);
        }

        // Тест 2: не палиндром
        [Test]
        public void palindrom2()
        {
            bool res = F.palindrom("приветик");
            Assert.That(res, Is.False);
        }

        // Тест 3: один символ
        [Test]
        public void palindrom3()
        {
            bool res = F.palindrom("Г");
            Assert.That(res, Is.True);
        }

        // Тест 4: пустая строка
        [Test]
        public void palindrom4()
        {
            bool res = F.palindrom("");
            Assert.That(res, Is.True);
        }
    }

    // 3) Факториал
    [TestFixture]
    public class FactorialTest
    {
        // Тест 1: обычное значение
        [Test]
        public void factorial1()
        {
            long res = F.factorial(10);
            Assert.That(res, Is.EqualTo(3_628_800));
        }

        // Тест 2: 0! = 1
        [Test]
        public void factorial2()
        {
            long res = F.factorial(0);
            Assert.That(res, Is.EqualTo(1));
        }
        
        // Тест 3: -2! = -1 
        [Test]
        public void factorial3()
        {
            long res = F.factorial(-2);
            Assert.That(res, Is.EqualTo(-1));
        }

        // Тест 4: ОГРОМНОЕ ЧИСЛО 
        [Test]
        public void factorial4()
        {
            long res = F.factorial(20);
            Assert.That(res, Is.EqualTo(2_432_902_008_176_640_000));
        }
    }

    // 4) Фибоначчи
    [TestFixture]
    public class FibonahiTest
    {
        //Тест 1: обычное значение
        [Test]
        public void fibonahi1()
        {
            ulong res = F.fibonahi(10);
            Assert.That(res, Is.EqualTo(55));
        }

        // Тест 2: F(1) = 1
        [Test]
        public void fibonahi2()
        {
            ulong res = F.fibonahi(1);
            Assert.That(res, Is.EqualTo(1));
        }

        // Тест 3: F(0) = 0
        [Test]
        public void fibonahi3()
        {
            ulong res = F.fibonahi(0);
            Assert.That(res, Is.EqualTo(0));
        }

        // Тест 4: ОГРОМНОЕ ЧИСЛО
        [Test]
        public void fibonahi4()
        {
            ulong res = F.fibonahi(67);
            Assert.That(res, Is.EqualTo(44_945_570_212_853));
        }
    }

    // 5) Поиск подстроки
    [TestFixture]
    public class PodstrokiTest
    {
        // Тест 1: найдено
        [Test]
        public void podstroki1()
        {
            int res = F.podstroki("я тебя могну", " могну");
            Assert.That(res, Is.EqualTo(6));
        }

        // Тест 2: ничего
        [Test]
        public void podstroki2()
        {
            int res = F.podstroki(null, null);
            Assert.That(res, Is.EqualTo(-1));
        }

        // Тест 3: не найдено
        [Test]
        public void podstroki3()
        {
            int res = F.podstroki("w W w W w", "абвгд");
            Assert.That(res, Is.EqualTo(-1));
        }

        // Тест 4: пустая позиция
        [Test]
        public void podstroki4()
        {
            int res = F.podstroki("abcde", "");
            Assert.That(res, Is.EqualTo(0));
        }

        // Тест 5: позиция больше
        [Test]
        public void podstroki5()
        {
            int res = F.podstroki("aбв", "абвгд");
            Assert.That(res, Is.EqualTo(-1));
        }
    }

    // 6) Простое число
    [TestFixture]
    public class ProstTest
    {
        // Тест 1: обычное простое число
        [Test]
        public void prost1()
        {
            bool res = F.prost(11);
            Assert.That(res, Is.True);
        }

        // Тест 2: не простое число
        [Test]
        public void prost2()
        {
            bool res = F.prost(52);
            Assert.That(res, Is.False);
        }

        // Тест 3: 2 
        [Test]
        public void prost3()
        {
            bool res = F.prost(2);
            Assert.That(res, Is.True);
        }

        // Тест 4: 1 — не простое
        [Test]
        public void prost4()
        {
            bool res = F.prost(1);
            Assert.That(res, Is.False);
        }

        // Тест 5: отрицательное
        [Test]
        public void prost5()
        {
            bool res = F.prost(-30);
            Assert.That(res, Is.False);
        }
    }

    // 7) 32-битное число в обратном порядке
    [TestFixture]
    public class ReverseTest
    {
        // Тест 1: положительное
        [Test]
        public void reverse1()
        {
            int res = F.reverse(123);
            Assert.That(res, Is.EqualTo(321));
        }

        // Тест 2: отрицательное и ноль на конце
        [Test]
        public void reverse2()
        {
            int res = F.reverse(-120);
            Assert.That(res, Is.EqualTo(-21));
        }

        // Тест 3: ноль
        [Test]
        public void reverse3()
        {
            int res = F.reverse(0);
            Assert.That(res, Is.EqualTo(0));
        }

        // Тест 4: переполнение
        [Test]
        public void reverse4()
        {
            int res = F.reverse(1534236469);
            Assert.That(res, Is.EqualTo(0));
        }
    }

    // 8) Римское число
    [TestFixture]
    public class RimTest
    {
        // Тест 1: обычное число
        [Test]
        public void rim1()
        {
            string res = F.rim(58);
            Assert.That(res, Is.EqualTo("LVIII"));
        }

        // Тест 2: большое число
        [Test]
        public void rim2()
        {
            string res = F.rim(3876);
            Assert.That(res, Is.EqualTo("MMMDCCCLXXVI"));
        }

        // Тест 3: 0
        [Test]
        public void rim3()
        {
            string res = F.rim(0);
            Assert.That(res, Is.EqualTo(""));
        }

        // Тест 4: слишком большое число
        [Test]
        public void rim4()
        {
            string res = F.rim(5052);
            Assert.That(res, Is.EqualTo(""));
        }
    }
}