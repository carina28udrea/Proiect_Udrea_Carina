using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

public class EstimareController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EstimareController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Index(string adresa, float camere)
    {

        var input = new PretPredictor.ModelInput
        {
            Adresa = adresa,
            Camere = camere
        };

        var prediction = PretPredictor.Predict(input);


        ViewBag.PretEstimat = prediction.Score.ToString("N2");

        return View();
    }
}