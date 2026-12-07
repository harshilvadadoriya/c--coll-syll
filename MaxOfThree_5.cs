//(5) Use nested if statements to find the largest among three numbers. 

using System;
class MaxOfThree_5{
	static void Main(){
		Console.Write("enter first Num:");
		int a=int.Parse(Console.ReadLine());
		Console.Write("enter Second Num:");
		int b=int.Parse(Console.ReadLine());
		Console.Write("enter third Num:");
		int c=int.Parse(Console.ReadLine());
		
		if(a>b && a>c){
			Console.WriteLine(a+" is largest");
		}else if(b>a && b>c){
			Console.WriteLine(b+" is largest");
		}else{
			Console.WriteLine(c+" is largest");
		}
	}
}
