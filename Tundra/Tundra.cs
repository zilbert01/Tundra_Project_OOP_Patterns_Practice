namespace NagyBead;


public class Tundra
{
    private int turn;
    public int Turn {get{return turn;}}
    private int predatorStartCount;
    private List<PreyColony> preyList;
    public List<PreyColony> PreyList{get{return preyList;}}
    public List<PredatorColony> predatorList;
    private List<Colony> colonies;

    

    public Tundra()
    {
        turn = 1;
        predatorStartCount = 0;
        preyList = new List<PreyColony>();
        predatorList = new List<PredatorColony>();
        colonies = new List<Colony>();
    }

    public void printEvents()
    {
        Console.WriteLine($"\n================== {turn}. KÖR ==================");
        foreach (var colony in colonies)
        {
            Console.WriteLine(colony.ToString()); 
        }
        Console.WriteLine("=================================================");
    }

    public void newTurn()
    {
        foreach (var colony in colonies)
        {
            colony.newTurn(this);
        }
        turn ++;
    }

    public bool conditions()
    {
        bool doubledCondition = false;
        bool popCondition = true;
        int predatorCount = 0;
        foreach (var colony in predatorList)
        {
            predatorCount += colony.Population;
            if(colony.Population >= 4)
            {
                popCondition = false;
            }
        }
        if(predatorCount >= (predatorStartCount * 2))
        {
            doubledCondition = true;
        }
        return doubledCondition || popCondition;
    }

    public void start(String filename)
    {
        process(filename);
        Console.WriteLine("--- KIINDULÓ ÁLLAPOT ---");
        printEvents();
        while (!conditions())
        {
            newTurn();
            printEvents();
        }
        Console.WriteLine("--- VÉG ÁLLAPOT ---");
        printEvents();
        whoDiedOut();
    }
    
    public void whoDiedOut()
    {
        Dictionary<string, int> species = new Dictionary<string, int>
        {
            {"Owl",0},
            {"Deer",0},
            {"Fox",0},
            {"Lemming",0},
            {"Rabbit",0},
            {"IceBear",0}
        };

        foreach (var colony in colonies)
        {
            if(colony.Population > 0)
            {
                switch (colony)
                {
                    case FoxColony fox:
                      species["Fox"]++;
                      break;
                    case DeerColony deer:
                      species["Deer"]++;
                      break;
                    case OwlColony owl:
                      species["Owl"]++;
                      break;
                    case LemmingColony lemming:
                      species["Lemming"]++;
                      break;
                    case RabbitColony rabbit:
                      species["Rabbit"]++;
                      break;
                    case IceBearColony icebear:
                      species["IceBear"]++;
                      break;
                }
            }
        }
        foreach (var e in species)
        {
            if(e.Value == 0)
            {
                Console.WriteLine(e.Key + " species died out");
            }
        }

    }

    public void process(String filename)
    {
        TextFileReader myReader = new TextFileReader(filename);
        string line;
        myReader.ReadLine();
        //eldobom az első sort, mivel nem tömbökben tárolom az adatokat
        while (myReader.ReadLine(out line))
        {
            string[] list = line.Split();
            string name = list[0];
            string species = list[1];
            int population = int.Parse(list[2]);
            switch (species)
            {
                case "h":
                    predatorStartCount += population;
                    OwlColony owl = new OwlColony(name,population,3,4,2);
                    this.colonies.Add(owl);
                    this.predatorList.Add(owl);
                    break;
                case "r":
                    predatorStartCount += population;
                    FoxColony fox = new FoxColony(name,population,3,4,3);
                    this.colonies.Add(fox);
                    this.predatorList.Add(fox);
                break;
                case "m":
                    predatorStartCount += population;
                    IceBearColony bear = new IceBearColony(name,population,8,4,1);
                    this.colonies.Add(bear);
                    this.predatorList.Add(bear);
                break;
                case "l":
                    LemmingColony lemming = new LemmingColony(name,population,2,200,30,2);
                    this.colonies.Add(lemming);
                    this.preyList.Add(lemming);
                break;
                case "n":
                    RabbitColony rabbit = new RabbitColony(name,population,2,100,20,1.5);
                    this.colonies.Add(rabbit);
                    this.preyList.Add(rabbit);
                break;
                case "j":
                    DeerColony deer = new DeerColony(name,population,4,200,40,1.2);
                    this.colonies.Add(deer);
                    this.preyList.Add(deer);
                break;
                
            }
        }
    }

}
