Wizard wizardA = new Wizard("Apip Satoru", 20);
Wizard wizardb = new Wizard("Fushiguro Ripat", 20);

Console.WriteLine("Permainan Mulai..... \n");
wizardA.ShowStat();
wizardb.ShowStat();

wizardA.Attack(wizardb);
wizardb.Attack(wizardA);
wizardA.Attack(wizardb);

Console.WriteLine("Permainan Berakhir.....\n");
wizardA.ShowStat();
wizardb.ShowStat();

public class Wizard
{
    public string Name;
    public int Energi;
    public int Damage;

    public Wizard(string name, int damage)
    {
        Name = name;
        Energi = 100;
        Damage = damage;
    }

    public void ShowStat()
    {
        Console.WriteLine("Statistik Wizard");
        Console.WriteLine($"Nama: {Name}, Energi: {Energi} \n");
    }

    public void Attack(Wizard wizardLawanObj)
    {
        wizardLawanObj.Energi -= Damage;
        Console.WriteLine($"{Name} menyerang {wizardLawanObj.Name} ");
        Console.WriteLine($"Sisa energi {wizardLawanObj.Name} adalah {wizardLawanObj.Energi} ");
    }

}