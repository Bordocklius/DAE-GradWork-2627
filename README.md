# DAE-GradWork-2627
Code repository for my DAE grad work experiment. In this experiment, I created 3 API's that each connect to a common database. These API's have a couple of endpoints for GET and POST workloads.
The APIs time their various operations and attach them to the request using response headers.
These APIs are then used in a Unity client, where we can then run over the endpoints to gather various metrics and draw conclusions.

There are various projects in this repository:
- An ASP.NET Core API, using entity framework
- A FastAPI API, using sqlalchemy
- A Fastify API
- A Unity client which can send requests to these API's via Unity webrequests.

# ASP.NET CORE API & Database
This project will need to be ran first, as it contains the models & migrations to set up the needed database using Entity framework core on a MSSQL localDb.

# FastAPI 
To run this project, you will need to create a virtual python environment first:
```
# Create a virtual environment 
python -m venv venv

# Activate the virtual environment
# on Windows
venv\Scripts\activate

# on macOS and Linux
source venv/bin/activate
```

Once activated, you should be able to install the requirements using the requirements.txt file:
```
pip install -r requirements.txt
```

In the activated environment, you can then run the project via uvicorn:
```
# Use --reload if you intend to make changes while the API is running
# Use -- host 0.0.0.0 if you want to enable local network access
uvicorn main:app 
```