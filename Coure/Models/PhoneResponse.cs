namespace Coure.Models
{
    public class PhoneResponse
    {
        public string Number { get; set; } = string.Empty;
        public CountryDto? Country { get; set; }
    }

    public class CountryDto
    {
        public string CountryCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string CountryIso { get; set; } = string.Empty;
        public List<CountryDetailDto> CountryDetails { get; set; } = new();
    }

    public class CountryDetailDto
    {
        public string Operator { get; set; } = string.Empty;
        public string OperatorCode { get; set; } = string.Empty;
    }
}
