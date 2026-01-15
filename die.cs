using System;

namespace assignment_1_DieRolling
{
	//creates a class
	public class DiceSimulator
	{
		//creates a method that takes 2 randomly generated numbers between 1-6 and adds them
		public int[] SimulateRolls(int numberOfRolls)
		{
			Random rnd = new Random();

			int[] rollResults = new int[11];


			for (int i = 0; i < numberOfRolls; i++)
			{

				int die1 = rnd.Next(1, 7);
				int die2 = rnd.Next(1, 7);

				int total = die1 + die2;

				//result gets stored into a number array that gets returned
				rollResults[total - 2]++;
			}

			return rollResults;
		}
	}
}