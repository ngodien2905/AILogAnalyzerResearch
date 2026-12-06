using System.Security.Claims;
using AILogAnalyzerResearch.Components;
using AILogAnalyzerResearch.Data;
using AILogAnalyzerResearch.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var dataProtectionKeysPath = builder.Configuration["DataProtection:KeysPath"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "data-protection-keys");
Directory.CreateDirectory(dataProtectionKeysPath);
builder.Services.AddDataProtection()
    .SetApplicationName("AI-Coding-Research-Log-Analyzer")
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/access-denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var connectionString = builder.Configuration.GetConnectionString("ResearchDb");
builder.Services.AddDbContextFactory<ResearchDbContext>(options =>
{
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        options.UseInMemoryDatabase("ai-log-analyzer-demo");
        return;
    }

    options.UseNpgsql(connectionString, postgres =>
    {
        postgres.MigrationsAssembly(typeof(ResearchDbContext).Assembly.FullName);
        postgres.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
    });
});

builder.Services.AddHttpClient();
builder.Services.AddSingleton<LogImportService>();
builder.Services.AddSingleton<IPasswordHasher<Participant>, PasswordHasher<Participant>>();
builder.Services.AddScoped<ParticipantAccountService>();
builder.Services.AddScoped<ResearchCatalogService>();
builder.Services.AddScoped<ResearchInteractionService>();
builder.Services.AddScoped<ResearchSubmissionService>();
builder.Services.AddScoped<ResearchMetricsService>();
builder.Services.AddScoped<ResearchExportService>();
builder.Services.AddSingleton<IFileStorageService>(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var useSupabase = !string.IsNullOrWhiteSpace(configuration["Supabase:Url"]) &&
                      !string.IsNullOrWhiteSpace(configuration["Supabase:ServiceRoleKey"]);
    return useSupabase
        ? ActivatorUtilities.CreateInstance<SupabaseFileStorageService>(services)
        : ActivatorUtilities.CreateInstance<LocalFileStorageService>(services);
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ResearchDbContext>>();
    await using var db = await database.CreateDbContextAsync();
    if (db.Database.IsRelational())
    {
        if (builder.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        {
            await db.Database.MigrateAsync();
        }
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }

}

var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedHeadersOptions.KnownNetworks.Clear();
forwardedHeadersOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedHeadersOptions);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapPost("/auth/researcher/login", async (HttpContext httpContext, IConfiguration configuration) =>
{
    var form = await httpContext.Request.ReadFormAsync();
    var password = form["password"].ToString();
    var returnUrl = form["returnUrl"].ToString();

    if (!SharedPasswordAuth.IsResearcherPassword(password, configuration))
    {
        var query = string.IsNullOrWhiteSpace(returnUrl)
            ? "/login?mode=researcher&error=1"
            : $"/login?mode=researcher&error=1&ReturnUrl={Uri.EscapeDataString(returnUrl)}";
        return Results.Redirect(query);
    }

    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, "researcher"),
        new Claim(ClaimTypes.Name, SharedPasswordAuth.ResearcherRole),
        new Claim(ClaimTypes.Role, SharedPasswordAuth.ResearcherRole)
    };
    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await httpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity));

    return Results.Redirect(SharedPasswordAuth.NormalizeLocalReturnUrl(returnUrl, SharedPasswordAuth.ResearcherRole));
});

app.MapPost("/auth/participant/register", async (
    HttpContext httpContext,
    ParticipantAccountService accountService) =>
{
    var form = await httpContext.Request.ReadFormAsync();
    var request = new RegisterParticipantRequest(
        form["email"].ToString(),
        form["courseCode"].ToString(),
        form["password"].ToString(),
        form["confirmPassword"].ToString());

    try
    {
        var participant = await accountService.RegisterAsync(request, httpContext.RequestAborted);
        return Results.Redirect($"/login?mode=participant&registered=true&participantCode={Uri.EscapeDataString(participant.ParticipantCode)}");
    }
    catch (ResearchValidationException exception)
    {
        return Results.Redirect($"/participant/register?error={Uri.EscapeDataString(exception.Message)}");
    }
});

app.MapPost("/auth/participant/login", async (
    HttpContext httpContext,
    ParticipantAccountService accountService) =>
{
    var form = await httpContext.Request.ReadFormAsync();
    var returnUrl = form["returnUrl"].ToString();
    var participant = await accountService.AuthenticateAsync(
        new ParticipantLoginRequest(form["email"].ToString(), form["password"].ToString()),
        httpContext.RequestAborted);
    if (participant is null)
    {
        var query = string.IsNullOrWhiteSpace(returnUrl)
            ? "/login?mode=participant&error=1"
            : $"/login?mode=participant&error=1&ReturnUrl={Uri.EscapeDataString(returnUrl)}";
        return Results.Redirect(query);
    }

    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, participant.Id.ToString()),
        new Claim(ClaimTypes.Name, participant.ParticipantCode),
        new Claim(ClaimTypes.Email, participant.Email),
        new Claim(ClaimTypes.Role, SharedPasswordAuth.ParticipantRole)
    };
    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await httpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity));

    return Results.Redirect(SharedPasswordAuth.NormalizeLocalReturnUrl(returnUrl, SharedPasswordAuth.ParticipantRole));
});

app.MapPost("/auth/logout", async (HttpContext httpContext) =>
{
    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/");
});

app.MapGet("/api/submissions/{id:guid}/download", async Task<IResult> (
    Guid id,
    ResearchSubmissionService submissionService,
    CancellationToken cancellationToken) =>
{
    try
    {
        var download = await submissionService.OpenAsync(id, cancellationToken);
        return Results.Stream(
            download.Content,
            download.ContentType,
            download.FileName,
            enableRangeProcessing: true);
    }
    catch (ResearchNotFoundException)
    {
        return Results.NotFound();
    }
})
.RequireAuthorization(policy => policy.RequireRole(SharedPasswordAuth.ResearcherRole));

app.MapGet("/api/exports/research-dataset.csv", async Task<IResult> (
    ResearchExportService exportService,
    CancellationToken cancellationToken) =>
{
    var export = await exportService.CreateCsvAsync(cancellationToken);
    return Results.File(export.Content, export.ContentType, export.FileName);
})
.RequireAuthorization(policy => policy.RequireRole(SharedPasswordAuth.ResearcherRole));

app.MapGet("/api/exports/research-dataset.xlsx", async Task<IResult> (
    ResearchExportService exportService,
    CancellationToken cancellationToken) =>
{
    var export = await exportService.CreateXlsxAsync(cancellationToken);
    return Results.File(export.Content, export.ContentType, export.FileName);
})
.RequireAuthorization(policy => policy.RequireRole(SharedPasswordAuth.ResearcherRole));

app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
