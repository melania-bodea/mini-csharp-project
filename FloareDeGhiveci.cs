namespace tema_csharp
{
    class FloareDeGhiveci : FloareDeCasa
    {
        public string formaGhiveci;
        public int cantitateApaPentruUdat;

        public override void afiseazaDetalii()
        {
            Console.WriteLine("Ghiveciul " + formaGhiveci + " contine o floare ce se numeste " + getNume() + " care trebuie udata o data la " + zileRezistateFaraApa + " zile");
        }

        void ingrijire()
        {
            Console.WriteLine("Aici avem o craciunita");
        }
    };
}
