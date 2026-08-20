using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_7_4_1;

// implementation; originally I thought to use Dictionary to track 
// available and total spots for each vehicle because it's very 
// much like an array. But figured that for such a simple task,
// better to use a simple solution.  Array is simplest and uses
// o(1) time to access elements;
//
// I used two arrays, one to keep track of the number of spaces
// available, and a second array to keep track of how many cars
// were occupying those spaces, assuming any such solution would
// be better suited for real-world applicability with these
// basics included up front.
//
// I also added a print function to see the status
//
// NOTE: I felt this problem, while simple, contained several basic
// follow-up questions that if posed during an interview, are
// worth asking the interviewer about.  Does the data type need
// to save the number of spots after cars arrive and depart - if
// yes then the program has to include more data than just a 
// single variable for spaces.  Will this data type be expected
// to scale later on to accomodate different sizes of cars, 
// different classes of parking available (e.g. handicapped,
// e-charging station, female drivers, etc)?  Also, what quantity
// of parking are we going to use this for?  These sorts of
// questions might be good to ask during planning a solution
// for this problem, because they probably impact the utility
// of any applied solution.
//

internal class ParkingSystem
{
    int[] MaxSpaces; 
    int[] Lot; 
    const int MaxTypes = 3; // currently only three types of vehicles, (0=Big, 1=Medium, 2=Small)
    //----------------------------
    public ParkingSystem(int big, int medium, int small)
    {
        Lot = new int[MaxTypes];
        MaxSpaces = new int[MaxTypes];
        MaxSpaces[0] = big;
        MaxSpaces[1] = medium;
        MaxSpaces[2] = small;
    }
    //----------------------------
    public bool AddCar(int carType) // input expected 1=Big, 2=Medium, 3=Small
    {
        int c = carType - 1;
        // convert carType to c to align correctly with arrays
        //      1-Big    -> 0
        //      2-Medium -> 1
        //      3-Small  -> 2
        Console.Write($"adding car {carType} => {getType(c)} returns ");

        // check that input is ok
        if ((c >= MaxTypes) || (c < 0)) // here should be between 0 and 2
        {
            Console.WriteLine("Erroneous input for AddCar, must be 1-3");
            return false; // error no cars added here...
        }

        // if maxSpaces > taken spaces, return true and add car to Lot
        if (MaxSpaces[c] > Lot[c])
        {
            Console.WriteLine("true;  added car " + getType(c));

            Lot[c]++;
            return true;
        }

        // otherwise return false if not enough spaces
        Console.WriteLine("false; did not add car " + getType(c));

        return false;
    }
    //----------------------------
    public void ShowStatus()
    {
        for (int i = 0; i < MaxTypes; i++)
        {
            int takenSpots = Lot[i];
            int totalSpots = MaxSpaces[i];
            
            Console.WriteLine($"{totalSpots - takenSpots}/{totalSpots} {getType(i)} spots available.");
        }
    }
    //----------------------------
    public string getType(int input)
    {
        if ((input >= MaxTypes) || (input < 0))
        {
            Console.WriteLine("Erroneous input for AddCar, must be 1-3");
            return "NULL"; // error 
        }
        string type = "Big";
        if (input == 1) 
            type = "Medium";
        if (input == 2) 
            type = "Small";
        return type;
    }
    //----------------------------
}
//=======================================================================================