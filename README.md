# Public Holiday Tracker

A simple C# console application that retrieves Turkey's official public holidays for the years **2023, 2024, and 2025** using the Nager.Date API.

The application fetches JSON data, converts it into the `Holiday` class, stores it in memory, and provides several user menu options.

## Features
- List public holidays by selected year  
- Search holiday by date (MM-DD format)  
- Search holiday by name  
- Display all holidays across 2023–2025  

## Technologies Used
- C#  
- .NET 7  
- HttpClient  
- System.Text.Json  

## Run the Project
```bash
dotnet run
