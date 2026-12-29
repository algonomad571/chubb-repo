# 29-Dec: Angular + Employee Web API Practice

This folder contains two projects designed to help you practise creating an ASP.NET Core Web API and calling it from Angular:

- **`EmployeeApi/`** — ASP.NET Core Web API (`http://localhost:5150`) with CORS already enabled for Angular and `// TODO:` placeholders inside `Controllers/EmployeesController.cs`.
- **`employee-app/`** — Angular 22 standalone application (`http://localhost:4200`) with **Home**, **Employees**, and **Contact Us** pages.

## Practice Steps

1. Open `EmployeeApi/Controllers/EmployeesController.cs` and complete the TODOs:
   - **TODO 1:** Add the static in-memory `List<Employee>` sample data.
   - **TODO 2:** Return the list from `GET /api/employees`.
   - **TODO 3 (Bonus):** Return a single employee from `GET /api/employees/{id}`.
   - **TODO 4 (Bonus):** Add a new employee in `POST /api/employees`.
2. Start the API:
   ```powershell
   dotnet run --project "29-Dec/EmployeeApi/EmployeeApi.csproj"
   ```
3. Install Angular packages (first time only) and start the frontend:
   ```powershell
   cd "29-Dec/employee-app"
   npm install
   npm start
   ```
4. Open `http://localhost:4200` and click **Employees** to see your API data rendered in the table.
