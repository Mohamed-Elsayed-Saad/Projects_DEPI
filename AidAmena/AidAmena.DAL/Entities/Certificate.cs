
namespace AidAmena.DAL.Entities
{
    public class Certificate :AdminConfigration
    {
        [Key]
       public int  Id { get; set; }//ID

        public string CertificateName { get; set; } //Title

        public string FileUrl {  get; set; }

        // relation




        public string? ArtisanId { get; set; }

        [ForeignKey(nameof(ArtisanId))]
        public Artisan? Artisan { get; set; }
    }
}
