using System.Globalization;
using FakeInfo.Api.Src;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TownRepository>();
builder.Services.AddSingleton<FakeInfoGenerator>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
    options.SerializerOptions.DictionaryKeyPolicy = null;
});

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers.AccessControlAllowOrigin = "*";
    context.Response.Headers["Accept-version"] = "v1";

    if (!HttpMethods.IsGet(context.Request.Method))
    {
        context.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
        await context.Response.WriteAsJsonAsync(new { error = "Incorrect HTTP method" });
        return;
    }

    await next();
});

app.MapGet("/cpr", async (FakeInfoGenerator generator, CancellationToken cancellationToken) =>
{
    var fakePerson = await generator.GenerateFakePersonAsync(cancellationToken);
    return Results.Json(new { CPR = fakePerson.CPR });
});

app.MapGet("/name-gender", async (FakeInfoGenerator generator, CancellationToken cancellationToken) =>
{
    var fakePerson = await generator.GenerateFakePersonAsync(cancellationToken);
    return Results.Json(new
    {
        firstName = fakePerson.FirstName,
        lastName = fakePerson.LastName,
        gender = fakePerson.Gender
    });
});

app.MapGet("/name-gender-dob", async (FakeInfoGenerator generator, CancellationToken cancellationToken) =>
{
    var fakePerson = await generator.GenerateFakePersonAsync(cancellationToken);
    return Results.Json(new
    {
        firstName = fakePerson.FirstName,
        lastName = fakePerson.LastName,
        gender = fakePerson.Gender,
        birthDate = fakePerson.BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
    });
});

app.MapGet("/cpr-name-gender", async (FakeInfoGenerator generator, CancellationToken cancellationToken) =>
{
    var fakePerson = await generator.GenerateFakePersonAsync(cancellationToken);
    return Results.Json(new
    {
        CPR = fakePerson.CPR,
        firstName = fakePerson.FirstName,
        lastName = fakePerson.LastName,
        gender = fakePerson.Gender
    });
});

app.MapGet("/cpr-name-gender-dob", async (FakeInfoGenerator generator, CancellationToken cancellationToken) =>
{
    var fakePerson = await generator.GenerateFakePersonAsync(cancellationToken);
    return Results.Json(new
    {
        CPR = fakePerson.CPR,
        firstName = fakePerson.FirstName,
        lastName = fakePerson.LastName,
        gender = fakePerson.Gender,
        birthDate = fakePerson.BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
    });
});

app.MapGet("/address", async (FakeInfoGenerator generator, CancellationToken cancellationToken) =>
{
    var fakePerson = await generator.GenerateFakePersonAsync(cancellationToken);
    return Results.Json(new { address = fakePerson.Address });
});

app.MapGet("/phone", async (FakeInfoGenerator generator, CancellationToken cancellationToken) =>
{
    var fakePerson = await generator.GenerateFakePersonAsync(cancellationToken);
    return Results.Json(new { phoneNumber = fakePerson.PhoneNumber });
});

app.MapGet("/person", async (HttpContext context, FakeInfoGenerator generator, CancellationToken cancellationToken) =>
{
    var queryValue = context.Request.Query["n"].ToString();
    var n = 1;

    if (!string.IsNullOrWhiteSpace(queryValue))
    {
        n = int.TryParse(queryValue, out var parsedValue) ? Math.Abs(parsedValue) : 0;
    }

    if (n == 0 || n > 100)
    {
        return Results.Json(new { error = "Incorrect GET parameter value" }, statusCode: StatusCodes.Status400BadRequest);
    }

    if (n == 1)
    {
        var fakePerson = await generator.GenerateFakePersonAsync(cancellationToken);
        return Results.Json(fakePerson);
    }

    var fakePersons = new List<FakePerson>(n);
    for (var index = 0; index < n; index++)
    {
        fakePersons.Add(await generator.GenerateFakePersonAsync(cancellationToken));
    }

    return Results.Json(fakePersons);
});

app.MapFallback(() =>
    Results.Json(new { error = "Incorrect API endpoint" }, statusCode: StatusCodes.Status404NotFound));

app.Run();
