using System.Globalization;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Text.Json;
using PrimerAgenteReal.Models;

namespace PrimerAgenteReal.Services;

/*
 Comunicacion con LLM (Gemini de Google a través de su API REST) 
    recibir el historial
    armar el JSON que espera la API
    hacer el POST HTTP
    leer la respuesta
    extraer el texto útil
*/

public class LlmService
{   // readonly significa que estas variables solo pueden ser asignadas en el constructor y no pueden ser modificadas
    private readonly HttpClient _client;
    private readonly string _apiKey;
    private readonly string _model;

    public LlmService(HttpClient client, string apiKey, string model)
    {
        _client = client;
        _apiKey = apiKey;
        _model = model;

        _client.DefaultRequestHeaders.Clear();
        _client.DefaultRequestHeaders.Add("x-goog-api-key", _apiKey);//Manda la api key a gemini
    }

    //convierte el historial de mensajes a un formato JSON que la api de gemini espera (tmb hace llamada http post y devuelve la respuesta-9
    public async Task<string> GetAgentResponseAsync(string systemInstruction, List<ChatMessage> history)
    {
        var requestBody = new
        {
            systemInstruction = new
            {
                parts = new[]
                {
                    new { text = systemInstruction }//Es la instrucción fija del agente que define como va a ser cu comportamiento
                }
            },
            contents = history.Select(m => new
            {
                role = m.Role == "assistant" ? "model" : "user",//gemini espera model para msjs del agente y user para msjs del usuario, entonces se hace esta conversión
                parts = new[]
                {
                    new { text = m.Content }//Cada mensaje del historial se convierte en un objeto con un rol (model o user) y el texto del mensaje
                }
            }).ToArray()
        };

        var jsonRequest = JsonSerializer.Serialize(requestBody);
        using var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

        //llamada http a la api de gemini
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";
        var response = await _client.PostAsync(url, content);
        var responseText = await response.Content.ReadAsStringAsync();//respuesta json que devuelve gemini
    
        if (!response.IsSuccessStatusCode)
            return $"Error {(int)response.StatusCode}: {responseText}";

        return ExtractText(responseText);
    }

    private static string ExtractText(string jsonResponse)
    {
        try
        {   //Convierte el texto JSON en una estructura navegable desde C#.
            using var doc = JsonDocument.Parse(jsonResponse);

            var candidates = doc.RootElement.GetProperty("candidates");
            if (candidates.GetArrayLength() == 0)
                return "No response model generated.";

            var parts = candidates[0]
                .GetProperty("content")
                .GetProperty("parts");//gemini devuelve el texto en un array de partes, entonces se recorre ese array para extraer el texto de cada parte y concatenarlo


            var texts = new List<string>();

            foreach (var part in parts.EnumerateArray())//aca se junta todo el texto anterior
            {
                if (part.TryGetProperty("text", out var textElement))
                {
                    var text = textElement.GetString();
                    if (!string.IsNullOrEmpty(text))
                        texts.Add(text);
                }
            }

            return texts.Count > 0
                ? string.Join("", texts)
                : "Model response has no text content.";
        }
        catch (JsonException ex)
        {
            return $"Error parsing response JSON: {ex.Message}";
        }
    }



}
