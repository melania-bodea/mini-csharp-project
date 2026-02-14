namespace tema_csharp
{
    public class Program
    {
        public static void Main(string[] args)
        {

            Floare papadie = new Floare();
            Floare crin = new Floare(); // pointers cannot be used for reference types

            papadie.setId(1);
            papadie.setNrPetale(10);
            papadie.setNume("Papadie");
            papadie.setPret(2);
            papadie.setCuloare("Galben");

            crin.setId(2);
            crin.setNrPetale(4);
            crin.setNume("Crin");
            crin.setPret(10);
            crin.setCuloare("Alb");

            Console.WriteLine("Floarea cu id-ul " + papadie.getId() + " are " + papadie.getNrPetale() + " petale, se numeste " + papadie.getNume() + ", costa " + papadie.getPret() + " si are culoarea " + papadie.getCuloare());
            Console.WriteLine("Floarea cu id-ul " + crin.getId() + " are " + crin.getNrPetale() + " petale, se numeste " + crin.getNume() + ", costa " + crin.getPret() + " si are culoarea " + crin.getCuloare());

            // Constructori

            Floare iris = new Floare("Iris", "Albastru");
            Floare orhidee = new Floare("Orhidee", "Alba", 40);
            Floare venus = new Floare("Venus Fly Trap", "Verde", 80, 5);

            Console.WriteLine("Am adaugat " + Floare.getNrFlori() + " flori");

            // Mostenire 
            FloareDeCasa fdc = new FloareDeCasa();
            FloareSalbatica fs = new FloareSalbatica();
            FloareDeGhiveci fdg = new FloareDeGhiveci();

            fdc.setNume("Trandafir");
            fdc.supravietuiesteIarna = true;
            fdc.setZileRezistateFaraApa(100);

            fs.setNume("Cicibota");

            fdg.setNume("Zambila");
            fdg.setZileRezistateFaraApa(14);

            fdc.albina.polenizeaza();
            fdg.albina.polenizeaza();
            fs.albina.polenizeaza();

            fdc.afiseazaDetalii();
            fdg.afiseazaDetalii();
            fs.afiseazaNumeleLatin();

            //Polimorfism static
            Floare Margareta = new FloareSalbatica();
            Margareta.afis();

            //Polimorfism dinamic
            Floare Eucalipt = new Floare();
            Floare Feriga = new FloareSalbatica();
            Floare Muscata = new FloareDeCasa();
            Floare Craciunita = new FloareDeGhiveci();

            Eucalipt.ingrijire();
            Feriga.ingrijire();
            Muscata.ingrijire();
            Craciunita.ingrijire();

            //Interfata
            Flower Panseluta = new Petal();
            Panseluta.function();
        }
    }
};