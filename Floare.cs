namespace tema_csharp
{
    class Floare
    {
        private const string constructor_message = "Constructor cu nume si culoare: ";
        private static int nrFlori;

        private int id;
        private int nr_petale;
        private string nume;
        private double pret;
        private string culoare;

        public string denumireInLatina;
        public bool lemnoasa;
        public double inaltime;
        public string tipInmultire;
        public Polenizator albina;

        public Floare()
        {
            nume = "";
            culoare = "";
            nr_petale = 0;
            pret = 0;
            id = 0;

            denumireInLatina = "Speculus Floris";

            albina = new Polenizator("Albina", "Galbena");

            Floare.nrFlori++;
        }

        public Floare(string _nume, string _culoare)
        {
            nume = _nume;
            culoare = _culoare;

            Console.WriteLine(constructor_message + _nume + ", " + culoare); // constant here


            Floare.nrFlori++;
        }

        public Floare(string _nume, string _culoare, double _pret)
        {
            pret = _pret;
            nr_petale = 1;
            id = 0;
            nume = _nume;
            culoare = _culoare;

            Console.WriteLine("OLD Delegare constructor cu nume, culoare si pret: " + _nume + ", " + culoare + ", " + pret + " lei");
        }

        public Floare(string _nume, string _culoare, double _pret, int _nr_petale)
        {
            nume = _nume;
            culoare = _culoare;
            pret = _pret;
            id = 0;
            nr_petale = _nr_petale;
            nrFlori++;

            Console.WriteLine("OLD Lista initializare cu nume, culoare, pret si nr petale: " + _nume + ", " + culoare + ", " + pret + " lei, petale: " + nr_petale);
        }
        public Floare(string _nume, string _culoare, double _pret, int _nr_petale, int _id)
        {
            nume = _nume;
            culoare = _culoare;
            pret = _pret;
            id = _id;
            nr_petale = _nr_petale;

            nrFlori++;
        }

        ~Floare()
        {
            nrFlori--;
            Console.WriteLine("Am ajuns in destructor pentru floarea " + nume + ". Flori ramase: " + Floare.nrFlori);
        }

        public int getId()
        {
            return id;
        }
        public int getNrPetale()
        {
            return nr_petale;
        }
        public string getNume()
        {
            return nume;
        }
        public double getPret()
        {
            return pret;
        }
        public string getCuloare()
        {
            return culoare;
        }

        public static int getNrFlori()
        {
            return nrFlori;
        }

        public void setId(int val)
        {
            id = val;
        }
        public void setNrPetale(int val)
        {
            nr_petale = val;
        }
        public void setNume(string val)
        {
            nume = val;
        }
        public void setPret(double val)
        {
            pret = val;
        }
        public void setCuloare(string val)
        {
            culoare = val;
        }

        public void afis()
        {
            Console.WriteLine("Polimorfism static");
        }

        public void ingrijire()
        {
            Console.WriteLine("Aici avem un eucalipt");
        }

    };
}
