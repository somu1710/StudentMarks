# 10. Publish and deploy to Azure

Do this last, when you know the app well. You need an
Azure account. Azure resources can cost money, so check
the price and delete them after practice.

The publish step was tested. The pipeline file and the
Azure steps were **not** tested, because they need your
account. The Azure screens can also change.

## Publish on your computer

```
cd backend/StudentMarks.Api
dotnet publish -c Release -o C:\publish
```

This needs Node.js in PATH, because it also builds
React.

One folder comes out:

```
publish
  StudentMarks.Api.dll     the API
  wwwroot                  the React files
```

On your computer there are two programs: Vite and the
API. On the server there is only one: the API also
sends the React files.

## What you create in Azure

| Azure resource | For                    |
| -------------- | ---------------------- |
| App Service    | The app (Linux, .NET 10) |
| SQL Database   | The database           |

Then run `Setup.sql` on the Azure database. Azure does
not allow `USE` and you create the database in the
portal. So remove the lines with `CREATE DATABASE` and
`USE`, connect directly to the new database, and run
the rest.

## Settings in App Service

Add these as environment variables. Two underscores
mean one level in JSON:

| Name                                | Value       |
| ----------------------------------- | ----------- |
| ConnectionStrings__StudentMarksDb   | from Azure  |
| Jwt__Key                            | 32+ random characters |
| Anthropic__ApiKey                   | your key, optional |

**Why here?** The secret is only on the server. It is
not in Git.

## The pipeline

File: `azure-pipelines.yml`

**CI/CD** means: after every push to `main`, a computer
at Azure DevOps does this:

1. Install .NET and Node.js
2. Run the unit tests
3. Build the API and React
4. Send the zip to App Service

If a test fails, it stops. So a broken version never
goes to the users.

To use it:

1. Push the project to Azure Repos or GitHub.
2. In Azure DevOps, create a **service connection** to
   your Azure account.
3. Change the two names at the top of the file.
4. Create a new pipeline and choose this file.

## Before you put it online

- Change all sample passwords. They are in Git.
- Use only made-up student data.

## Interview questions

1. What is CI? What is CD?
2. Why do tests run in the pipeline?
3. Where do production secrets live?
4. What is different between development and production
   in this app?
