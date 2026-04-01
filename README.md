# Bug Management Dashboard

A professional, full-stack Bug Tracking system built with clean architecture using .NET 8 and React.

## 🚀 Quick Start (Recommended)

Since this project uses **Docker**, you can start the entire stack (Backend, Frontend, and Database) with a single command. You do **not** need to install .NET or MySQL on your computer.

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed and running.

### How to Run
1. Open your terminal in the project root directory.
2. Run the following command:
   ```bash
   docker-compose up --build
   ```
3. Once the containers are running:
   - **Frontend Dashboard:** [http://localhost:3000](http://localhost:3000)
   - **Backend API (Swagger):** [http://localhost:5000/swagger](http://localhost:5000/swagger)

---

## 🛠️ Tech Stack
- **Backend:** .NET 8 Web API
  - **Architecture:** Clean Architecture (Core, Application, Infrastructure, Api)
  - **ORM:** Entity Framework Core
  - **DB:** MySQL 8.0
- **Frontend:** React + Vite
  - **UI Library:** Bootstrap 5 (with React-Bootstrap)
  - **Icons:** React Icons
  - **HTTP Client:** Axios
- **DevOps:** Docker & Docker Compose

---

## 📂 Project Structure

### Backend (`BugTracker.Backend/`)
- **BugTracker.Core:** Domain entities and repository interfaces.
- **BugTracker.Application:** Business logic, DTOs, and service interfaces.
- **BugTracker.Infrastructure:** Data access implementation (EF Core, Repositories).
- **BugTracker.Api:** Controllers, Middleware, and API configuration.

### Frontend (`bug-tracker-ui/`)
- **src/api:** API service for backend communication.
- **src/components:** Reusable UI components (Table, Modal, Badges).
- **App.jsx:** Main dashboard logic and state management.

---

## 📝 Features
- **Full CRUD:** Create, Read, Update, and Delete bugs.
- **Search:** Real-time search by title or description.
- **Filtering:** Filter bugs by status (Open, In Progress, etc.).
- **Responsive Design:** Works on all screen sizes.
- **Global Error Handling:** Consistent error responses from the backend.
- **Auto-DB Creation:** The database and tables are created automatically on the first run.

---

## ⚙️ Manual Setup (Optional)
If you prefer to run it without Docker, you will need .NET 8 SDK and MySQL installed.
1. Update the `DefaultConnection` in `BugTracker.Api/appsettings.json` to point to your local MySQL.
2. In `BugTracker.Backend/`, run: `dotnet run --project BugTracker.Api`
3. In `bug-tracker-ui/`, run: `npm install` then `npm run dev`
