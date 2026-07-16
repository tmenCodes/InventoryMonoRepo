namespace IMS.API.ViewModels
{
    public readonly record struct Link
    {
        public string Rel { get; init; }
        public string Href { get; init; }
        public string Method { get; init; }
    }
}
