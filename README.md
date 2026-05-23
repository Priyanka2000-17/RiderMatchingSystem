# Ride Matching System

## Project Overview

This project is a backend system for a real-time ride matching platform built using ASP.NET Core Web API.

The system allows:
- Drivers to go online
- Drivers to update locations
- Riders to create ride requests
- Backend to match nearest available driver
- Ride status tracking

---

## Tech Stack

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger
- GitHub

---

## Architecture

The project follows layered architecture:

- Controllers
- Services
- Data Layer
- DTOs
- Models

---

## Features

- Driver online/offline management
- Real-time location updates
- Ride request creation
- Nearest driver matching
- Ride status updates
- Swagger API testing

---

## Ride Status Flow

- Searching
- Accept
- DriverArriving
- RideStarted
- Complete
- Cancel
- NoDriverFound

---

## API Endpoints

### Drivers

- POST /api/drivers/{driverId}/online
- POST /api/drivers/{driverId}/location

### Riders

- POST /api/riders
- GET /api/riders

### Ride Requests

- POST /api/riderequests
- GET /api/riderequests/{id}
- PUT /api/riderequests/{id}/status

---

## Scalability Considerations

- Async/await used for non-blocking operations
- Service-based architecture
- Transaction handling added
- Driver availability handling
- Easy to integrate Redis or SignalR later

---

## Assumptions

- Simplified nearest-driver logic used
- One driver can handle one ride at a time
- SQL Server used as primary database

---

## How To Run

1. Clone repository
2. Update connection string
3. Run SQL scripts
4. Run project
5. Open Swagger

---
