using Api.Responses;
using Api.ViewsProcess.Authorize;
using Core.Enumerations;
using Core.HubConfig;
using Core.Options;
using Infrastructure.Extensions;
using Infrastructure.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;
using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

var defaultCulture = new CultureInfo("es-MX");
CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { defaultCulture };
    options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(defaultCulture);
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});
var config = builder.Configuration;

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 209715200;
});

builder.Services.AddControllers(options =>
{
    //options.Filters.Add<GlobalExceptionFilter>();
    //options.Filters.Add<SoportarCorsAttribute>();
    
});

builder.Services.AddEndpointsApiExplorer();
// Agregamos Swagger
builder.Services.AddSwaggerGen();

// Configuraci�n de opciones
builder.Services.AddOptions(config);

builder.Services.AddSwaggerGen(c =>
{
    c.DocumentFilter<SwaggerDocumentFilter>();
});

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

// Agregamos mapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

IOptions<ParametrosOptions> tmp = builder.Services.BuildServiceProvider().GetService<IOptions<ParametrosOptions>>();
bool HabilitarJWT = tmp.Value.HabilitarJWT ?? false;

// Configuraci�n para la conexi�n a la Base de Datos
builder.Services.AddDbContexts(config);

// Configuraci�n para la Autenticaci�n (JWT)
//claves_eguimiento_token: seguimientotokenasdf644654sdaf6
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    //options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;    

})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, // Validar el Emisor
        ValidateAudience = true, // Validar la audiencia
        ValidateLifetime = true, // Validar el tiempo de vida del token
        ValidateIssuerSigningKey = true, // Validar la firma del emisor
        ValidIssuer = config["Authentication:Issuer"],
        ValidAudience = config["Authentication:Audience"],
        //IssuerSigningKey = null // new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Authentication:SecretKey"]))
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Authentication:SecretKey"]))
    };
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = (context) =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.HttpContext.Items.Add("TipoError", "Expired");
            }
            else
            {
                context.HttpContext.Items.Add("TipoError", "Invalid");
            }

            return Task.CompletedTask;
        },
        OnChallenge = async (context) =>
        {
            int codigoResponse = 401;
            string error = "";

            // this is a default method
            // the response statusCode and headers are set here
            context.HandleResponse();

            if (HabilitarJWT)
            {
                // AuthenticateFailure property contains
                // the details about why the authentication has failed
                if (context.AuthenticateFailure != null)
                {
                    if (context.HttpContext.Items.ContainsKey("TipoError"))
                    {
                        string tipoError = context.HttpContext.Items["TipoError"].ToString();

                        // AuthenticateFailure property contains
                        // the details about why the authentication has failed
                        if (tipoError.Equals("Expired"))
                        {
                            error = "La sesi�n del usuario est� vencida, por favor ingrese de nuevo al sistema";
                            codigoResponse = (int)HttpStatusCode.Forbidden;
                        }
                        else if (tipoError.Equals("Invalid"))
                        {
                            error = "La autenticaci�n del usuario es inv�lida";
                            codigoResponse = (int)HttpStatusCode.Unauthorized;
                        }

                        // Write to the response in any way you wish
                        context.Response.StatusCode = codigoResponse;
                        context.Response.Headers.Append("WWW-Authenticate", $"Bearer error='{context.Error}'");

                        // we can write our own custom response content here
                        var response = ErrorResponse.GetErrorDescripcion(false, error, context.ErrorDescription, codigoResponse);
                        await context.Response.WriteAsJsonAsync(response);
                    }
                    else
                    {
                        // Write to the response in any way you wish
                        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        context.Response.Headers.Append("WWW-Authenticate", $"Bearer error='{context.Error}'");

                        // we can write our own custom response content here
                        var response = ErrorResponse.GetErrorDescripcion(false, "La autenticaci�n del usuario es inv�lida", context.ErrorDescription, 401);
                        await context.Response.WriteAsJsonAsync(response);
                        //await context.Response.CompleteAsync();
                    }
                }
                else
                {
                    error = "La autenticaci�n del usuario es inv�lida";
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    context.Response.Headers.Append("WWW-Authenticate", $"Bearer error='{error}'");
                    var response = ErrorResponse.GetErrorDescripcion(false, error, "", codigoResponse);
                    await context.Response.WriteAsJsonAsync(response);
                    //await context.Response.CompleteAsync();
                }
            }
            else
            {
                context.Response.StatusCode = (int)HttpStatusCode.OK;
                //context.Response.Headers.Append("WWW-Authenticate", $"Bearer asd6f4sa6df56asd6fsd");                
            }
            await Task.CompletedTask;
        }
    };
});

