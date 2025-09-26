using System;

public interface IIslemler
{
    void ParaYatir(decimal miktar);
    void ParaCek(decimal miktar);
}

public class BankaHesabi : IIslemler
{
    public string HesapSahibi { get; set; }
    public decimal Bakiye { get; private set; }

    public BankaHesabi(string sahip, decimal bakiye)
    {
        HesapSahibi = sahip;
        Bakiye = bakiye;
    }

    public void ParaYatir(decimal miktar)
    {
        Bakiye += miktar;
        Console.WriteLine($"{miktar}₺ yatırıldı. Güncel bakiye: {Bakiye}₺");
    }

    public void ParaCek(decimal miktar)
    {
        if (miktar > Bakiye)
            Console.WriteLine("Yetersiz bakiye!");
        else
        {
            Bakiye -= miktar;
            Console.WriteLine($"{miktar}₺ çekildi. Güncel bakiye: {Bakiye}₺");
        }
    }
}

class Program
{
    static void Main()
    {
        BankaHesabi hesap = new BankaHesabi("Yakup", 1000);
        hesap.ParaYatir(500);
        hesap.ParaCek(300);
        hesap.ParaCek(1500);
    }
}
