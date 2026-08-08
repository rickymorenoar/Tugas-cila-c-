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

            if (piringBersih)
            {
                Console.WriteLine("4. Piring bersih tiriskan di rak piring");
            }
            else
            {
                Console.WriteLine("4. Piring kotor, gosok dan bilas lagi");
            }

            Console.WriteLine("Selesai");

            Console.WriteLine("------------------------------");

            langkahMakan prosesMakan = new langkahMakan();
            prosesMakan.LangkahMakan();
        }
    }
}
    class langkahMakan
    {
    public void LangkahMakan()
    {
        bool nasiCukup = true;
        bool makananHabis = true;
        Console.WriteLine("1.Ambil piring");
        Console.WriteLine("2.Ambil nasi dan lauk");

        if (nasiCukup)
        {
            Console.WriteLine("3. Duduk di meja makan");
        }
        else
        {
            Console.WriteLine("3. Ambil nasi lagi");
            Console.WriteLine("4. Makan dengan lahap");
        }

        if (makananHabis)
        {
            Console.WriteLine("5. Selesai, cuci piring");
        }
        else
        {
            Console.WriteLine("5.Makan sampai habis");
        }

        Console.WriteLine("------------------------------");

        langkahBerangkatSekolah prosesBerangkat = new langkahBerangkatSekolah();
        prosesBerangkat.LangkahBerangkatSekolah();
    }
}

class langkahBerangkatSekolah
{
    public void LangkahBerangkatSekolah()
    {
        bool sudahSampai = true;
        Console.WriteLine("1. Mandi dan pakai seragam");
        Console.WriteLine("2. Sarapan di meja makan");
        Console.WriteLine("3. Berangkat sekolah");
        Console.WriteLine("4.Perjalanan sekolah");

        if (sudahSampai)
        {
            Console.WriteLine("5. Sudah sampai, masuk sekolah");
        }
        else
        {
            Console.WriteLine("5. Belum sampai, lanjutkan perjalanan");
        }
            Console.WriteLine("6. Masuk kelas, selesai!");

            Console.WriteLine("------------------------------");

        BelanjaDiToko prosesBelanja = new BelanjaDiToko();
        prosesBelanja.LangkahBelanja();
        }
    }

class BelanjaDiToko
{
    public void LangkahBelanja()
    {
        int uang = 50000;
        int totalBelanja = 35000;
        Console.WriteLine("1. Ambil keranjang belanja");
        Console.WriteLine("2. Pilih barang yang akan dibeli");
        Console.WriteLine("3. Bayar di kasir");
       
        if (uang >= totalBelanja)
        {
            int kembalian = uang - totalBelanja;
            Console.WriteLine("4. Uang cukup, pembayaran berhasil!");
            Console.WriteLine("5. Kembalian: Rp." + kembalian);
        }
        else
        {
            Console.WriteLine("4. Uang tidak cukup, kurangi jumlah belanja");
        }
        Console.WriteLine("5. Selesai, pulang ke rumah");

        Console.WriteLine("------------------------------");

        masakMieInstan prosesMasak = new masakMieInstan();
        prosesMasak.LangkahMasakMieInstan();
    }
}

class masakMieInstan
{
    public void LangkahMasakMieInstan()
    {
        bool sukaTopping = true;
        
        Console.WriteLine("1. Rebus air hingga mendidih");
        Console.WriteLine("2. Masukkan mie ke dalam air mendidih");
        Console.WriteLine("3. Tuang bumbu mie ke dalam piring");
        Console.WriteLine("4. Tuang mie ke dalam piring, lalu aduk");

        if (sukaTopping)
        {
            Console.WriteLine("5. Tambahkan telur dan cabai potong diatas mie");
        }
        else
        {
            Console.WriteLine("5. Mie siap disajikan tanpa topping");
        }
        Console.WriteLine("6. Selesai, mie siap disantap");
        Console.WriteLine("7. Selesai");

        Console.WriteLine("------------------------------");
    }
}