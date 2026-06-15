using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ImageProcessing.Services;

public class ImageTransformer
{
    public Bitmap ApplyBrightnessSlow(Bitmap source, int amount)
    {
        Bitmap result = new Bitmap(source.Width, source.Height);

        for (int y = 0; y < source.Height; y++)
        {
            for (int x = 0; x < source.Width; x++)
            {
                Color pixel = source.GetPixel(x, y);

                int r = Clamp(pixel.R + amount);
                int g = Clamp(pixel.G + amount);
                int b = Clamp(pixel.B + amount);

                result.SetPixel(x, y, Color.FromArgb(r, g, b));
            }
        }

        return result;
    }

    public Bitmap ApplyBrightnessOptimized(Bitmap source, int amount)
    {
        Bitmap result = ConvertTo24Bpp(source);

        Rectangle rectangle = new Rectangle(0, 0, result.Width, result.Height);

        BitmapData bitmapData = result.LockBits(
            rectangle,
            ImageLockMode.ReadWrite,
            PixelFormat.Format24bppRgb);

        try
        {
            int stride = Math.Abs(bitmapData.Stride);
            int bytes = stride * result.Height;
            byte[] pixelBuffer = new byte[bytes];

            Marshal.Copy(bitmapData.Scan0, pixelBuffer, 0, bytes);

            for (int y = 0; y < result.Height; y++)
            {
                int rowStart = y * stride;

                for (int x = 0; x < result.Width; x++)
                {
                    int pixelIndex = rowStart + x * 3;

                    pixelBuffer[pixelIndex] = ClampToByte(pixelBuffer[pixelIndex] + amount);
                    pixelBuffer[pixelIndex + 1] = ClampToByte(pixelBuffer[pixelIndex + 1] + amount);
                    pixelBuffer[pixelIndex + 2] = ClampToByte(pixelBuffer[pixelIndex + 2] + amount);
                }
            }

            Marshal.Copy(pixelBuffer, 0, bitmapData.Scan0, bytes);
        }
        finally
        {
            result.UnlockBits(bitmapData);
        }

        return result;
    }

    public Bitmap MediumBlendSlow(Bitmap first, Bitmap second)
    {
        int width = Math.Min(first.Width, second.Width);
        int height = Math.Min(first.Height, second.Height);

        Bitmap result = new Bitmap(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color a = first.GetPixel(x, y);
                Color b = second.GetPixel(x, y);

                int r = (a.R + b.R) / 2;
                int g = (a.G + b.G) / 2;
                int blue = (a.B + b.B) / 2;

                result.SetPixel(x, y, Color.FromArgb(r, g, blue));
            }
        }

