using System;
namespace Week8P2;
public class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
        
    }
    public override void Open()
    {
        IsOpen = true;
        System.Console.WriteLine($"file {Name} is opened");
    }

    public override void Close()
    {
        IsOpen = false;
        System.Console.WriteLine($"file {Name} is closed");
    }
    public void Dispose()
    {
        
        Close();
    }
}