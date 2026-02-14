namespace tema_csharp
{
    class FloareSalbatica : Floare
    {
        public string comestibilaSauOtravitoare;
        public int nrInamiciNaturali;

        public void afiseazaNumeleLatin()
        {
            Console.WriteLine("Numele latin al florii salbatice " + getNume() + " este " + denumireInLatina);
        }

        public void afis()
        {
            Console.WriteLine("Afisare");
        }

        public void ingrijire()
        {
            Console.WriteLine("Aici avem o feriga");
        }
    };
}
