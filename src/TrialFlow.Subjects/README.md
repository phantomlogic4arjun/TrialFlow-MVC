# TrialFlow subject endpoint

Configure `ConnectionStrings:TrialFlowSqlServer` for both the web app and this
worker. For local development, the environment variable
`ConnectionStrings__TrialFlowSqlServer` can provide the SQL Server connection
string.

Run the endpoint setup once with a database account allowed to create tables:

```sh
dotnet run --project src/TrialFlow.Subjects -- --installers
```

This creates the `dbo.Subjects` table and the NServiceBus SQL transport tables,
then exits. Start the subject endpoint and the web app normally; the endpoint
processes create-subject commands from the web app's `POST /api/subjects`
endpoint.
