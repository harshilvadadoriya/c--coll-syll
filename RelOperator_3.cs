//(3) Use relational operators to compare two numbers and display the result. 

using System;
class RelOperator_3{
	static void Main(){
		Console.Write("enter first number:");
		int a=int.Parse(Console.ReadLine());
		Console.Write("enter second number:");
		int b=int.Parse(Console.ReadLine());
		
		if(a>b){
			Console.WriteLine(a+" is bigger");
		}else{
			Console.WriteLine(b+" is bigger");
		}
	}
}

