using System.ComponentModel.DataAnnotations;

namespace WorkWithFile.Entities
{
    public class FileInfo
    {
        [Key]
        public int id {  get; set; }

        [Required]

        public required string FileType { get; set; }

        [Required]
        public required byte[] Content { get; set; }

       public Guid? FileIdentification { get; set; }
    }
}