if (HabilitarJWT)
{
    builder.Services.AddAuthorization(config =>
    {
        config.AddPolicy("ShouldBeAnPFAdmin", options =>
        {
            options.RequireAuthenticatedUser();
            options.AuthenticationSchemes.Add(JwtBearerDefaults.AuthenticationScheme);
            options.Requirements.Add(new ShouldBeAnPFAdmin());
        });

        config.AddPolicy("ShouldBeAnGosAreaCentralWeb", options =>
        {
            options.RequireAuthenticatedUser();
            options.AuthenticationSchemes.Add(JwtBearerDefaults.AuthenticationScheme);
            options.Requirements.Add(new ShouldBeAnGosAreaCentralWeb());
        });
        config.AddPolicy("ShouldBeAnGosAreaCentralMovil", options =>
        {
            options.RequireAuthenticatedUser();
            options.AuthenticationSchemes.Add(JwtBearerDefaults.AuthenticationScheme);
            options.Requirements.Add(new ShouldBeAnGosAreaCentralMovil());
        });
        config.AddPolicy("ShouldBeAnGosAllAuthorize", options =>
        {
            options.RequireAuthenticatedUser();
            options.AuthenticationSchemes.Add(JwtBearerDefaults.AuthenticationScheme);
            options.Requirements.Add(new ShouldBeAnGosAllAuthorize());
        });
        config.AddPolicy("ShouldBeOsfPolicy", options =>
        {
            options.RequireAuthenticatedUser();
            options.AuthenticationSchemes.Add(JwtBearerDefaults.AuthenticationScheme);
            options.Requirements.Add(new ShouldBeOsfPolicy());
        });
    });
}
else
{
    builder.Services.AddAuthorization(config =>
    {
        config.AddPolicy("ShouldBeAnPFAdmin", options =>
        {
            options.Requirements.Add(new ShouldBeAnPFAdmin());
        });
        config.AddPolicy("ShouldBeAnGosAreaCentralWeb", options =>
        {
            options.Requirements.Add(new ShouldBeAnGosAreaCentralWeb());
        });
        config.AddPolicy("ShouldBeAnGosAreaCentralMovil", options =>
        {
            options.Requirements.Add(new ShouldBeAnGosAreaCentralMovil());
        });
        config.AddPolicy("ShouldBeAnGosAllAuthorize", options =>
        {
            options.Requirements.Add(new ShouldBeAnGosAllAuthorize());
        });
        config.AddPolicy("ShouldBeOsfPolicy", options =>
        {
            options.Requirements.Add(new ShouldBeOsfPolicy());
        });
    });
}

// claves_eguimiento_token: seguimientotokenasdf644654sdaf6
builder.Services.AddHttpContextAccessor(); // Para poder utilizar HttpContext en ShouldBeAnAdminRequirementHandler
builder.Services.AddSingleton<IAuthorizationHandler, ShouldBeAnPFAdminHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, ShouldBeAnGosAreaCentralWebHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, ShouldBeAnGosAreaCentralMovilHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, ShouldBeAnGosAllAuthorizeHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, ShouldBeOsfPolicyHandler>();

// Configuraci�n para controlar CORS
builder.Services.AddCorsApp();

// Inyecci�n de Dependencias
builder.Services.AddServices();

// Configuraci�n para Socket SignalR
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
});

// Agregamos Swagger
builder.Services.AddSwagger(config, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");

// Configuraci�n para controlar Filtros del Request y las Validaciones de las entidades
builder.Services.AddMvc();

string environment = builder.Environment.EnvironmentName;
string appsettingFile = $"appsettings.{environment}.json";

builder.Configuration.AddJsonFile(appsettingFile, optional: true, reloadOnChange: true);

_ = bool.TryParse(builder.Configuration["ElasticConfig:Enabled"], out bool isEnabledElastic);
SetElasticSerilog();

// Compilaci�n de app

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder
            .AllowAnyOrigin() // Permitir cualquier origen
            .AllowAnyMethod() // Permitir cualquier m�todo (GET, POST, PUT, DELETE, etc.)
            .AllowAnyHeader(); // Permitir cualquier encabezado
    });
});

var MyAllowSpecificOrigins = "MyAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin()
                                 .AllowAnyHeader()
                                 .AllowAnyMethod();
                      });
});

var app = builder.Build();

// Configuración Swagger
if (new string[] {
    ApiEnvironments.QA,
    ApiEnvironments.Development,
    ApiEnvironments.DevLocal,
    ApiEnvironments.Production,
    ApiEnvironments.Cirion
}.Contains(app.Environment.EnvironmentName))
{
    // Configurar el middleware de localización
    var localizationOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>().Value;
    app.UseRequestLocalization(localizationOptions);

    // Establece la zona horaria de la aplicación
    TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
    DateTime dateTimeWithTimeZone = TimeZoneInfo.ConvertTime(DateTime.UtcNow, timeZoneInfo);

    app.UseSwaggerAuthorized();
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(config["Swagger:Url"], config["Swagger:DefinitionName"]);
        options.RoutePrefix = string.Empty;

        options.DocumentTitle = config["Swagger:DocumentTitle"];
        options.DocExpansion(DocExpansion.None);
    });
}

if (isEnabledElastic)
{
    // Para registrar cada solicitud HTTP
    app.UseSerilogRequestLogging();
}

//app.UseHttpsRedirection();

// Habilitamos los CORS
app.UseCors("ApiCors");
//app.UseStatusCodeMiddleware();
app.UseCors(MyAllowSpecificOrigins);
app.UseCors();
app.UseAuthorization();
app.UseRouting().
    UseAuthentication().
    UseAuthorization().UseEndpoints(endpoints =>
    {
        // Configuramos ruta para Socket SignalR        
        endpoints.MapHub<UsuarioHub>(HubConections.Usuarios);
        
    });

app.MapControllers();
app.Run();

void SetElasticSerilog()
{
    if (isEnabledElastic)
    {
        builder.Services.AddElasticLogging(builder.Configuration, environment);

        // Reemplazar el Logger por defecto con Serilog
        builder.Host.UseSerilog();
    }
}