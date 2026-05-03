
# InventoryHub – Full‑Stack Capstone Project

InventoryHub is a sample full‑stack inventory management application built using **Blazor WebAssembly** on the front end and **ASP.NET Minimal API** on the back end. The project demonstrates seamless front‑end/back‑end integration, API debugging, structured JSON responses, and performance optimization with Microsoft Copilot assistance.

## Project Structure

```
InventoryHub
├── ClientApp
│   ├── Pages
│   │   └── FetchProducts.razor
│   └── Models
│       └── Product.cs
│
├── ServerApp
│   ├── Program.cs
│   └── Models
│       ├── ProductDto.cs
│       └── CategoryDto.cs
│
└── REFLECTION.md
```

## Features
- Blazor WebAssembly front end
- ASP.NET Minimal API back end
- Structured JSON responses with nested category objects
- CORS support for cross‑origin communication
- Client‑side and server‑side caching for performance
- Clear separation using DTOs

## How to Run

### Back‑End
```bash
cd ServerApp
dotnet run
```

### Front‑End
```bash
cd ClientApp
dotnet run
```

Open the browser at:
```
http://localhost:<client-port>/fetchproducts
```

## API Endpoint

```
GET /api/productlist
```

Returns a list of products with nested category information.

## Copilot Usage
Microsoft Copilot was used throughout the project to:
- Generate integration code
- Debug routing, CORS, and JSON issues
- Suggest DTO and caching optimizations
- Improve maintainability and readability

## Submission
This repository is ready for peer review and final submission.
