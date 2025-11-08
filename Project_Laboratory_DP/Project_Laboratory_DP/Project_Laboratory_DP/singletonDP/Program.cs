

using System;

public class LaboratoryManager
{
    private static LaboratoryManager instance = null;
    private static object _lock = new object();

    public string LabStatus { get; private set; }
    private LaboratoryManager()
    {
        LabStatus = "Laboratory System Initialized and Ready";
        Console.WriteLine("The medical laboratory system has been set up and is operational.");
    }

    public static LaboratoryManager GetInstance()
    {
        if (instance == null)
        {
            lock (_lock)
            {
                if (instance == null)
                {
                    instance = new LaboratoryManager();
                }
            }
        }
        return instance;

    }
    public string GetLabStatus()
    {
        return LabStatus;
    }
}

class Program
{
    static void Main(string[] args)
    {


        LaboratoryManager labManager1 = LaboratoryManager.GetInstance();
        LaboratoryManager labManager2 = LaboratoryManager.GetInstance();
        Console.WriteLine(labManager1.GetLabStatus());
        Console.WriteLine(labManager2.GetLabStatus());

        Console.WriteLine(ReferenceEquals(labManager1, labManager2));
    }
}



