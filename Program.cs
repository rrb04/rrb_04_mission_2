using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Text;
using assignment_1_DieRolling;

internal class Program
{
	private static void Main(string[] args)
	{
		int numThrows = 0;
		sbyte tempValue = 0;
		double tempPct = 0;
		string[] finalResult = new string[11];

		System.Console.WriteLine("Welcome to the dice throwing simulator!");
		System.Console.WriteLine("How many times would you like to throw a pair of dice?");

		numThrows = int.Parse(System.Console.ReadLine());

		DiceSimulator ds = new DiceSimulator();

		int[] resultsCount = ds.SimulateRolls(numThrows);

		System.Console.WriteLine(ds);

		for (int i = 0; i < 11; i++)
		{
			string stars = " ";
			int rowCount = 0;
			rowCount = resultsCount[i];
			tempPct = Math.Round(((double)rowCount / numThrows) * 100, 2);
			for (int j = 0; j < tempPct; j++)
			{
				stars += "*";
			}
			finalResult[i] = stars;
		}

		for (int i = 0;i < 11; i++)
		{
			System.Console.WriteLine((i + 2) + ": " + finalResult[i]); 
		}

		System.Console.WriteLine("Thank you for using the die rolling simulator!");
	}
}