var builder = WebApplication.CreateBuilder(args); //Initialiserer et nytt objekt av WebapplicationBuilder med metoden CreateBuilder(args)

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddControllersWithViews(); //Metoden gjør at vi kan registere avhengisghetsinjeksjon i MVC og ulike håndteringer, http forespørsler og view til å gjengi side som svar.
builder.AddMySqlDataSource(connectionName: "mysqldb");
var app = builder.Build(); //Bygger webapplikasjonen og returenerer et objekt, hvor app peker på dette objektet.

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) //definerer hvordan applikasjonen svarer på HTTP-forespørsler.
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts(); //Metoden brukes til å legge til en sikkrehetsoversikt til svar for å sikre applikasjonskommuniaksjonen.
}

app.UseHttpsRedirection(); //videre kobler http-forespørsler til https.
app.UseStaticFiles(); //Muligjør visning ac statiskefiler(CSS, Jvscript, bidler etc) fra wwwroot-mappen
app.UseRouting();// Matcher de riktige forespørslene med de riktige kontroller "actions"

app.UseAuthorization();//Gjør at kun autentiserte brukere får tilgang til visse deler av applikasjonen.

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
