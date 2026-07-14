namespace PSI_IP_Scanner.Services
{
    public class FetcherInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public override string ToString() => Name;
    }
}
