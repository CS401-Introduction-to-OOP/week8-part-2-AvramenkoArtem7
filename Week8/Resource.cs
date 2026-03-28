using System;
namespace Week8P2;
public abstract class Resource
{
    public string Name {get; private set;}
    public bool IsOpen{get; protected set;}
    public abstract void Open();
    public abstract void Close();
    protected Resource(string name)
    {
        Name = name;
        IsOpen = false;
    }
}
