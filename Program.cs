using System;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 1. A simple payroll calculation service logic
var calculateNetPay = (decimal gross) => gross * 0.75m; // Simple 25% tax rule

// 2. A Minimal API Endpoint (Maps directly to @PostMapping in Spring Boot)
app.MapPost("/api/payroll/calculate", (PayrollRequest request) =>
{
    // Business logic validation
    if (request.HoursWorked < 0 || request.HourlyRate < 0)
    {
        return Results.BadRequest("Hours and rates must be positive.");
    }

    decimal grossPay = request.HoursWorked * request.HourlyRate;
    decimal netPay = calculateNetPay(grossPay);

    var receipt = new PayrollReceipt(
        Guid.NewGuid().ToString(),
        request.EmployeeId,
        grossPay,
        netPay,
        DateTime.UtcNow
    );

    // Return an HTTP 200 with the JSON payload
    return Results.Ok(receipt);
});

app.Run();

// ====================================================================
// 3. TYPE DECLARATIONS MUST GO AT THE BOTTOM OF A TOP-LEVEL FILE
// ====================================================================
public record PayrollRequest(string EmployeeId, decimal HoursWorked, decimal HourlyRate);
public record PayrollReceipt(string TransactionId, string EmployeeId, decimal GrossPay, decimal NetPay, DateTime ProcessedAt);

/*
curl -X POST http://localhost:5281/api/payroll/calculate \
     -H "Content-Type: application/json" \
     -d '{"EmployeeId": "EMP-104", "HoursWorked": 40.0, "HourlyRate": 35.50}'
*/