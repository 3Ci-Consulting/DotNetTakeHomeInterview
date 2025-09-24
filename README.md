# 3Ci - .NET Take Home Interview

Implement a small ASP.NET Core Web API service to manage orders.

## Entity

* Order
  + ProductName (string, required)
  + Quantity (int, ≥1)
  + UnitPrice (decimal, ≥0)
  + TotalPrice (derived: Quantity * UnitPrice)

## Operations

* HTTP API to create a new order
* HTTP API to retrieve an order by ID

## Database

The solution must leverage a database. It is acceptable for the data to only live for the duration of the running application (using Entity Framework In-Memory database).

## Testing

* Unit tests for the service
* Unit tests for the controller
* One integration test for the full create and get order flow

## Validation

* ProductName required
* Quantity >= 1
* UnitPrice >= 0

Return appropriate error for invalid input

## Guidelines

* Focus on clarity, correctness and testability
* Timebox: Aim for ~1-1.5 hours
* You are allowed to use AI

## Getting Started

1. Implement the Order model in `Models/Order.cs`
2. Create DTOs for request/response in the `DTOs` folder
3. Set up the database context in `Data/OrderContext.cs`
4. Implement the service interface and implementation in the `Services` folder
5. Create the API controller in `Controllers/OrdersController.cs`
6. Write comprehensive tests in the `Tests` folder

## Running the Application

```bash
dotnet restore
dotnet run
```

## Running Tests

```bash
dotnet test
```

## API Endpoints (to implement)

* POST `/api/orders` - Create a new order
* GET `/api/orders/{id}` - Get order by ID

The API documentation will be available at `/swagger` when running the application.

## Project Structure

```
DotNetTakeHomeInterview/
├── Models/
│   └── Order.cs                    # TODO: Implement Order entity
├── DTOs/
│   ├── CreateOrderRequest.cs       # TODO: Implement request DTO
│   └── OrderResponse.cs            # TODO: Implement response DTO
├── Data/
│   └── OrderContext.cs             # TODO: Implement EF context
├── Services/
│   ├── IOrderService.cs            # TODO: Define service interface
│   └── OrderService.cs             # TODO: Implement service
├── Controllers/
│   └── OrdersController.cs         # TODO: Implement API controller
├── Tests/
│   ├── OrderServiceTests.cs        # TODO: Write service tests
│   ├── OrdersControllerTests.cs    # TODO: Write controller tests
│   └── IntegrationTests.cs         # TODO: Write integration tests
├── Program.cs                      # Basic setup provided
├── DotNetTakeHomeInterview.csproj  # Dependencies configured
└── README.md                       # This file
```