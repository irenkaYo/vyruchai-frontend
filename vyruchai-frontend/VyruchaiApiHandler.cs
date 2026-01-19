using System.Net.Http.Json;

class VyruchaiApiHandler
{
    private HttpClient httpClient;

    public VyruchaiApiHandler(string baseUrl)
    {
        httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri(baseUrl);
    }
    public async Task<CreateRequestResponseDto> CreateRequest(string text, List<string> parameters)
    {
        TakeRequestDto takeRequestDto = new TakeRequestDto(text, parameters);
        var response = await httpClient.PostAsJsonAsync("take_request", takeRequestDto);
        return await response.Content.ReadFromJsonAsync<CreateRequestResponseDto>();
    }

    public async Task<string> GetRequestStatus(Guid id)
    {
        string text = await httpClient.GetStringAsync($"get_request_info/{id}");
        return text;
    }

    public async Task<string> CompleteRequest(Guid id)
    {
        string text = await httpClient.GetStringAsync($"complete_request/{id}");
        return text;
    }
}