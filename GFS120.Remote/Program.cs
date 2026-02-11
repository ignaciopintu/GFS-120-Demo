using GFS120.Remote.Services;
using Microsoft.AspNetCore.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<Gfs120Service>();
builder.Services.AddHostedService(provider => provider.GetRequiredService<Gfs120Service>());

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseDefaultFiles();
app.UseStaticFiles();

// API Endpoints
app.MapGet("/api/status", (Gfs120Service service) =>
{
    // Return status JSON
    var response = new 
    {
        estado = service.LblEstado,
        total = service.TotalImporte.ToString("N0"),
        piezas = service.TotalPiezas.ToString(),
        detalles = new[]
        {
            new { den = "10000", cant = service.Piezas10000, imp = service.Piezas10000 * 10000 },
            new { den = "20000", cant = service.Piezas20000, imp = service.Piezas20000 * 20000 },
            new { den = "2000", cant = service.Piezas2000, imp = service.Piezas2000 * 2000 },
            new { den = "1000", cant = service.Piezas1000, imp = service.Piezas1000 * 1000 },
            new { den = "500", cant = service.Piezas500, imp = service.Piezas500 * 500 },
            new { den = "200", cant = service.Piezas200, imp = service.Piezas200 * 200 },
            new { den = "100", cant = service.Piezas100, imp = service.Piezas100 * 100 },
            new { den = "50", cant = service.Piezas50, imp = service.Piezas50 * 50 },
            new { den = "20", cant = service.Piezas20, imp = service.Piezas20 * 20 }
        }
    };
    return Results.Ok(response);
});

app.MapGet("/api/debug-packet", (Gfs120Service service) =>
{
    var packet = service.LastPacket.Take(service.LastPacketLength).Select((val, idx) => new 
    { 
        index = idx, 
        valor = val, 
        ascii = (val >= 32 && val <= 126) ? ((char)val).ToString() : "?" 
    });
    
    return Results.Ok(new { packet, length = service.LastPacketLength });
});

app.MapGet("/api/debug-conteo", (Gfs120Service service) =>
{
    var conteo = service.ConteoArray.Select((val, idx) => new 
    { 
        index = idx, 
        valor = val, 
        ascii = (val >= 32 && val <= 126) ? ((char)val).ToString() : "?" 
    });
    
    return Results.Ok(new { conteo });
});

app.MapPost("/api/start", (Gfs120Service service) =>
{
    service.SendStartCount();
    return Results.Ok(new { status = "OK" });
});

app.MapPost("/api/reset", (Gfs120Service service) =>
{
    service.SendReset();
    return Results.Ok(new { status = "OK" });
});

app.MapPost("/api/mode-mix", (Gfs120Service service) =>
{
    service.SetModeMIX();
    return Results.Ok(new { status = "OK", mode = "MIX" });
});

app.MapPost("/api/mode-cnt", (Gfs120Service service) =>
{
    service.SetModeCNT();
    return Results.Ok(new { status = "OK", mode = "CNT" });
});

app.MapPost("/api/clear", (Gfs120Service service) =>
{
    service.ResetCounters(); // Logic to clear local vars
    // Also send clear machine command if needed (SendReset handles generic clear, but frm120 had SendClearMachine which was just SendReset "010")
    service.SendReset(); 
    return Results.Ok(new { status = "OK" });
});

// Run the app (Listen on all interfaces, port 8080)
app.Run("http://*:8080");
