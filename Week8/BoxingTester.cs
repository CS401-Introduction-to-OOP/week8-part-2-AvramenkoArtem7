using System;
namespace Week8P2;
public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;
        
        //  boxing "a" into an object
        object b = a; 
        
        // unbox back into an int
        int c = (int)b;
        
        Console.WriteLine($"original int (a): {a}");
        Console.WriteLine($"boxed object (b): {b}");
        Console.WriteLine($"unboxed int (c): {c}");
    }
}