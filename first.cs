using System;

namespace HelloWorld
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("Hello World!");
	  Console.WriteLine("I am Learning C#");
	  Console.WriteLine("It is awesome!"); 
	  Console.WriteLine(3 + 3);
	  Console.Write("Hello World! ");
	  Console.Write("I will print on the same line.");
	  // This is a comment
	  Console.WriteLine("Hello World!");
	  Console.WriteLine("Hello World!");  // This is a comment
	  
	  /* The code below will print the words Hello World
		to the screen, and it is amazing */
		Console.WriteLine("Hello World!"); 
		
		string name = "John";
		Console.WriteLine(name);
		Console.WriteLine(10 - 4);  // 6
		onsole.WriteLine(2 * 5);   // 10
		Console.WriteLine(20 / 4);  // 5
		Console.WriteLine(3 + 3);    // 6
		Console.WriteLine("3 + 3");  // 3 + 3
		int myNum = 15;
		Console.WriteLine(myNum);
		
		int myNum = 5;
		double myDoubleNum = 5.99D;
		char myLetter = 'D';
		bool myBool = true;
		string myText = "Hello";
		string name = "John";
		Console.WriteLine("Hello " + name);
		
		int x = 5, y = 6, z = 50;
		Console.WriteLine(x + y + z);
    }
  }
}