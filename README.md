# DAE-GradWork-2627

Code repository for my DAE grad work experiment. In this experiment, I created 3 API's that each connect to a common database. These API's have a couple of endpoints for GET and POST workloads.
The APIs time their various operations and attach them to the request using response headers.
These APIs are then used in a Unity client, where we can then run over the endpoints to gather various metrics and draw conclusions.

There are various projects in this repository:

- An ASP.NET Core API, using entity framework
- A FastAPI API, using sqlalchemy
- A Fastify API
- A Unity client which can send requests to these API's via Unity webrequests.
- A data folder containing experiment output and a python notebook with processed data

## ASP.NET CORE API & Database

This project will need to be ran first, as it contains the models & migrations to set up the needed database using Entity framework core on a MSSQL localDb.
In the appsettings.json file, change the dbconnection string to your local instance of an MSSQL localDB

```csharp
"dbconnection": "Data Source=LOCALDBINSTANCEHERE;Database=DATABASENAMEHERE;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0"
```

If that is set up correctly, you can then run an Entity Framework migration using the package manager console:

```powershell
Update-Database
```

The datasbase tables should now be set up correctly to run the project. To run the project (and allow local network connections), use this command in the package manager console:

```powershell
dotnet run --urls "http://0.0.0.0:7267"
```

## FastAPI

To run this project, you will need to create a virtual python environment first:

```powershell
# Create a virtual environment 
python -m venv venv

# Activate the virtual environment
# on Windows
venv\Scripts\activate

# on macOS and Linux
source venv/bin/activate
```

Once activated, you should be able to install the requirements using the requirements.txt file:

```powershell
pip install -r requirements.txt
```

Just like in the ASP project, in the database.py file, change the connection string to match your setup:

```python
odbc_string = (
    "DRIVER={ODBC Driver 18 for SQL Server};"
    "SERVER=LOCALDBINSTANCEHERE;"
    "DATABASE=DATABASENAMEHERE;"
    "Trusted_Connection=yes;"
    "Encrypt=yes;"
    "TrustServerCertificate=no;"
)
```

In the activated environment, you can then run the project via uvicorn:

```powershell
# Use --reload if you intend to make changes while the API is running
# Use --host 0.0.0.0 if you want to enable local network access
uvicorn main:app 
```

## Fastify

To run this project, you will first need to install all the npm packages from package.json into the project folder using node:

```bash
npm install
```

Just like in the ASP/FastAPI projects, change the database connection string in database.js to match your setup:

```javascript
const SQLSERVER_CONNECTION_STRING =
    "Driver={ODBC Driver 18 for SQL Server};" +
    "Server=LOCALDBINSTANCEHERE;" +
    "Database=DATABASENAMEHERE;" +
    "Trusted_Connection=yes;" +
    "Encrypt=yes;" +
    "TrustServerCertificate=no;";
```

```bash
npm run dev
```
