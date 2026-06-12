using System;
class Program
{
    //class level variables to store student information and grades for all methods to access them
    static string studentName = "";
     static string[] unitNames = new string[20];
    static string[] unitCodes = new string[20];
    static int[] unitMarks =new int[20];
    static int subjectCount = 0;
    static int totalMarks = 0;
    static void Main(string[] args)
    {
        //keeps showing menu until user chooses to exit
        bool running = true;

        do
        {

        Console.WriteLine("\n=============================================");
        Console.WriteLine("Pata Space Grade System");
        Console.WriteLine("\n=============================================");
        Console.WriteLine("1.Enter Student Grade");
        Console.WriteLine("2.View Results");
        Console.WriteLine("3.Exit");
        Console.Write("Enter your choice: ");
        string choice = Console.ReadLine() ??"";

        //show menu and react to user choice

        switch (choice)
        {
            case "1":
            EnterGrades();
            break;

            case "2":
            ShowResults();
            break;

            case "3":
            running = false;
            Console.Write("Thankyou for using Pata Space Grade System. Goodbye!");
            break;

            default:
            Console.Write("Invalid choice. Please try again.");
            break;
            
        }
       
        }while (running);
    }

    //this collects student name and all thier info 
    static void EnterGrades()
    {
        Console.Write("Enter student name: ");
        string input= Console.ReadLine() ??"";

    //check if the name is empty and ask them to try again

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Student name cannot be empty. Please try again.");
            return;
        }
        studentName = input;

        //to reset incase they had entered grades before 
        totalMarks = 0;
        subjectCount = 0;

        Console.Write("How many units?");
        string countInput = Console.ReadLine() ??"";

        if (!int.TryParse(countInput, out int numUnits) || numUnits <= 0 || numUnits  > 20)
        {
            Console.WriteLine("This isn't a valid number ! Please try again.");
            return;
        }
        //goes through each unit one by one .
        for (int i=0; i<numUnits; i++)
        {
            Console.WriteLine($"\nUnit {i+1}:");

            Console.Write(" unit name: ");
            string name = Console.ReadLine() ??"";

            Console.Write("Unit code: ");
            string code = Console.ReadLine() ??"";

            Console.Write("Marks (0-100): ");
            string marksInput = Console.ReadLine() ??"";

            //skip the unit if the name or code is empty
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
            {
                Console.WriteLine("Unit name and code was empty,skipping.");
                continue;
            }
           
           //skip if mark is not a number or is out of range
            if (!int.TryParse(marksInput, out int mark) || mark < 0 || mark > 100)
            {
                Console.WriteLine("Invalid marks! Please enter a number between 0 and 100. Skipping this unit.");
                continue;
            }

            //save everything into our arrays
            unitNames[subjectCount] = name;
            unitCodes[subjectCount] = code;
            unitMarks[subjectCount] = mark;
            totalMarks += mark;
            subjectCount++;
        }
    }

    //takes a mark and returns the corresponding grade

    static string GetGrade(int mark)
    {
        if (mark >= 80) 
           return "A";
        else if (mark >= 70)
           return "B";
        else if (mark >= 60) 
           return "C";
        else if (mark >= 50)
           return "D";
        else 
           return "E";
    }

    static void ShowResults()
    {
        //nothing to show if no grades were entered
        if(string.IsNullOrWhiteSpace(studentName))
        {
            Console.WriteLine("No grades entered yet. Please enter grades first.");
            return;
        }
        int average = totalMarks / subjectCount;
        string grade = GetGrade(average);

        Console.WriteLine("\n==============================================");
        Console.WriteLine($" Results for {studentName}:");
        Console.WriteLine("\n==============================================");
        Console.WriteLine($"{"unit Code",-12} {"Unit Name",-20} {"Grade"}");
        Console.WriteLine($"{"---------",-12} {"---------",-20} {"-----"}");

        //go throught each unit and print its grade
        for (int i=0; i<subjectCount; i++)
        {
            string unitGrade = GetGrade(unitMarks[i]);
            Console.WriteLine($"{unitCodes[i],-12} {unitNames[i],-20} {unitGrade}");
        }
        Console.WriteLine($"\nOverall Average: {average} ");
        Console.WriteLine($"Overall Grade: {grade}");
    
    }


}
