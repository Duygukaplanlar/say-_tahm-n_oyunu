using System;

class Program
{
    static void Main()
    {
        Random rnd = new Random();
        bool tekrarOyna = true;

        while (tekrarOyna)
        {
            int tutulanSayi = rnd.Next(1, 101);
            int tahmin = 0;
            int denemeSayisi = 0;
            int maxDeneme = 10;

            Console.WriteLine("1 ile 100 arasında bir sayı tuttum!");

            while (tahmin != tutulanSayi && denemeSayisi < maxDeneme)
            {
                Console.Write("Tahmininiz: ");
                tahmin = Convert.ToInt32(Console.ReadLine());
                denemeSayisi++;

                if (tahmin < tutulanSayi)
                {
                    Console.WriteLine("Daha büyük");
                }
                else if (tahmin > tutulanSayi)
                {
                    Console.WriteLine("Daha küçük");
                }
                else
                {
                    Console.WriteLine($"Tebrikler! {denemeSayisi} denemede bildiniz.");
                }
            }

            if (tahmin != tutulanSayi)
            {
                Console.WriteLine($"Maalesef bilemediniz. Doğru sayı: {tutulanSayi}");
            }

            Console.Write("Tekrar oynamak ister misiniz? (E/H): ");
            string cevap = Console.ReadLine().ToLower();

            if (cevap != "e")
            {
                tekrarOyna = false;
            }

            Console.Clear();
        }
    }
}