using System.Net.Mail;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using ProyectoApiMvc.BD;
using ProyectoApiMvc.Helpers;
using ProyectoApiMvc.Models.DB;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.Persons;

namespace ProyectoApiMvc.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    IConfiguration _configuration;
    IResponseGeneralFactory _responseGeneralFactory;
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(ILogger<WeatherForecastController> logger, IConfiguration configuration, IResponseGeneralFactory responseGeneralFactory)
    {
        _logger = logger;
        _configuration = configuration;
        _responseGeneralFactory = responseGeneralFactory;
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }


    [HttpGet("Prueba", Name = "Prueba")]
    public string? Prueba()
    {
        // ciclado: while - for - foreach
        // condicionales: if-else - switch 
        // operadores: + - * / % == != > < >= <= && || !
        // Listas: List<T> - Colecciones - Array - Dictionary<K,V>

        List<string> lista = new List<string>()
        {
            "Jose", "Maria", "Pedro", "Juan", "Luis"
        };
        // Jose: 0; Maria: 1; Pedro: 2; Juan: 3; Luis: 4

        int indiceB1 = lista.FindIndex((item) => item == "Juan");

        int indiceBusc = -1;
        // int i = 0;
        // foreach(string item in lista)
        // {
        //     if(item == "Juan")
        //     {
        //         indiceBusc = i;
        //         break;
        //     }
        //     i ++;
        // }
        // for(int i = 0; i < lista.Count; i++)
        // {
        //     if(lista[i] == "Juan")
        //     {
        //         indiceBusc = i;
        //         break;
        //     }
        // }
        string? elemento = lista.FirstOrDefault((x) => x == "Juan");

        List<string> listaFiltrada = lista.Where((item) => item.Length > 4).ToList();

        // List<PersonaModel> personas = lista.Select((item) => new PersonaModel(item)).ToList();


        // List<int> cantidadCaracteres = personas.Select((item) => item.cantidadCaracteres).ToList();

        List<bool> cumplen = lista.Select((item) => item.Length > 4).ToList();
        // false, true, true, false, false

        int edad = int.Parse("30");

        List<int> prueba = lista.Select((item) => int.Parse(item)).ToList();
        List<int> prueba2 = new List<int>();
        foreach(string item in lista)
        {
            prueba2.Add(int.Parse(item));
        }

        lista = lista.Where((item) => item.Length < 5).ToList();
        List<string> lista2 = new List<string>();
        foreach(string item in lista)
        {
            if(item.Length < 5)
            {
                lista2.Add(item);
            }
        }
        lista = lista2;




    return null;
        
    }

    
    // [HttpGet("api/ServicioPrueba", Name = "ServicioPrueba")]
    [HttpGet("ServicioPrueba", Name = "ServicioPrueba")]
    public object ServicioPrueba(string texto, string textoEncryptado)
    {
        // Implementation for getting persons
        /*string hash1 = HashService.Sha256(texto);
        string hash2 = HashService.HashPassword(texto);
        string hash3 = HashService.HashPassword(texto2);
        bool comparativo = HashService.VerifyPassword(texto2, hash2);
        return new
        {
            hash1 = hash1,
            hash2 = hash2,
            hash3 = hash3,
            coinciden = comparativo
        };*/

        /*string key = AesEncryptionService.GenerateKey();
        var aes = new AesEncryptionService(key);*/
        var aes = new AesEncryptionService("qatVAOdajyaKkOpt6CQnm6AW+fABsPQ6L1zBaWzBtl0=");

        string cifrado = aes.Encrypt(texto);
        string original = aes.Decrypt(cifrado);
        string? errorDec = null;
        string desencriptado = "";
        try{
            desencriptado = aes.Decrypt(textoEncryptado);
        } catch (Exception ex)
        {
            errorDec = ex.Message.ToString();
        }

        return new
        {
            // key = key,
            cifrado = cifrado,
            original = original,
            desencriptado = desencriptado,
            errorDec = errorDec
        };

    }

    [HttpGet("GetPersonsTmp", Name = "GetPersonsTmp")]
    public ResponseGeneralModel<List<PersonDB>> GetPersonsTmp()
    {
        try{
            using (var context = new ClassContext())
            {
                var persons = context.Persons.ToList();
                return _responseGeneralFactory.Create(
                    true,
                    persons,
                    "Personas obtenidas correctamente",
                    null
                );
            }
        }catch(Exception ex)
        {
            return _responseGeneralFactory.Create<List<PersonDB>>(
                false,
                null,
                "Ocurrio un error al consultar los datos",
                ex.Message
            );
        }
    }

    [HttpPost("SavePerson", Name = "SavePerson")]
    public ResponseGeneralModel<string?> SavePerson(SavePersonReqModel person)
    {
        try{
            using (var context = new ClassContext())
            {
                var personDB = new PersonDB
                {
                    Name = person.name,
                    Age = person.age,
                    Salary = person.salary,
                    Input = (person.salary * 9.11)/100
                };

                context.Persons.Add(personDB);
                context.SaveChanges();
            }
            return _responseGeneralFactory.Create<string?>(
                true,
                "Persona guardada correctamente",
                "Persona guardada correctamente",
                null
            );
        }catch(Exception ex){
            return _responseGeneralFactory.Create<string?>(
                false,
                null,
                "Ocurrio un error al guardar los datos",
                ex.Message
            );
        }
    }

    [HttpGet("GetPersons", Name = "GetPersons")]
    public ResponseGeneralModel<List<GetPersonRespModel>> GetPersons()
    {
        try{
            using (var context = new ClassContext())
            {
                var persons = context.Persons.Select((person) => new GetPersonRespModel
                {
                    id = person.Id,
                    name = person.Name,
                    age = person.Age,
                    salary = person.Salary,
                    input = person.Input
                }).ToList();
                return _responseGeneralFactory.Create(
                    true,
                    persons,
                    "Personas obtenidas correctamente",
                    null
                );
            }
        }catch(Exception ex)
        {
            return _responseGeneralFactory.Create<List<GetPersonRespModel>>(
                false,
                null,
                "Ocurrio un error al consultar los datos",
                ex.Message
            );
        }
    }

    // Eliminar Persona en base al ID
    // Editar salario de una persona en base a su id

    // class PersonaModel
    // {
    //     public string nombre { get; set; }
    //     public int cantidadCaracteres { get; set; }

    //     public PersonaModel(string nombre)
    //     {
    //         this.nombre = nombre;
    //         this.cantidadCaracteres = nombre.Length;
    //     }
    // }

    [HttpGet("PruebaSmtp", Name = "PruebaSmtp")]
    public ResponseGeneralModel<dynamic> PruebaSmtp()
    {
        // Envio correo net core 8
        try{
            SmtpClient client = new SmtpClient(
                /*_configuration["Smtp:Host"],
                int.Parse(_configuration["Smtp:Port"])*/
                // "in-v3.mailjet.com",
                // 588
                "smtp.hostinger.com",
                587
            );
            client.Timeout = 20000;
            client.EnableSsl = true;
            client.Credentials = new System.Net.NetworkCredential(
                // "5433ad56caac4c0e883ca34e1eb6ba29",
                // "e77f7065e62b55dfc3b089fa097bc721"
                "testmail@jams797.com",
                "Clase-12345678"
            );

            MailMessage mailMessage = new MailMessage();
            mailMessage.From = new MailAddress("testmail@jams797.com");
            mailMessage.To.Add("jmoran@viamatica.com"); // To - CC - Bcc
            mailMessage.Subject = "Prueba de correo";
            mailMessage.Body = @"<h1>Hola</h1><img src=""https://r-charts.com/es/miscelanea/procesamiento-imagenes-magick_files/figure-html/importar-imagen-r.png"" />dasdasdasdasdas";
            mailMessage.IsBodyHtml = true;

            client.Send(mailMessage);

            return _responseGeneralFactory.Create<object>(
                true,
                "Correo enviado correctamente",
                "Correo enviado correctamente",
                null
            );
        }catch(Exception ex)
        {
            return _responseGeneralFactory.Create<dynamic>(
                false,
                ex.StackTrace,
                "Ocurrio un error al enviar el correo",
                ex.Message + " - " + ex.InnerException?.Message
            );
        }
    }
}
