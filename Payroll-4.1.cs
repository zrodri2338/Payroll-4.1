/*
 * Name: Zulisa Rodriguez
 * Course: CSC242 Object-Oriented Programming
 * Assignment: 4.1 Part I - Payroll
 */

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Payroll Using String Employee ID");
        CalculatePay("EMP1001", 22.50, 40);

        Console.WriteLine();

        Console.WriteLine("Payroll Using Numeric Employee ID");
        CalculatePay(1002, 18.75, 35);

        Console.ReadLine();
    }

    // Employee ID entered as a string
    static void CalculatePay(string employeeId, double payRate, double hoursWorked)
    {
        double pay = payRate * hoursWorked;

        Console.WriteLine($"Employee ID: {employeeId}");
        Console.WriteLine($"Pay Rate: {payRate:C}");
        Console.WriteLine($"Hours Worked: {hoursWorked}");
        Console.WriteLine($"Gross Pay: {pay:C}");
    }

    // Employee ID entered as a number
    static void CalculatePay(double employeeId, double payRate, double hoursWorked)
    {
        double pay = payRate * hoursWorked;

        Console.WriteLine($"Employee ID: {employeeId}");
        Console.WriteLine($"Pay Rate: {payRate:C}");
        Console.WriteLine($"Hours Worked: {hoursWorked}");
        Console.WriteLine($"Gross Pay: {pay:C}");
    }
}