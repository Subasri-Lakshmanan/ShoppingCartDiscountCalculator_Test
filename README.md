# Shopping Cart Discount Calculator

## Project Overview
A C# project that calculates the final product price after applying a percentage discount and verifies its functionality using xUnit unit testing.

## Technologies Used
- C#
- .NET 10
- xUnit
- Visual Studio

## Features
- Calculate final price after discount.
- Handle zero discount.
- Validate discount percentage.
- Throw exceptions for invalid discount values.

## Unit Test Scenarios
1. Standard Discount – 1000 with 10% discount returns 900.
2. Zero Discount – 1000 with 0% discount returns 1000.
3. Invalid Discount – 120% discount throws ArgumentException.

## How to Run

```bash
dotnet restore
dotnet build
dotnet test
```

## Learning Objective
To understand unit testing using xUnit, test attributes, assertions, exception testing, and the Arrange-Act-Assert pattern.
