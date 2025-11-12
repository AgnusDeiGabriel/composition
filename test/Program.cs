using System;
class Kontbank
{
    public string Nimkont { get; private set; }
    public double Solde { get; private set; }
    public Kontbank(string nimkont, double solde)
    {
        Nimkont = nimkont;
        Solde = solde;
    }
    public void Depo(double kantite)
    {
        if (kantite > 0)
        {
            Solde += kantite;
            System.Console.WriteLine($"Ou depoze: ${kantite}, Solde ou kounya se: ${Solde} ");
        }
        else
        {
            System.Console.WriteLine("kantite dwe pozitif!");
        }
    }
    public void Retire(double kantite)
    {
        if (kantite > 0 && kantite <= Solde)
        {
            Solde -= kantite;
            System.Console.WriteLine($"Ou retire: ${kantite}, solde ou kounya se: ${Solde}");
        }
    }

}
class Id
{
    public string Nom { get; private set; }
    public string Prenom { get; private set; }
    public string Birth { get; private set; }
    public int Phone { get; private set; }
    public Id(string nom, string prenom, string birth, int phone)
    {
        Nom = nom;
        Prenom = prenom;
        Birth = birth;
        Phone = phone;
    }
    public void Montre_Id()
    {
        System.Console.WriteLine($"Nom: {Nom}");
        System.Console.WriteLine($"Prenom: {Prenom}");
        System.Console.WriteLine($"Brith: {Birth}");
        System.Console.WriteLine($"Phone: {Phone}");
    }
}
class Adresse
{
    public string Rue { get; private set; }
    public string Ville { get; private set; }
    public Adresse(string rue, string ville)
    {
        Rue = rue;
        Ville = ville;
    }
    public void Montre_Adresse()
    {
        System.Console.WriteLine($"Ville: {Ville}");
        System.Console.WriteLine($"Rue: {Rue}");
    }
}
class Kliyan
{
    public Kontbank Kont { get; private set; }
    public Id Idantite { get; private set; }
    public Adresse Adres { get; private set; }
    public Kliyan(Id idantite, Adresse adres, Kontbank kont)
    {
        Kont = kont;
        Idantite = idantite;
        Adres = adres;
    }
    public void Montre_Info()
    {
        System.Console.WriteLine($"Nom: {Idantite.Nom} Prenom: {Idantite.Prenom} Birth: {Idantite.Birth} Phone: {Idantite.Phone}" );
        System.Console.WriteLine($"Adresse: {Adres.Rue}, {Adres.Ville}");
        System.Console.WriteLine($"Nimewo kont: {Kont.Nimkont}");

    }
}
class Program
{
    static void Main()
    {
        Kontbank kont1 = new Kontbank("HT1234", 4000);
        Adresse ad1 = new Adresse("#2Rue pierre anselme", "Delmas");
        Id inf1 = new Id("Gabriel", "Agnus Dei Louis", "10/21/2002", 37737626);
        Kliyan k1 = new Kliyan(inf1, ad1, kont1);
        k1.Montre_Info();
        k1.Kont.Depo(2000);
    }
}