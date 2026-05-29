
Wizard wizardA = new Wizard("Apip Satoru", 20);
Wizard wizardB = new Wizard("Fushiguro Ripar", 20);


Console.WriteLine("Permainan Mulai...\n");
wizardA.ShowStats();
wizardB.ShowStats();


string pilihan;

while (wizardA.Energi > 0 && wizardB.Energi > 0)
{
    Console.WriteLine("\nPilih salah satu pilihan berikut: ");
    Console.WriteLine($"1. {wizardA.Name} menyerang {wizardB.Name}");
    Console.WriteLine($"2. {wizardB.Name} menyerang {wizardA.Name}");
    Console.WriteLine($"3. {wizardA.Name} melakukan healing");
    Console.WriteLine($"4. {wizardB.Name} melakukan healing");

    Console.WriteLine("\nMasukkan pilihan anda (1/2/3/4): ");
    pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        wizardA.Attack(wizardB);
    }
    else if (pilihan == "2")
    {
        wizardB.Attack(wizardA);
    }
    else if (pilihan == "3")
    {
        wizardA.Heal();
    }
    else if (pilihan == "4")
    {
        wizardB.Heal();
    }
    else
    {
        Console.WriteLine("Pilihan anda salah");
    }
}

Console.WriteLine("Permainan berakhir\n");
wizardA.ShowStats();
wizardB.ShowStats();

if (wizardA.Energi > wizardB.Energi)
{
    Console.WriteLine($"{wizardA.Name} memenangkan duel");
}
else
{
    Console.WriteLine($"{wizardB.Name} memenangkan duel");
}


public class Wizard
{
    
    public string Name;
    public int Energi;
    public int Damage;

    
    public Wizard(string nama, int damage)
    {
        Name = nama;
        Energi = 50;
        Damage = damage;

    }

    public void ShowStats()
    {
        Console.WriteLine("Statistik Wizard");
        Console.WriteLine($"Nama: {Name}, Energi: {Energi} \n");
    }

    public void Attack(Wizard wizardLawanOBJ)
    {
        
        wizardLawanOBJ.Energi -= Damage;
        Console.WriteLine($"{Name} menyerang {wizardLawanOBJ.Name}");
        Console.WriteLine($"sisa energi {wizardLawanOBJ.Name} adalah {wizardLawanOBJ.Energi}");
    }

    public void Heal()
    {
        Energi += 5;

       
        if (Energi <= 100)
        {

            Console.WriteLine($"{Name} melakukan heal! Energi meningkat menjadi {Energi}");
        }
        else
        {
            Energi = 100;
            Console.WriteLine("Sudah mencapai energi maksimal!");
        }

    }
}