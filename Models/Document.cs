using System.ComponentModel;

namespace FILESUPLOADSAMPLE.Models
{
    public class Document
    {
        public int Id { get; set; }

        [DisplayName("Document Name")]
        public string Name { get; set; } = string.Empty;


        [DisplayName("File Type")]
        public string FileType { get; set; } = string.Empty;

        [DisplayName("File Path")]
        public string FilePath { get; set; } = string.Empty;

        [DisplayName("Uploaded On")]
        public DateTime UploadedAt { get; set; }

        [DisplayName("Extension")]
        public string Extension { get; set; }

        [DisplayName("Description")]
        public string Description { get; set; }
    }
}
