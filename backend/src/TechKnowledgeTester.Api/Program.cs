using TechKnowledgeTester.Api.Startup;
using TechKnowledgeTester.Business;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDatabase().AddBusinessServices().AddApiServices();

var app = builder.Build();
await app.MigrateDatabaseAsync();
app.UseRequestPipeline();
app.MapApiEndpoints();
await app.RunAsync();

// Lets the integration tests start the app with WebApplicationFactory<Program>.
public partial class Program;
