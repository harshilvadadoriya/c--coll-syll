//(2) Find the sum, difference, product, and quotient of two numbers.

using System;
class ArithOperation_2{
	
	static void Main(){
	
	Console.Write("enter first number:");
	int x=int.Parse(Console.ReadLine());
	
	Console.Write("enter second number:");
	int y=int.Parse(Console.ReadLine());
	
	Console.WriteLine("sum="+ (x+y));
	Console.WriteLine("difference="+ (x-y));
	Console.WriteLine("product="+ (x*y));
	Console.WriteLine("quotient="+ (x/y));
	
}
}