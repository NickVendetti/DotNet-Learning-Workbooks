// 🔧 Exercise 3: Refactor the Verbose Code
//
// This code works, but it's PAINFUL to read and maintain.
// Your mission: Make it clean and professional.
//
// GOALS:
// 1. Eliminate unnecessary variables
// 2. Use better variable names
// 3. Apply 'var' where appropriate
// 4. Group related data
// 5. Use constants for values that don't change

using System;

class Exercise3_Verbose
{
    static void Main()
    {
        Console.WriteLine("=== Verbose Service Estimate Calculator ===\n");

        // Customer information (WAY too many variables!)
        var customerFullname = "John Paul Smith";
        string StreetAddress = "123 Main St";
        string City = "Springfield";
        string State = "IL";
        string zipCode = "62701";
        var phoneNumber = "5551234567";

        // Vehicle information (repetitive and verbose)
        string make = "Toyota";
        string model = "Camry";
        string modelYear = "2018";
        string vehicleVIN = "1HGBH41JXMN109186";

        // Service items (there's a pattern here we're not using...)
        object[] service1 = new object[3];

        service1[0] = "Oil Change";
        service1[1] = 39.99;
        service1[2] = 0.5;
        Console.WriteLine(service1[0]);

        string service2Name = "Tire Rotation";
        double service2Price = 29.99;
        double service2Time = 0.5;

        string service3Name = "Brake Inspection";
        double service3Price = 49.99;
        double service3Time = 1.0;

        // Labor calculation (magic numbers everywhere!)
        const double LABOR_RATE_PER_HOUR = 95.00; // This never changes, why isn't it const?
        const double SHOP_FEE_PERCENT = 0.10; // Neither does this
        const double TAX_RATE = 0.0875; // Or this
        const double LABORCOSTS =
            (LABOR_RATE_PER_HOUR * SHOP_FEE_PERCENT)
            + LABOR_RATE_PER_HOUR
            + (LABOR_RATE_PER_HOUR * TAX_RATE);

        // Calculate totals (so many intermediate variables!)
        double totalLaborHours = service1Time + service2Time + service3Time;
        double totalLaborCost = totalLaborHours * laborRatePerHour;
        double totalPartsCost = service1Price + service2Price + service3Price;
        double subtotalBeforeFees = totalLaborCost + totalPartsCost;
        double shopFeeAmount = subtotalBeforeFees * shopFeePercent;
        double subtotalWithShopFee = subtotalBeforeFees + shopFeeAmount;
        double taxAmount = subtotalWithShopFee * taxRate;
        double grandTotalFinal = subtotalWithShopFee + taxAmount;

        // Display (using concatenation instead of interpolation)
        Console.WriteLine(
            "Customer: " + customerFirstName + " " + customerMiddleName + " " + customerLastName
        );
        Console.WriteLine(
            "Address: "
                + customerStreetAddress
                + ", "
                + customerCity
                + ", "
                + customerState
                + " "
                + customerZip
        );
        Console.WriteLine("Phone: " + customerPhone1 + "-" + customerPhone2 + "-" + customerPhone3);
        Console.WriteLine("");
        Console.WriteLine(
            "Vehicle: "
                + vehicleYearOfManufacture
                + " "
                + vehicleManufacturerCompanyName
                + " "
                + vehicleModelNameString
        );
        Console.WriteLine("VIN: " + vehicleIdentificationNumberVIN);
        Console.WriteLine("");
        Console.WriteLine("Services:");
        Console.WriteLine("  " + service1Name + ": $" + service1Price);
        Console.WriteLine("  " + service2Name + ": $" + service2Price);
        Console.WriteLine("  " + service3Name + ": $" + service3Price);
        Console.WriteLine("");
        Console.WriteLine(
            "Labor ("
                + totalLaborHours
                + " hours @ $"
                + laborRatePerHour
                + "/hr): $"
                + totalLaborCost
        );
        Console.WriteLine("Shop Fee (" + (shopFeePercent * 100) + "%): $" + shopFeeAmount);
        Console.WriteLine("Tax (" + (taxRate * 100) + "%): $" + taxAmount);
        Console.WriteLine("Total: $" + grandTotalFinal);

        // Discount check (using 1 and 0 instead of bool)
        int isRegularCustomer = 1; // Why not use bool?
        if (isRegularCustomer == 1)
        {
            double discountPercent = 0.05;
            double discountAmount = grandTotalFinal * discountPercent;
            double finalAfterDiscount = grandTotalFinal - discountAmount;
            Console.WriteLine("Regular Customer Discount: -$" + discountAmount);
            Console.WriteLine("Final Total: $" + finalAfterDiscount);
        }
    }
}

/*
🔨 REFACTORING TARGETS:

1. COMBINE RELATED DATA
   - Customer name doesn't need 3 variables
   - Phone number doesn't need 3 variables
   - Consider: could some of this be combined better?

2. USE CONSTANTS
   - Labor rate, tax rate, shop fee never change
   - Make them const with UPPER_CASE names

3. ELIMINATE UNNECESSARY VARIABLES
   - Do we need a variable for every calculation step?
   - Can some calculations be combined?

4. USE MODERN C# FEATURES
   - String interpolation instead of concatenation
   - var where the type is obvious
   - Proper bool instead of int flags

5. BETTER NAMES
   - vehicleManufacturerCompanyName → make
   - vehicleModelNameString → model
   - Keep it simple and clear

GOAL: Make this code something you'd be proud to show a colleague!
*/
