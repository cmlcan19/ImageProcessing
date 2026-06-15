using System.Diagnostics;

namespace ImageProcessing.Services;

public class ProfilerService
{
    public ProfilerResult Measure(Action action)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long beforeAllocatedBytes = GC.GetTotalAllocatedBytes(true);

        Process process = Process.GetCurrentProcess();
        process.Refresh();

        Stopwatch stopwatch = Stopwatch.StartNew();

        action();

        stopwatch.Stop();

        long afterAllocatedBytes = GC.GetTotalAllocatedBytes(true);

        process.Refresh();

        double allocatedMemoryMb =
            (afterAllocatedBytes - beforeAllocatedBytes) / 1024d / 1024d;

        double workingSetMemoryMb =
            process.WorkingSet64 / 1024d / 1024d;

        return new ProfilerResult
        {
            DurationMs = stopwatch.ElapsedMilliseconds,
            AllocatedMemoryMb = allocatedMemoryMb,
            WorkingSetMemoryMb = workingSetMemoryMb
        };
    }
}

public class ProfilerResult
{
    public long DurationMs { get; set; }

    public double AllocatedMemoryMb { get; set; }

    public double WorkingSetMemoryMb { get; set; }
}