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
// I added a print function to see the status

internal class ParkingSystem
{
    int[] MaxSpaces; //Dictionary<VehicleType, int> MaxSpaces { get; set; }
    int[] Lot; //Dictionary<VehicleType, int> Lot { get; set; }
    const int MaxTypes = 3; // currently only three types of vehicles, (0=Big, 1=Medium, 2=Small)
    //----------------------------
    public ParkingSystem(int big, int medium, int small)
    {
        Lot = new int[MaxTypes];
        MaxSpaces = new int[MaxTypes];
        MaxSpaces[0] = big;
        MaxSpaces[1] = medium;
        MaxSpaces[2] = small;

        //MaxSpaces.Add(VehicleType.Big, big);
        //MaxSpaces.Add(VehicleType.Medium, medium);
        //MaxSpaces.Add(VehicleType.Small, small);
        //Lot.Clear();
    }
    //----------------------------
    public bool AddCar(int carType) // input expected 1=Big, 2=Medium, 3=Small
    {
        int convertedType = carType - 1;
        // convert carType to convertedType to align correctly with arrays
        //      1-Big    -> 0
        //      2-Medium -> 1
        //      3-Small  -> 2
        Console.Write($"adding car {carType} => {getType(convertedType)} returns ");

        // check that input is ok
        if ((convertedType >= MaxTypes) || (convertedType < 0)) // here should be between 0 and 2
        {
            Console.WriteLine("Erroneous input for AddCar, must be 1-3");
            return false; // error no cars added here...
        }

        // if maxSpaces > taken spaces, return true and add car to Lot
        if (MaxSpaces[convertedType] > Lot[convertedType])
        {
            Console.WriteLine("true;  added car " + getType(convertedType));

            Lot[convertedType]++;
            return true;
        }

        // otherwise return false if not enough spaces
        Console.WriteLine("false; did not add car " + getType(convertedType));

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
        if (input == 1) //(int)VehicleType.Medium)
            type = "Medium";
        if (input == 2) //(int)VehicleType.Small)
            type = "Small";
        return type;
    }
    //----------------------------
}
//=======================================================================================
// // don't need this enum if using simple arrays, as long as conversion
// // occurs correctly as far as addCar does it.
//
//public enum VehicleType 
//{ // note, big is 1, small is 3, based on given assignment specifics
//    Big = 0, //1,
//    Medium = 1, //2,
//    Small = 2 //3
//}