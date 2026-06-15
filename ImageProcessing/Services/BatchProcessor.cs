using System.Drawing;
using System.Drawing.Imaging;

namespace ImageProcessing.Services;

public class BatchProcessor
{
    private readonly ImageTransformer _transformer;

    public BatchProcessor(ImageTransformer transformer)
    {
        _transformer = transformer;
    }

    public int ProcessBrightnessBatchSlow(string inputFolder, string outputFolder, int brightnessAmount)
    {
        Directory.CreateDirectory(outputFolder);

        string[] files = GetImageFiles(inputFolder);
        int processedCount = 0;

        foreach (string file in files)
        {
            try
            {
                using Bitmap input = new Bitmap(file);
                using Bitmap output = _transformer.ApplyBrightnessSlow(input, brightnessAmount);

                string outputPath = Path.Combine(
                    outputFolder,
                    Path.GetFileNameWithoutExtension(file) + "_brightness_slow.jpg");

                output.Save(outputPath, ImageFormat.Jpeg);
                processedCount++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Skipped file: {file}");
                Console.WriteLine(ex.Message);
            }
        }

        return processedCount;
    }

    public int ProcessBrightnessBatchOptimized(string inputFolder, string outputFolder, int brightnessAmount)
    {
        Directory.CreateDirectory(outputFolder);

        string[] files = GetImageFiles(inputFolder);
        int processedCount = 0;

        foreach (string file in files)
        {
            try
            {
                using Bitmap input = new Bitmap(file);
                using Bitmap output = _transformer.ApplyBrightnessOptimized(input, brightnessAmount);

                string outputPath = Path.Combine(
                    outputFolder,
                    Path.GetFileNameWithoutExtension(file) + "_brightness_optimized.jpg");

                output.Save(outputPath, ImageFormat.Jpeg);
                processedCount++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Skipped file: {file}");
                Console.WriteLine(ex.Message);
            }
        }

        return processedCount;
    }

    public int ProcessMediumBlendBatchSlow(string inputFolder, string outputFolder)
    {
        Directory.CreateDirectory(outputFolder);

        string[] files = GetImageFiles(inputFolder);
        int processedCount = 0;

        for (int i = 0; i < files.Length - 1; i += 2)
        {
            try
            {
                using Bitmap first = new Bitmap(files[i]);
                using Bitmap second = new Bitmap(files[i + 1]);
                using Bitmap output = _transformer.MediumBlendSlow(first, second);

                string outputPath = Path.Combine(
                    outputFolder,
                    $"medium_blend_slow_{processedCount + 1}.jpg");

                output.Save(outputPath, ImageFormat.Jpeg);
                processedCount++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Skipped pair index: {i}");
                Console.WriteLine(ex.Message);
            }
        }

        return processedCount;
    }

    public int ProcessMediumBlendBatchOptimized(string inputFolder, string outputFolder)
    {
        Directory.CreateDirectory(outputFolder);

        string[] files = GetImageFiles(inputFolder);
        int processedCount = 0;

        for (int i = 0; i < files.Length - 1; i += 2)
        {
            try
            {
                using Bitmap first = new Bitmap(files[i]);
                using Bitmap second = new Bitmap(files[i + 1]);
                using Bitmap output = _transformer.MediumBlendOptimized(first, second);

                string outputPath = Path.Combine(
                    outputFolder,
                    $"medium_blend_optimized_{processedCount + 1}.jpg");

                output.Save(outputPath, ImageFormat.Jpeg);
                processedCount++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Skipped pair index: {i}");
                Console.WriteLine(ex.Message);
            }
        }

        return processedCount;
    }

    public int ProcessFocusStackLaplaceSlow(string inputFolder, string outputFolder)
    {
        Directory.CreateDirectory(outputFolder);

        string[] files = GetImageFiles(inputFolder);

        if (files.Length < 2)
            return 0;

        List<Bitmap> images = new List<Bitmap>();

        try
        {
            foreach (string file in files)
            {
                try
                {
                    images.Add(new Bitmap(file));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Skipped file: {file}");
                    Console.WriteLine(ex.Message);
                }
            }

            if (images.Count < 2)
                return 0;

            using Bitmap output = _transformer.FocusStackLaplaceSlow(images);

            string outputPath = Path.Combine(outputFolder, "focus_stack_laplace_slow.jpg");

            output.Save(outputPath, ImageFormat.Jpeg);

            return 1;
        }
        finally
        {
            foreach (Bitmap image in images)
            {
                image.Dispose();
            }
        }
    }

    public int ProcessFocusStackLaplaceOptimized(string inputFolder, string outputFolder)
    {
        Directory.CreateDirectory(outputFolder);

        string[] files = GetImageFiles(inputFolder);

        if (files.Length < 2)
            return 0;

        List<Bitmap> images = new List<Bitmap>();

        try
        {
            foreach (string file in files)
            {
                try
                {
                    images.Add(new Bitmap(file));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Skipped file: {file}");
                    Console.WriteLine(ex.Message);
                }
            }

            if (images.Count < 2)
                return 0;

            using Bitmap output = _transformer.FocusStackLaplaceOptimized(images);

            string outputPath = Path.Combine(outputFolder, "focus_stack_laplace_optimized.jpg");

            output.Save(outputPath, ImageFormat.Jpeg);

            return 1;
        }
        finally
        {
            foreach (Bitmap image in images)
            {
                image.Dispose();
            }
        }
    }

    private string[] GetImageFiles(string inputFolder)
    {
        return Directory
            .GetFiles(inputFolder)
            .Where(file =>
                file.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                file.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                file.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                file.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
            .OrderBy(file => file)
            .ToArray();
    }
}