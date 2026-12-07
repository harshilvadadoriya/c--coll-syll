//(4) Use if-else to check if a number is positive, negative, or zero.

using System;
class PosOrNag_4{
	static void Main(){
		Console.Write("enter First Num:");
		int a=int.Parse(Console.ReadLine());
		
		if(a==0){
			Console.Write("value is Zero");
		}else{
		if(a>0){
			Console.Write("value is Positive");
		}else{
			Console.Write("value is Nagative");
		}
		}
	}
}
