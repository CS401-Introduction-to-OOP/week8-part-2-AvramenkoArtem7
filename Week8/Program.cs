using System;
namespace Week8P2;
class Program
{
    public static void Main()
    {
        var file1 = new FileResource("report1.txt");
        var file2 = new FileResource("report2.txt");
        var network = new NetworkResource("api.company.local");
        var manager = new ResourceManager<Resource>();
        manager.Add(file1);
        manager.Add(file2);
        manager.OpenAll();
        using (var tempResource = new FileResource("temporary_data.tmp"))
        {
            tempResource.Open();
        }
        manager.CloseAll();
        System.Console.WriteLine("Done.");

    }
    
}