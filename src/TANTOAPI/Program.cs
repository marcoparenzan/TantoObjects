using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TANTOAPI.Components;
using TANTODDD;
using TANTODTO;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add OpenAPI and API services
builder.Services.AddOpenApi();
builder.Services.AddDbContext<PersonAggregateRoot>(options =>
    options.UseInMemoryDatabase("PersonDatabase"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Map OpenAPI and Scalar
app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options
        .WithTitle("Person API")
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
});

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Minimal API endpoints
app.MapGet("/api/person/{fullName}", (HttpContext ctx, PersonAggregateRoot context, string fullName) =>
{
    var person = context.Find(fullName);
    if (person == null)
    {
        return Results.NotFound(new { message = $"Person '{fullName}' not found" });
    }
    return Results.Ok<PersonDTO>(person);
})
.WithName("GetPersonByFullName")
.WithTags("Person")
.Produces<PersonDTO>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithOpenApi();

app.MapPost("/api/person", (PersonCreateRequest request, PersonAggregateRoot context) =>
{
    var personId = context.SetPerson(request.FirstName, request.LastName);
    var person = context.Find($"{request.FirstName} {request.LastName}");
    return Results.Created($"/api/person/{request.FirstName} {request.LastName}", person);
})
.WithName("CreatePerson")
.WithTags("Person")
.Produces<PersonDTO>(StatusCodes.Status201Created)
.WithOpenApi();

app.Run();

// Request model for creating a person
record PersonCreateRequest(string FirstName, string LastName);