        return result;
    }

    public Bitmap MediumBlendOptimized(Bitmap first, Bitmap second)
    {
        int width = Math.Min(first.Width, second.Width);
        int height = Math.Min(first.Height, second.Height);

        Bitmap first24 = ConvertTo24Bpp(first, width, height);
        Bitmap second24 = ConvertTo24Bpp(second, width, height);
        Bitmap result = new Bitmap(width, height, PixelFormat.Format24bppRgb);

        Rectangle rectangle = new Rectangle(0, 0, width, height);

        BitmapData firstData = first24.LockBits(rectangle, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData secondData = second24.LockBits(rectangle, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData resultData = result.LockBits(rectangle, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        try
        {
            int firstStride = Math.Abs(firstData.Stride);
            int secondStride = Math.Abs(secondData.Stride);
            int resultStride = Math.Abs(resultData.Stride);

            byte[] firstBuffer = new byte[firstStride * height];
            byte[] secondBuffer = new byte[secondStride * height];
            byte[] resultBuffer = new byte[resultStride * height];

            Marshal.Copy(firstData.Scan0, firstBuffer, 0, firstBuffer.Length);
            Marshal.Copy(secondData.Scan0, secondBuffer, 0, secondBuffer.Length);

            for (int y = 0; y < height; y++)
            {
                int firstRow = y * firstStride;
                int secondRow = y * secondStride;
                int resultRow = y * resultStride;

                for (int x = 0; x < width; x++)
                {
                    int firstIndex = firstRow + x * 3;
                    int secondIndex = secondRow + x * 3;
                    int resultIndex = resultRow + x * 3;

                    resultBuffer[resultIndex] =
                        (byte)((firstBuffer[firstIndex] + secondBuffer[secondIndex]) / 2);

                    resultBuffer[resultIndex + 1] =
                        (byte)((firstBuffer[firstIndex + 1] + secondBuffer[secondIndex + 1]) / 2);

                    resultBuffer[resultIndex + 2] =
                        (byte)((firstBuffer[firstIndex + 2] + secondBuffer[secondIndex + 2]) / 2);
                }
            }

            Marshal.Copy(resultBuffer, 0, resultData.Scan0, resultBuffer.Length);
        }
        finally
        {
            first24.UnlockBits(firstData);
            second24.UnlockBits(secondData);
            result.UnlockBits(resultData);

            first24.Dispose();
            second24.Dispose();
        }

        return result;
    }

    public Bitmap FocusStackLaplaceSlow(List<Bitmap> images)
    {
        if (images.Count < 2)
            throw new ArgumentException("Focus stacking için en az 2 fotoğraf gerekir.");

        int width = images.Min(image => image.Width);
        int height = images.Min(image => image.Height);

        Bitmap result = new Bitmap(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                {
                    result.SetPixel(x, y, images[0].GetPixel(x, y));
                    continue;
                }

                double bestSharpness = double.MinValue;
                Color bestPixel = Color.Black;

                foreach (Bitmap image in images)
                {
                    double sharpness = CalculateLaplaceSharpnessSlow(image, x, y);

                    if (sharpness > bestSharpness)
                    {
                        bestSharpness = sharpness;
                        bestPixel = image.GetPixel(x, y);
                    }
                }

                result.SetPixel(x, y, bestPixel);
            }
        }

        return result;
    }

    public Bitmap FocusStackLaplaceOptimized(List<Bitmap> images)
    {
        if (images.Count < 2)
            throw new ArgumentException("Focus stacking için en az 2 fotoğraf gerekir.");

        int width = images.Min(image => image.Width);
        int height = images.Min(image => image.Height);

        List<Bitmap> convertedImages = images
            .Select(image => ConvertTo24Bpp(image, width, height))
            .ToList();

        List<BitmapData> bitmapDataList = new List<BitmapData>();
        List<byte[]> buffers = new List<byte[]>();
        List<int> strides = new List<int>();

        Rectangle rectangle = new Rectangle(0, 0, width, height);

        try
        {
            foreach (Bitmap image in convertedImages)
            {
                BitmapData data = image.LockBits(
                    rectangle,
                    ImageLockMode.ReadOnly,
                    PixelFormat.Format24bppRgb);

                int stride = Math.Abs(data.Stride);
                byte[] buffer = new byte[stride * height];

                Marshal.Copy(data.Scan0, buffer, 0, buffer.Length);

                bitmapDataList.Add(data);
                buffers.Add(buffer);
                strides.Add(stride);
            }

            Bitmap result = new Bitmap(width, height, PixelFormat.Format24bppRgb);

            BitmapData resultData = result.LockBits(
                rectangle,
                ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb);

            try
            {
                int resultStride = Math.Abs(resultData.Stride);
                byte[] resultBuffer = new byte[resultStride * height];

                for (int y = 0; y < height; y++)
                {
                    Array.Copy(
                        buffers[0],
                        y * strides[0],
                        resultBuffer,
                        y * resultStride,
                        width * 3);
                }

                for (int y = 1; y < height - 1; y++)
                {
                    for (int x = 1; x < width - 1; x++)
                    {
                        double bestSharpness = double.MinValue;
                        int bestImageIndex = 0;

                        for (int imageIndex = 0; imageIndex < buffers.Count; imageIndex++)
                        {
                            double sharpness = CalculateLaplaceSharpnessBuffer(
                                buffers[imageIndex],
                                strides[imageIndex],
                                x,
                                y);

                            if (sharpness > bestSharpness)
                            {
                                bestSharpness = sharpness;
                                bestImageIndex = imageIndex;
                            }
                        }

                        int sourceIndex = y * strides[bestImageIndex] + x * 3;
                        int resultIndex = y * resultStride + x * 3;

                        resultBuffer[resultIndex] = buffers[bestImageIndex][sourceIndex];
                        resultBuffer[resultIndex + 1] = buffers[bestImageIndex][sourceIndex + 1];
                        resultBuffer[resultIndex + 2] = buffers[bestImageIndex][sourceIndex + 2];
                    }
                }

                Marshal.Copy(resultBuffer, 0, resultData.Scan0, resultBuffer.Length);
            }
            finally
            {
                result.UnlockBits(resultData);
            }

            return result;
        }
        finally
        {
            for (int i = 0; i < convertedImages.Count; i++)
            {
                if (i < bitmapDataList.Count)
                    convertedImages[i].UnlockBits(bitmapDataList[i]);

                convertedImages[i].Dispose();
            }
        }
    }

    private double CalculateLaplaceSharpnessSlow(Bitmap image, int x, int y)
    {
        int center = ToGray(image.GetPixel(x, y));
        int left = ToGray(image.GetPixel(x - 1, y));
        int right = ToGray(image.GetPixel(x + 1, y));
        int top = ToGray(image.GetPixel(x, y - 1));
        int bottom = ToGray(image.GetPixel(x, y + 1));

        return Math.Abs((4 * center) - left - right - top - bottom);
    }

    private double CalculateLaplaceSharpnessBuffer(byte[] buffer, int stride, int x, int y)
    {
        int center = GetGrayFromBuffer(buffer, stride, x, y);
        int left = GetGrayFromBuffer(buffer, stride, x - 1, y);
        int right = GetGrayFromBuffer(buffer, stride, x + 1, y);
        int top = GetGrayFromBuffer(buffer, stride, x, y - 1);
        int bottom = GetGrayFromBuffer(buffer, stride, x, y + 1);

        return Math.Abs((4 * center) - left - right - top - bottom);
    }

    private int GetGrayFromBuffer(byte[] buffer, int stride, int x, int y)
    {
        int index = y * stride + x * 3;

        int blue = buffer[index];
        int green = buffer[index + 1];
        int red = buffer[index + 2];

        return (red + green + blue) / 3;
    }

    private int ToGray(Color color)
    {
        return (color.R + color.G + color.B) / 3;
    }

    private Bitmap ConvertTo24Bpp(Bitmap source)
    {
        Bitmap converted = new Bitmap(source.Width, source.Height, PixelFormat.Format24bppRgb);

        using Graphics graphics = Graphics.FromImage(converted);
        graphics.DrawImage(source, 0, 0, source.Width, source.Height);

        return converted;
    }

    private Bitmap ConvertTo24Bpp(Bitmap source, int width, int height)
    {
        Bitmap converted = new Bitmap(width, height, PixelFormat.Format24bppRgb);

        using Graphics graphics = Graphics.FromImage(converted);
        graphics.DrawImage(source, 0, 0, width, height);

        return converted;
    }

    private int Clamp(int value)
    {
        if (value < 0)
            return 0;

        if (value > 255)
            return 255;

        return value;
    }

    private byte ClampToByte(int value)
    {
        if (value < 0)
            return 0;

        if (value > 255)
            return 255;

        return (byte)value;
    }
}