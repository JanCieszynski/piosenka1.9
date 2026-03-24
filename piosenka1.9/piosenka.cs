using System;

class Piosenka
{
	public string Tytul;
	public string Wykonawca;
	public string Album;
	public int Rok_wydania;
	public string Gatunek;
	public double Czas_trwania; 
	private int Ocena;
	public Piosenka(string tytul, string wykonawca, string album, int rok_wydania, string gatunek, double czas_trwania)
	{
		this.Tytul = tytul;
		this.Wykonawca = wykonawca;
		this.Album = album;
		this.Rok_wydania = rok_wydania;
		this.Gatunek = gatunek;
		this.Czas_trwania = czas_trwania;
		Ocena = 0;
	}

	public void Odtworz()
	{
		Console.WriteLine("Odtwarzana piosenka: " + Tytul + " + " + Wykonawca);
	}

	public void DodajDoPlaylisty()
	{
		Console.WriteLine("Utwór '" + Tytul + "' zostal dodany do playlisty");
	}

	public void Ocen(int opinia)
	{
		Ocena = opinia;
		Console.WriteLine("Piosenka zostala oceniona na: " + Ocena + " gwiazdek");
	}

	public void PodzielSie()
	{
		Console.WriteLine("Udostepniono utwór");
	}
}