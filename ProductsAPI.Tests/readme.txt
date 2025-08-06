 Author
Vidhya Rangarajan
Building solid foundations in .NET Core API development and testing.

 Notes
These tests use in-memory data only — no database required.



Step 1: Create the project with below steps
	Right-click your solution > Add > New Project
	Choose NUnit Test Project
	Name it something like: ProductApi.Tests
	Make sure to target the same .NET version as your API project
	Click Create

Step 2:Deploy packages related to nuget
    Install NUnit, NUnit3TestAdapter, and Moq via NuGet or the Package Manager Console:

Step 3:Reference the Main API Project
    Right-click on the test project > Add Reference > Check your API project (e.g. ProductApi)


Step 4: Write a Unit Test for ProductService.Refer to the productservietests.cs

Step 5: Run the Tests
In Visual Studio:Open Test Explorer (Test > Test Explorer) Click Run All Tests or right click the test project to run tests

Solution structure

ProductApi.Tests/
│
├── ProductServiceTests.cs # Tests the service logic directly
├── ProductApi.Tests.csproj # Project file
└── README.md # This file


Future Ideas

  Using MOQ for mocking service dependencies