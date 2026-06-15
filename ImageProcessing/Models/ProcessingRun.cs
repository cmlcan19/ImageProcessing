namespace ImageProcessing.Models;

public class ProcessingRun
{
    public int Id { get; set; }

    public string OperationName { get; set; } = "";

    public int ImageCount { get; set; }

    public long DurationMs { get; set; }

    public double AllocatedMemoryMb { get; set; }

    public double WorkingSetMemoryMb { get; set; }

    public bool IsOptimized { get; set; }
}