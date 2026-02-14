namespace tema_csharp
{
    public class Polenizator
    {
        public string denumire;
        public string culoare;

        public Polenizator()
        {
            denumire = "Albina";
        }

        public Polenizator(string _denumire, string _culoare)
        {
            denumire = _denumire;
            culoare = _culoare;
        }

        public void polenizeaza()
        {
            Console.WriteLine("Bzz Bzz Sunt " + denumire + " si polenizez Bzz Bzz");
        }
    };


}
