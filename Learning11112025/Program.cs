// See https://aka.ms/new-console-template for more information
using ExtensionLibrary;
using Learning11112025;

Console.WriteLine("Hello, World!");

#region Object Reference

Object_References obj = new Object_References();
obj.Name = "Hello";


Object_References obj1 = obj;
obj1.Name = "Test";

Console.WriteLine(obj.Name);  // Test
Console.WriteLine(obj1.Name); // Test

#endregion

#region Extension Method

Class1 objc1 = new Class1();
objc1.Test1();
objc1.Test2();
objc1.Test3();
objc1.Test4();

string _strlength = "This is a India";

_strlength.WordCount();
_strlength.ToStringCaptalize();

#endregion

#region Difference between Var and Dynamic

var _varstr = "This is hello";

 //_varstr = 123;    // It will throw exception


dynamic _dyamicstr = "This is hello";
_dyamicstr = 123;

#endregion

#region Dictionary Vs HashTable

Collection objcollection = new Collection();

// In dictionary boxing and unboxing is not require
// If try to access non exiting key then it will give runtime error

// In hashtable boxing and unboxing is require
// If try to access non eixiting key then it will give null value

#endregion

#region Class Vs Struct Vs Record

// Example usage class:
PersonClass person1 = new PersonClass("Alice", 30);
PersonClass person2 = person1; // Both refer to the same object
person2.Age = 31;
Console.WriteLine($"Person1's age: {person1.Age}"); // Output: 31
Console.WriteLine($"Class are equal: {person1 == person2}");

// Example usage struct:
PointStruct point1 = new PointStruct(10, 20);
PointStruct point2 = point1; // Creates a copy of the struct
point2.X = 15;
Console.WriteLine($"Point1's X: {point1.X}"); // Output: 10
Console.WriteLine($"Point1's X: {point2.X}"); // Output: 20


// Example usage record:
PersonRecord record1 = new PersonRecord("Bob", 25);
PersonRecord record2 = new PersonRecord("Bob", 26);
//record2.Name = "john";  // class are mutable and record are immutable
Console.WriteLine($"Records are equal: {record1 == record2}"); // Output: True (value equality)


/* 
 
Difference between class vs struct vs record

Class is mutable 
Class is store value hash

Record is immutable
Record store value in hash

struct store value in stack


 
 */

// Difference between 


#endregion

#region Recersive Function

int f = Recursive_Function.factorial(5);

Console.WriteLine("factorial of {0} is {1}", 5, f);

#endregion

#region Problem Statement

ProblemStatement1.PrintMatrix3X3(3);

int result = ProblemStatement1.RecursiveDigitProduct(123);



 result = ProblemStatement1.SumOfDigitsThroughRecursion(1234);

Console.WriteLine("Sum of digit : {0}", result);

ProblemStatement1.createPryamid(5);

#endregion