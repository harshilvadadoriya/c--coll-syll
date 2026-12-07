//(1) Write a program to swap two numbers using arithmetic operators.

using System;
class Swap{
	static void Main(){
		
		Console.Write("enter value a:");
		int a=int.Parse(Console.ReadLine());
		
		Console.Write("enter value b:");
		int b=int.Parse(Console.ReadLine());
		
		a=a+b;
		b=a-b;
		a=a-b;
		
		Console.WriteLine("value a="+a);
		Console.WriteLine("value b="+b);
	}
}


