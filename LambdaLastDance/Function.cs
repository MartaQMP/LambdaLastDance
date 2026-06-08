using Alexa.NET.Request;
using Alexa.NET.Request.Type;
using Alexa.NET.Response;
using Amazon.Lambda.Core;
using LambdaLastDance.Data;
using LambdaLastDance.Models;
using LambdaLastDance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
//[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.Json.JsonSerializer))]

namespace LambdaLastDance;

public class Function
{
    ILambdaLogger log;
    private RepositoryPeliculas repo;

    public Function()
    {
        var provider = Startup.ConfigureServices();
        this.repo = provider.GetService<RepositoryPeliculas>();
    }

    public async Task<SkillResponse> FunctionHandler(SkillRequest input, ILambdaContext context)
    {
        SkillResponse response = new SkillResponse();
        response.Response = new ResponseBody();
        response.Response.ShouldEndSession = false;
        IOutputSpeech innerResponse = null;
        this.log = context.Logger;
        log.LogLine("Skill Request: " + JsonConvert.SerializeObject(input));
        if(input.GetRequestType() == typeof(LaunchRequest))
        {
            innerResponse = new PlainTextOutputSpeech();
            (innerResponse as PlainTextOutputSpeech).Text = "Soy tu Alexa de lunes, ¿Quieres informacion de peliculas?";
        }

        if(input.GetRequestType() == typeof(IntentRequest))
        {
            var intentRequest = (IntentRequest)input.Request;
            if (intentRequest.Intent.Name == "buscarpeliculaid")
            {
                string slotJson = JsonConvert.SerializeObject(intentRequest.Intent.Slots);
                int idpelicula = this.GetSlotValueIdPelicula(slotJson);
                Pelicula pelicula = await this.repo.FindPeliculaAsync(idpelicula);
                innerResponse = new PlainTextOutputSpeech();
                if(pelicula == null)
                {
                    (innerResponse as PlainTextOutputSpeech).Text = $"No se ha encontrado la pelicula con id {idpelicula}";
                }
                else
                {
                    (innerResponse as PlainTextOutputSpeech).Text = $"La pelicula {pelicula.Titulo}, argumento: {pelicula.Argumento}";
                }
            }
            else if (intentRequest.Intent.Name == "buscarpeliculasactor")
            {
                string slotJson = JsonConvert.SerializeObject(intentRequest.Intent.Slots);
                string nombreActor = this.GetSlotValueActor(slotJson);

                List<Pelicula> peliculas = await this.repo.GetPeliculasActorAsync(nombreActor);
                innerResponse = new PlainTextOutputSpeech();

                if (peliculas == null || peliculas.Count == 0)
                {
                    (innerResponse as PlainTextOutputSpeech).Text = $"No he encontrado películas del actor {nombreActor}";
                }
                else
                {
                    List<string> titulos = new List<string>();
                    foreach (var p in peliculas)
                    {
                        titulos.Add(p.Titulo);
                    }
                    string listaPeliculas = string.Join(", ", titulos);

                    (innerResponse as PlainTextOutputSpeech).Text = $"Las películas de {nombreActor} son: {listaPeliculas}";
                }
            }
        }
        else
        {
            innerResponse = new PlainTextOutputSpeech();
            (innerResponse as PlainTextOutputSpeech).Text = "No se ha reconocido la solicitud";
        }
        response.Response.OutputSpeech = innerResponse;
        response.Version = "1.0";
        return response;
    }

    public int GetSlotValueIdPelicula(string dataJson)
    {
        var jsonObject = JObject.Parse(dataJson);
        var data = (JObject)jsonObject["idpelicula"];
        var idpelicula = (string)data["value"];
        return int.Parse(idpelicula);
    }

    public string GetSlotValueActor(string dataJson)
    {
        var jsonObject = JObject.Parse(dataJson);
        var data = (JObject)jsonObject["actor"];
        var actor = (string)data["value"];
        return actor;
    }
}
