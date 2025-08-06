Author
Vidhya Rangarajan
This repository is part of my personal learning journey in .NET backend development

Solution Structure

/ProductApi
│
├── /Controllers
│   └── ProductController.cs
│
├── /Models
│   └── Product.cs
│
├── /DTOs
│   └── ProductDTO.cs
│
├── /Services
│   └── ProductService.cs
│
├── /Interfaces
│   └── IProductService.cs
│
├── /Program.cs
└── /csproj

Architecture reference

         Client (Postman, Swagger, Frontend)
                        |
                        v
            +------------------------+
            |   ProductController     |
            |  (Accepts/Returns DTOs) |
            +-----------+------------+
                        |
                        v
           +--------------------------+
           |    IProductService       | <--- Interface
           +--------------------------+
                        |
                        v
           +--------------------------+
           |     ProductService       | <--- Implements business logic
           +--------------------------+
                        |
                        v
           +--------------------------+
           |         Product          | <--- Domain Model (in-memory or DB)
           +--------------------------+


| Method | Endpoint            | Description          |
| ------ | ------------------- | -------------------- |
| GET    | `/api/product`      | Get all products     |
| GET    | `/api/product/{id}` | Get product by ID    |
| POST   | `/api/product`      | Create a new product |
| DELETE | `/api/product/{id}` | Delete a product     |

Goal:
A simple, cleanly structured ASP.NET Core Web API project to demonstrate core concepts like:
- DTOs vs Models
- Service layer abstraction
- RESTful endpoints
- Clean folder organization

Comparison
Compare this to role and responsiblity of a kitchen
Role	      Responsibility
Controller	  Waiter — takes the order
Service	      Kitchen — prepares the food (logic)
Model/DB	   Fridge — stores ingredients (data)

Tech Stack

- NET 6 / 7 / 8
- ASP.NET Core Web API
- C#
- Swagger (OpenAPI) for testing endpoints


Future Ideas

connect to mongodb
Add Entity Framework Core with a database

Use AutoMapper for DTO <-> Model mapping

Implement logging and error handling

Add unit tests for the service layer
