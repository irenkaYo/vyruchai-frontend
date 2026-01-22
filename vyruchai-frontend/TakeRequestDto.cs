class TakeRequestDto
{
    public string RequestType {  get; set; }
    public List<string> Parameters { get; set; }
    public TakeRequestDto(string text, List<string> parameters)
    {
        RequestType = text;
        Parameters = parameters;
    }
}
