class TakeRequestDto
{
    public string RequestType {  get; set; }

    public TakeRequestDto(string text)
    {
        RequestType = text;
    }
}
