using FieldGuide.Api.Data;
using FieldGuide.Api.Infrastructure;
using FieldGuide.Api.Services;
using FieldGuide.Core.Time;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.IncludeFields = true);

builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton<IProcedureRepository>(_ =>
    new ProcedureRepository(builder.Configuration.GetConnectionString("FieldGuide")));

var app = builder.Build();

Db.Init();
ServiceLocator.Provider = app.Services;
SessionManager.Instance.Start();
EvidenceUploadQueue.Start();

app.MapControllers();
app.MapGet("/health", () => Results.Ok("ok"));

app.Run();

public partial class Program { }
