using System;

class CoffeeCalculator
{
    static void Main()
    {
        bool validInput = false;
        double  grams;

        while (!validInput)
        {
            try
            {
                Console.WriteLine("Enter the total cost of a jar (e.g., 8.50 for €8.50): ");
                string inputCost = Console.ReadLine().Trim();
                
                if (double.TryParse(inputCost, out double cost))
                {
                    Console.WriteLine("Enter the weight in grams: ");
                    string inputGrams = Console.ReadLine().Trim();
                    
                    if (double.TryParse(inputGrams, out grams))
                    {
                        validInput = true;
                        double pricePerGram = cost / grams; // Calculate price per gram
                        double pricePerKg = pricePerGram * 1000; // Convert to kilogram

                        Console.WriteLine("\nCoffee Price Analysis:");
                        Console.WriteLine("Price per gram: " + pricePerGram.ToString("C2"));
                        Console.WriteLine("Weight in grams: " + grams);
                        Console.WriteLine("Price per kilogram: " + pricePerKg.ToString("C2"));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }
    }
}
