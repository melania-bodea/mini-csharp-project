namespace tema_csharp
{
    class FloareDeCasa : Floare
    {
        protected int zileRezistateFaraApa;

        public bool supravietuiesteIarna;

        public virtual void afiseazaDetalii()
        {
            if (supravietuiesteIarna)
            {
                Console.WriteLine("Floarea de casa se numeste " + getNume() + ", supravietuieste iarna si trebuie udata o data la " + zileRezistateFaraApa + " zile");
            }
            else
            {
                Console.WriteLine("Floarea de casa se numeste " + getNume() + ", NU supravietuieste iarna si trebuie udata o data la " + zileRezistateFaraApa + " zile");
            }
        }

        public void setZileRezistateFaraApa(int val)
        {
            zileRezistateFaraApa = val;
        }

        public new void ingrijire()
        {
            Console.WriteLine("Aici avem o muscata");
        }
    };
}
