class TakeRequestDto
{
    public string RequestType {  get; set; }
    public List<string> Parametres { get; set; }
    public TakeRequestDto(string text, List<string> parametres)
    {
        RequestType = text;
        Parametres = parametres;
    }
}
