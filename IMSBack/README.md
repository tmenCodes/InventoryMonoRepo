# Inventory Management System
![build](https://github.com/think-small/IMS/actions/workflows/dotnet.yml/badge.svg)  

Deployed dev environment [https://ims-dev.up.railway.app/api/Departments](https://ims-dev.up.railway.app/api/Departments)
## API Development Setup
1. Clone the repository to your dev computer.  
    a. Navigate to the desired directory where you want the repository to reside locally.  
    b. Run the following command: ```git clone https://github.com/think-small/IMS.git```
2. Download necessary packages/programs. These include the following:  
    a. [PostgreSQL for Windows](https://www.postgresql.org/download/windows/) - PostgreSQL will be used for all database needs.  
    b. [pgAdmin 4 for Windows](https://www.pgadmin.org/download/pgagent-windows/) - this is required for administration of all Postgres databases.  
3. Create a login for pgAdmin; these credentials will be needed on the next step.
    a. Use the default user 'postgres'
    b. Create a unique password
4. In VisualStudio, create Environment Variables for both the IMSDb and IMSDbProjections databases.
    a. Open the Solution Explorer.  
    b. Right click on the "IMS.API" project and select the "Properties" options.  
    c. If using VisualStudio 2022, find the "Debug" section. Under the "General" subsection, click on the "Open debug launch profiles UI" link.  
    d. Select the "IMS.API" option in the left panel.
    e. In the field for "Environment Variables" you need to create two new entries. Note that you need to escape ```=``` characters with a forward slash (```/```).
      * ```ConnectionStrings__IMSConnectionString=Server/=localhost;Port/=5432;Database/=IMSDb;User Id/=postgres;Password/={YOUR_PASSWORD_GOES_HERE}```  
      * ```ConnectionStrings__IMSProjectionsConnectionString=Server/=localhost;Port/=5432;Database/=IMSDbProjections;User Id/=postgres;Password/={YOUR_PASSWORD_GOES_HERE}```
    f. Or skip e and edit `ConnectionStrings` in `src/IMS.API/appsettings.json` (defaults to `localhost:5433`, user `postgres`). Environment variables from e override `appsettings.json`. Connection strings in `launchSettings.json` outside `environmentVariables` are ignored.

5. Apply Entity Framework Core migrations to each database.
    * open the Package Manager Console in Visual Studio. Ensure the default project is set to "IMS.API"
    * use `update-database -Context IMSDbContext` to update the IMSDb database.
    * use `update-database -Context IMSDbProjectionsContext` to update the IMSDbProjections database.  
_**Note: for all migration-related commands, devs will need to include the `-Context {DbContextName}` flag. This is because we use multiple DbContexts for multiple databases.**_
# example 

## Local API Setup For Frontend Developers
Given how involved setup is for API development, frontend developers will be able to use a docker image to run the latest version of the API.
1. Clone the repository to your dev computer. The key file you need is the docker-compose.yml file.    
    a. Navigate to the desired directory where you want the repository to reside locally.  
    b. Run the following command: ```git clone https://github.com/think-small/IMS.git```
2. Get a copy of the .env file from Barry or Tony. This file needs to be placed in the same directory as the docker-compose.yml file.
3. Download a copy of [Docker Desktop](https://www.docker.com/products/docker-desktop/).
3. From the root of the repository, run the following command in a cmd window: ```docker-compose --build```.
