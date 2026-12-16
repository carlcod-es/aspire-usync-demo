# Setup

The project was created with the following

```
# Ensure we have the version specific Umbraco templates
dotnet new install Umbraco.Templates@17.9.0 --force

# Create solution/project
dotnet new sln --name "uscTest"
dotnet new umbraco --force -n "uscTest"   --friendly-name "Administrator" --email "admin@example.com" --password "1234567890" --development-database-type SQLite
dotnet sln add "uscTest"


#Add starter kit
dotnet add "uscTest" package clean --version 7.0.8

dotnet run --project "uscTest"
```