# thermometer

A C# Windows Forms application for converting Celsius to Fahrenheit temperatures with enhanced error handling and input validation.

## Features

- **Temperature Conversion**: Convert Celsius to Fahrenheit with precise calculation
- **Input Validation**: Comprehensive validation for numeric input
- **Error Handling**: Robust exception handling with user-friendly error messages
- **Range Checking**: Validates temperature within reasonable limits (-273.15¢XC to 1000¢XC)
- **Debug Console**: Built-in console window for debugging and monitoring
- **User Experience**: Focus management and input selection for better usability

## Technical Details

- **Framework**: .NET 8
- **Language**: C# 12.0
- **UI**: Windows Forms
- **Architecture**: Event-driven with proper error handling

## How to Use

1. Enter a Celsius temperature in the input field
2. Click the Convert button
3. View the converted Fahrenheit temperature in the result field

## Error Handling

The application includes comprehensive error handling for:
- Empty input validation
- Non-numeric input detection
- Temperature range validation
- Overflow exception handling
- General exception management

## Development

Built with Visual Studio using modern C# practices and .NET 8 features.