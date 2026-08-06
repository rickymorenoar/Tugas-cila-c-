using System;

namespace MyApp
{
    class mencuciPiring
    {
        static void Main(string[] args)
        {
            bool piringBersih = true;

            Console.WriteLine("Langkah Cuci Piring");
            Console.WriteLine("1. Buang sampah pada tempatnya");
            Console.WriteLine("2. gosok piring dengan spons dan spons");
            Console.WriteLine("3. Bilas dengan air mengalir");

            if(piringBersih)
            {
                Console.WriteLine("4. Piring bersih tiriskan di rak piring");
            } else
            {
                Console.WriteLine("4. Piring kotor, gosok dan bilas lagi");
            }

            Console.WriteLine("Selesai");
        }        
    }
}