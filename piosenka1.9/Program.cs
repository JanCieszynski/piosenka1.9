class Program
{
	static void Main(string[] args)
	{
		Piosenka piosenka1 = new Piosenka("Helikopter nad blokiem","Sentino","Zabójstwo liryczne",2021,"Rap",3.35);
		piosenka1.Odtworz();
		piosenka1.DodajDoPlaylisty();
		piosenka1.Ocen(10);
		piosenka1.PodzielSie();
	}
}