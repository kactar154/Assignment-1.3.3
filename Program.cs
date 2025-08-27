using System.ComponentModel.Design;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;

/*Write a program in C# to read n number of values in an array and display it in reverse order.
Test Data :
Input the number of elements to store in the array :3
Input 3 number of elements in the array :
element - 0 : 2
element - 1 : 5
element - 2 : 7
Expected Output:
The values store into the array are:
2 5 7
The values store into the array in reverse are :
7 5 2*/



// i want to take 3 numbers from the user and create an array or update and array and then cycle through that array showing the numbers
// ;

// take first input 1 number - first index and then move counter up.


Console.WriteLine("Please input how many numbers you want for the array");
       String? input = (Console.ReadLine());

if (int.TryParse(input, out int result))
{
    int[] ArraySize = new int[result];
  

    for (int i = 0; i < result; i++)
        {
            Console.WriteLine($"Please input Element {i + 1} of {result}");
            String? input2 = (Console.ReadLine());
            if (int.TryParse(input2, out int result2))
            {
                ArraySize[i] = result2;
            }
            else
            {
                Console.WriteLine("Invalid input, please enter a number");
                i--;
            }
        }
    Console.WriteLine("These are the values in the order you entered them");
    foreach (int number in ArraySize)
    {
        Console.Write(number + " ");
    }
    Console.WriteLine();
    Console.WriteLine("These are the values reversed");
    for (int i = ArraySize.Length - 1; i >= 0; i--)
    {
        Console.Write(ArraySize[i] + " ");
    }
}









