namespace Scrap_purchasing_distribution.Models.RagDocuments
{
    public class RagDocumentImportViewModel
    {
        public string UploadSource { get; set; }
        public string UploadNote { get; set; }
        public string TextSource { get; set; }
        public string TextContent { get; set; }
        public string TextNote { get; set; }
        public string DeleteSource { get; set; }

        public string LastOperation { get; set; }
        public bool? LastSuccess { get; set; }
        public string LastMessage { get; set; }
        public RagIngestResponse LastIngestResult { get; set; }
        public RagDeleteResponse LastDeleteResult { get; set; }
    }
}
