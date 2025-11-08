// Ders Saatine göre ortalama hesaplama
using System;

public class Ortalama {

    public static void Main(string[] args)
    {
    
        
        Console.WriteLine("*********ORTALAMA HESAPLA*********");
        Console.WriteLine("1.Sinav notu giriniz");
        int birincinot = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Girdiginiz notun ders saatini giriniz");
        int ilkderssaati = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("2.Sinav notu giriniz");
        int ikincinot = Convert.ToInt32(Console.ReadLine());
         Console.WriteLine("2.notun ders saatini giriniz");
        int ikinciderssaati = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("3.Sinav notunuzu giriniz");
        int ucuncunot = Convert.ToInt32(Console.ReadLine());
         Console.WriteLine("Simdi ders saatini giriniz");
        int ucuncuderssaati = Convert.ToInt32(Console.ReadLine());
        
        
        
        
        
        int birincisonuc = birincinot*ilkderssaati;
        int ikincisonuc = ikincinot*ikinciderssaati;
        int ucuncusonuc = ucuncunot*ucuncuderssaati;
        
        int derssaatitoplam = ilkderssaati+ikinciderssaati+ucuncuderssaati;
        int notlartoplam = birincisonuc+ikincisonuc+ucuncusonuc;
        
        Console.WriteLine("Ortalamaniz hesaplandi:");
        Console.WriteLine(notlartoplam/derssaatitoplam);
        Console.WriteLine("***********ISLEM BASARIYLA TAMAMLANDI**************");
    }
}