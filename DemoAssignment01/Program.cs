var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var app = builder.Build();

#region mapget

//app.MapGet("/", () => "Hello World!");

//app.MapGet("/bassel", () => "hello bassel");

//app.MapGet("/{name}", async context =>
//{
//    var name = context.GetRouteValue("name");
//   await context.Response.WriteAsync($"hello {name}");
//});



#endregion

#region mapcontroll

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Movies}/{action=Index}/{id?}/{name}"
//);

app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action}/{id?}/{name?}",
    defaults: new {controller="Home",action="index" } 

);
#endregion
app.Run();
