namespace portfolioAPI.DTOs.CertificateDTO
{
    public class CertificateCreateDTO
    {
        public int CertificateId { get; set; }

        public required string CertificateName { get; set; } 

        public DateTime CompletionDate { get; set; }

        public required string CertificateLink { get; set; } 

        public int ProfileId { get; set; }
    }
}
