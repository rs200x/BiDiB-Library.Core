namespace org.bidib.Net.Core.Models;

public interface IFileSourceItem
{
    string SourceFile { get; set; }

    string Sha1 { get; set; }

    int FileSize { get; set; }
}