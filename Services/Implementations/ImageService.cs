using Newtonsoft.Json;
using SmartFarm.DTOs;
using SmartFarm.Services.Interfaces;
using System.Net.Http.Headers;

public class ImageService : IImageService
{
    private readonly HttpClient _httpClient;

    public ImageService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<AiPredictDto> AnalyzeImage(IFormFile imageFile)
    {
        using var content = new MultipartFormDataContent();

        var fileStream = imageFile.OpenReadStream();
        var fileContent = new StreamContent(fileStream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(imageFile.ContentType);

        content.Add(fileContent, "file", imageFile.FileName);

        //  رابط  بايثون 
        var response = await _httpClient.PostAsync("http://127.0.0.1:5005/predict", content);

        var responseString = await response.Content.ReadAsStringAsync();

        var result = JsonConvert.DeserializeObject<AiPredictDto>(responseString);

        return result;
    }
}