using System.Net.Http;
using System.Text;
using JobPortal.WebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

public class ChatController : Controller
{
    private readonly string apiKey = "";

    [HttpPost]
    public async Task<ActionResult> Send(ChatRequest request)
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

        var body = new
        {
            model = "gpt-3.5-turbo",
            messages = new[]
            {
                new { role = "user", content = request.Message }
            }
        };

        var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);
        var json = await response.Content.ReadAsStringAsync();

        dynamic result = JsonConvert.DeserializeObject(json);
        string reply = result.choices[0].message.content;

        return Json(new ChatResponse { Reply = reply });
    }
}
