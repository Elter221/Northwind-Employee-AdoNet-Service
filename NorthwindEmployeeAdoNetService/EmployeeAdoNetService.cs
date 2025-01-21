using Microsoft.Data.Sqlite;
using System;
using System.Data.SqlTypes;

namespace NorthwindEmployeeAdoNetService;

/// <summary>
/// A service for interacting with the "Employees" table using ADO.NET.
/// </summary>
public sealed class EmployeeAdoNetService
{
    private readonly DbProviderFactory dbFactory;
    private readonly string connectionString;
    /// <summary>
    /// Initializes a new instance of the <see cref="EmployeeAdoNetService"/> class.
    /// </summary>
    /// <param name="dbFactory">The database provider factory used to create database connection and command instances.</param>
    /// <param name="connectionString">The connection string used to establish a database connection.</param>
    /// <exception cref="ArgumentNullException">Thrown when either <paramref name="dbFactory"/> or <paramref name="connectionString"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="connectionString"/> is empty or contains only white-space characters.</exception>
    public EmployeeAdoNetService(DbProviderFactory dbFactory, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(nameof(dbFactory));
        if (String.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentException("Cant be null or empty");
        }
        this.dbFactory = dbFactory;
        this.connectionString = connectionString;
    }

    /// <summary>
    /// Retrieves a list of all employees from the Employees table of the database.
    /// </summary>
    /// <returns>A list of Employee objects representing the retrieved employees.</returns>
    public IList<Employee> GetEmployees()
    {
        List<Employee> employees = new List<Employee>();
        using (var connection = this.dbFactory.CreateConnection())
        {
            connection!.ConnectionString = connectionString;
            using var command = connection.CreateCommand();
            connection.Open();
            command.CommandText = "Select * From Employees";

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Employee employee = CreateEmployee(reader);
                    employees.Add(employee);

                }
            }
        }
        return employees;
    }


    /// <summary>
    /// Retrieves an employee with the specified employee ID.
    /// </summary>
    /// <param name="employeeId">The ID of the employee to retrieve.</param>
    /// <returns>The retrieved an <see cref="Employee"/> instance.</returns>
    /// <exception cref="EmployeeServiceException">Thrown if the employee is not found.</exception>
    public Employee GetEmployee(long employeeId)
    {
        using var connection = this.dbFactory.CreateConnection();
        connection!.ConnectionString = connectionString;
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "Select * From Employees Where EmployeeID = $EmployeeID";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "$EmployeeID";
        parameter.Value = employeeId;
        command.Parameters.Add(parameter);
        using var reader = command.ExecuteReader();
        reader.Read();
        if (!reader.HasRows)
        {
            throw new EmployeeServiceException("Employee not found.");
        }
        return CreateEmployee(reader);
    }
    /// <summary>
    /// Adds a new employee to Employee table of the database.
    /// </summary>
    /// <param name="employee">The  <see cref="Employee"/> object containing the employee's information.</param>
    /// <returns>The ID of the newly added employee.</returns>
    /// <exception cref="EmployeeServiceException">Thrown when an error occurs while adding the employee.</exception>
    public long AddEmployee(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee, nameof(employee));

        using var connection = this.dbFactory.CreateConnection();
        connection!.ConnectionString = connectionString;
        using var command = connection.CreateCommand();
        command.CommandText = "Insert Into Employees (EmployeeID, LastName, FirstName, Title, TitleOfCourtesy, BirthDate, HireDate, Address, City, Region, PostalCode, Country, HomePhone, Extension, Notes, ReportsTo, PhotoPath) " +
            "Values ($EmployeeID, $LastName, $FirstName, $Title, $TitleOfCourtesy, $BirthDate, $HireDate, $Address, $City, $Region, $PostalCode, $Country, $HomePhone, $Extension, $Notes, $ReportsTo, $PhotoPath)";

        AddParameter(command, "$EmployeeID", employee.Id);
        AddParameter(command, "$LastName", employee.LastName == null ? DBNull.Value : employee.LastName);
        AddParameter(command, "$FirstName", employee.FirstName == null ? DBNull.Value : employee.FirstName);
        AddParameter(command, "$Title", employee.Title == null ? DBNull.Value : employee.Title);
        AddParameter(command, "$TitleOfCourtesy", employee.TitleOfCourtesy == null ? DBNull.Value : employee.TitleOfCourtesy);
        AddParameter(command, "$BirthDate", employee.BirthDate.HasValue ? employee.BirthDate : DBNull.Value);
        AddParameter(command, "$HireDate", employee.HireDate.HasValue ? employee.HireDate : DBNull.Value);
        AddParameter(command, "$Address", employee.Address == null ? DBNull.Value : employee.Address);
        AddParameter(command, "$City", employee.City == null ? DBNull.Value : employee.City);
        AddParameter(command, "$Region", employee.Region == null ? DBNull.Value : employee.Region);
        AddParameter(command, "$PostalCode", employee.PostalCode == null ? DBNull.Value : employee.PostalCode);
        AddParameter(command, "$Country", employee.Country == null ? DBNull.Value : employee.Country);
        AddParameter(command, "$HomePhone", employee.HomePhone == null ? DBNull.Value : employee.HomePhone);
        AddParameter(command, "$Extension", employee.Extension == null ? DBNull.Value : employee.Extension);
        AddParameter(command, "$Notes", employee.Notes == null ? DBNull.Value : employee.Notes);
        AddParameter(command, "$ReportsTo", employee.ReportsTo.HasValue ? (object)employee.ReportsTo.Value : DBNull.Value);
        AddParameter(command, "$PhotoPath", employee.PhotoPath == null ? DBNull.Value : employee.PhotoPath);

        try
        {
            connection.Open();
            command.ExecuteNonQuery();
            return employee.Id;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            return employee.Id;
        }
        catch (Exception)
        {
            throw new EmployeeServiceException("Inserting an employee failed.");
        }
    }

    /// <summary>
    /// Removes an employee from the the Employee table of the database based on the provided employee ID.
    /// </summary>
    /// <param name="employeeId">The ID of the employee to remove.</param>
    /// <exception cref="EmployeeServiceException"> Thrown when an error occurs while attempting to remove the employee.</exception>
    public void RemoveEmployee(long employeeId)
    {
        try
        {
            using var connection = this.dbFactory.CreateConnection();
            connection!.ConnectionString = connectionString;
            using var command = connection.CreateCommand();
            command.CommandText = "Delete From Employees Where EmployeeID = $EmployeeID";
            var parameter = command.CreateParameter();
            parameter.ParameterName = "$EmployeeID";
            parameter.Value = employeeId;
            command.Parameters.Add(parameter);
            connection.Open();
            command.ExecuteNonQuery();
        }
        catch (Exception)
        {
            throw new EmployeeServiceException();
        }
    }

    /// <summary>
    /// Updates an employee record in the Employee table of the database.
    /// </summary>
    /// <param name="employee">The employee object containing updated information.</param>
    /// <exception cref="EmployeeServiceException">Thrown when there is an issue updating the employee record.</exception>
    public void UpdateEmployee(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee, nameof(employee));

        using var connection = this.dbFactory.CreateConnection();
        connection!.ConnectionString = connectionString;
        using var command = connection.CreateCommand();

        command.CommandText = @"UPDATE Employees SET 
            LastName = $LastName, 
            FirstName = $FirstName, 
            Title = $Title, 
            TitleOfCourtesy = $TitleOfCourtesy, 
            BirthDate = $BirthDate, 
            HireDate = $HireDate, 
            Address = $Address, 
            City = $City, 
            Region = $Region, 
            PostalCode = $PostalCode, 
            Country = $Country, 
            HomePhone = $HomePhone, 
            Extension = $Extension, 
            Notes = $Notes, 
            ReportsTo = $ReportsTo, 
            PhotoPath = $PhotoPath 
            WHERE EmployeeID = $Id;";

        AddParameter(command, "$Id", employee.Id);
        AddParameter(command, "$LastName", employee.LastName == null ? DBNull.Value : employee.LastName);
        AddParameter(command, "$FirstName", employee.FirstName == null ? DBNull.Value : employee.FirstName);
        AddParameter(command, "$Title", employee.Title == null ? DBNull.Value : employee.Title);
        AddParameter(command, "$TitleOfCourtesy", employee.TitleOfCourtesy == null ? DBNull.Value : employee.TitleOfCourtesy);
        AddParameter(command, "$BirthDate", employee.BirthDate.HasValue ? employee.BirthDate : DBNull.Value);
        AddParameter(command, "$HireDate", employee.HireDate.HasValue ? employee.HireDate : DBNull.Value);
        AddParameter(command, "$Address", employee.Address == null ? DBNull.Value : employee.Address);
        AddParameter(command, "$City", employee.City == null ? DBNull.Value : employee.City);
        AddParameter(command, "$Region", employee.Region == null ? DBNull.Value : employee.Region);
        AddParameter(command, "$PostalCode", employee.PostalCode == null ? DBNull.Value : employee.PostalCode);
        AddParameter(command, "$Country", employee.Country == null ? DBNull.Value : employee.Country);
        AddParameter(command, "$HomePhone", employee.HomePhone == null ? DBNull.Value : employee.HomePhone);
        AddParameter(command, "$Extension", employee.Extension == null ? DBNull.Value : employee.Extension);
        AddParameter(command, "$Notes", employee.Notes == null ? DBNull.Value : employee.Notes);
        AddParameter(command, "$ReportsTo", employee.ReportsTo.HasValue ? (object)employee.ReportsTo.Value : DBNull.Value);
        AddParameter(command, "$PhotoPath", employee.PhotoPath == null ? DBNull.Value : employee.PhotoPath);

        try
        {
            GetEmployee(employee.Id);
            connection.Open();
            var rowsAffected = command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw new EmployeeServiceException("Employees is not updated.", ex);
        }
    }

    private static Employee CreateEmployee(DbDataReader reader)
    {
        var id = reader.GetInt32("EmployeeID");
        var employee = new Employee(id)
        {
            LastName = reader.GetString("LastName"),
            FirstName = reader.GetString("FirstName"),
            Title = reader["Title"] is not DBNull ? reader.GetString("Title") : null,
            TitleOfCourtesy = reader["TitleOfCourtesy"] is not DBNull ? reader.GetString("TitleOfCourtesy") : null,
            BirthDate = reader["BirthDate"] is not DBNull ? reader.GetDateTime("BirthDate") : (DateTime?)null,
            HireDate = reader["HireDate"] is not DBNull ? reader.GetDateTime("HireDate") : (DateTime?)null,
            Address = reader["Address"] is not DBNull ? reader.GetString("Address") : null,
            City = reader["City"] is not DBNull ? reader.GetString("City") : null,
            Region = reader["Region"] is not DBNull ? reader.GetString("Region") : null,
            PostalCode = reader["PostalCode"] is not DBNull ? reader.GetString("PostalCode") : null,
            Country = reader["Country"] is not DBNull ? reader.GetString("Country") : null,
            HomePhone = reader["HomePhone"] is not DBNull ? reader.GetString("HomePhone") : null,
            Extension = reader["Extension"] is not DBNull ? reader.GetString("Extension") : null,
            PhotoPath = reader["PhotoPath"] is not DBNull ? reader.GetString("PhotoPath") : null,
            Notes = reader["Notes"] is not DBNull ? reader.GetString("Notes") : null,
            ReportsTo = reader["ReportsTo"] is not DBNull ? reader.GetInt32("ReportsTo") : (int?)null
        };
        return employee;
    }

    private static void AddParameter(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}