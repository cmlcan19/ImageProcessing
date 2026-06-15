namespace ImageProcessing.Models;

public class ProcessingImage
{
    public int Id { get; set; }

    public int RunId { get; set; }

    public string InputPath { get; set; } = "";

    public string? OutputPath { get; set; }

    public string Status { get; set; } = "";

    public string? ErrorMessage { get; set; }
}