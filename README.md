# Unit Conversion API

## Overview

A RESTful ASP.NET Core Web API that converts numerical values between different units of measurement.

Supported categories:

* Length
* Weight/Mass
* Temperature

## Technologies Used

* ASP.NET Core 8 Web API
* Swagger / OpenAPI
* Dependency Injection
* xUnit

## Supported Conversions

### Length

* Meter ↔ Feet
* Meter ↔ Kilometer
* Meter ↔ Centimeter

### Weight

* Kilogram ↔ Pound
* Kilogram ↔ Gram

### Temperature

* Celsius ↔ Fahrenheit
* Celsius ↔ Kelvin

## Running the Project

1. Clone the repository
2. Open the solution in Visual Studio 2022
3. Build the solution
4. Press F5 to run

Swagger URL:

/swagger

## API Endpoint

POST /api/Conversion

### Sample Request

```json
{
  "fromUnit": "kg",
  "toUnit": "gram",
  "value": 1
}
```

### Sample Response

```json
{
  "value": 1,
  "fromUnit": "kg",
  "toUnit": "gram",
  "result": 1000
}
```

## Design Decisions

* Service layer is used to isolate conversion logic.
* Dependency Injection is used for loose coupling.
* Swagger is enabled for API documentation and testing.
* Unit tests are implemented using xUnit.
* The structure allows adding more units and conversion types in the future.
