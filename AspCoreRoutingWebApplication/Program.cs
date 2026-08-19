var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddTransient<ITimeService, LongTimeService>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    Console.WriteLine("First middleware start");

    await next.Invoke(context);

    Console.WriteLine("First middleware finish");
});

app.MapGet("/about", () =>
{
    Console.WriteLine("About endpoint");
    return "About Page";
});

//app.MapGet("/employee", (string name, int age) => $"Name: {name}, Age: {age}");

app.MapGet("/employee", ([AsParameters] Employee employee) => $"Name: {employee.Name}, Age: {employee.Age}");

app.MapGet("/", () =>
{
    Console.WriteLine("Home endpoint");
    Employee tom = new("Tommy", 32);
    return tom; //"Home Page";
});

app.Use(async (context, next) =>
{
    Console.WriteLine("Second middleware start");

    await next.Invoke(context);

    Console.WriteLine("Second middleware finish");
});



app.Run();

record Employee(string Name, int Age);

