# Food Delivery Order Management System

## Project Overview
A full-stack sample application for managing food delivery orders with CRUD operations, dashboard summaries, validation, and a Bootstrap-based Angular UI.

## Architecture
- Backend: ASP.NET Core 8 Web API
- Frontend: Angular 18
- Data: SQLite with Entity Framework Core
- Pattern: Repository + service layer + controllers

## Technology Stack
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Angular 18
- Bootstrap
- Swagger

## Features
- Create, read, update, delete, and search orders
- Update order status
- Summary dashboard with revenue and order counts
- Validation and API error handling

## API Endpoints
- GET /api/orders
- GET /api/orders/{id}
- GET /api/orders/search
- POST /api/orders
- PUT /api/orders/{id}
- PATCH /api/orders/{id}/status
- DELETE /api/orders/{id}
- GET /api/orders/summary

## How to Run Backend
1. cd FoodDelivery.Api
2. dotnet restore
3. dotnet run

## How to Run Angular
1. cd food-delivery-ui
2. npm install
3. ng serve

## Folder Structure
- FoodDelivery.Api/
- food-delivery-ui/
- docs/

## Screenshots Placeholder
Add screenshots of the dashboard and order form here.

## Future Improvements
- Add authentication and role-based access
- Add pagination and filtering improvements
- Add unit and integration tests
