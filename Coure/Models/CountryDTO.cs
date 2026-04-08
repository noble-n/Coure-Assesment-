using System.Diagnostics.Metrics;

namespace Coure.Models
{
    public class Country
    {
        public int Id { get; set; }
        public string CountryCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string CountryIso { get; set; } = string.Empty;

        // Navigation property
        public ICollection<CountryDetail> CountryDetails { get; set; } = new List<CountryDetail>();
    }

    public class CountryDetail
    {
        public int Id { get; set; }
        public int CountryId { get; set; }
        public string Operator { get; set; } = string.Empty;
        public string OperatorCode { get; set; } = string.Empty;

        // Navigation property
        public Country Country { get; set; } = null!;
    }
}
