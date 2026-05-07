# Number To Words Converter

## Overview

This project converts numeric dollar amounts into words using a custom-built conversion algorithm.

Example:

Input:
123.45

Output:
ONE HUNDRED AND TWENTY-THREE DOLLARS AND FORTY-FIVE CENTS

---

## Technologies Used

- ASP.NET Core MVC (.NET 8)
- C#
- HTML
- Bootstrap

---

## Features

- Converts whole numbers and decimal values into words
- Handles dollars and cents
- Supports large numbers
- Responsive web UI
- Custom algorithm without external libraries

---

## Project Structure

- Controllers → Request handling
- Services → Business logic
- Views → User interface

---

## Running The Application

Open terminal inside project folder and run:

```bash
dotnet run
```

Open browser:

```text
http://localhost:5187
```

---

## Sample Inputs

| Input | Output |
|------|------|
| 123.45 | ONE HUNDRED AND TWENTY-THREE DOLLARS AND FORTY-FIVE CENTS |
| 1 | ONE DOLLAR |
| 0.45 | FORTY-FIVE CENTS |
| 1000 | ONE THOUSAND DOLLARS |

---

## Notes

This solution was implemented without using external number-to-word conversion libraries as per the assignment requirements.