using ImageProcessing.Data;
using ImageProcessing.Models;
using ImageProcessing.Services;

namespace ImageProcessing;

public partial class Form1 : Form
{
    private string _inputFolder = "";
    private string _outputFolder = "";

    private readonly ImageTransformer _imageTransformer;
    private readonly BatchProcessor _batchProcessor;
    private readonly ProfilerService _profilerService;
    private readonly ProcessingRepository _repository;

    private TextBox txtInputFolder = null!;
    private TextBox txtOutputFolder = null!;
    private NumericUpDown numBrightness = null!;

    private Button btnRunBrightnessSlow = null!;
    private Button btnRunBrightnessOptimized = null!;
    private Button btnRunMediumBlendSlow = null!;
    private Button btnRunMediumBlendOptimized = null!;
    private Button btnRunFocusStackSlow = null!;
    private Button btnRunFocusStackOptimized = null!;
    private Button btnSaveResultsToDb = null!;

    private TextBox txtResult = null!;

    private ProfilerResult? _lastBrightnessSlowResult;
    private ProfilerResult? _lastBrightnessOptimizedResult;
    private ProfilerResult? _lastMediumBlendSlowResult;
    private ProfilerResult? _lastMediumBlendOptimizedResult;
    private ProfilerResult? _lastFocusStackSlowResult;
    private ProfilerResult? _lastFocusStackOptimizedResult;

    private int _lastBrightnessSlowCount;
    private int _lastBrightnessOptimizedCount;
    private int _lastMediumBlendSlowCount;
    private int _lastMediumBlendOptimizedCount;
    private int _lastFocusStackSlowCount;
    private int _lastFocusStackOptimizedCount;

    public Form1()
    {
        InitializeComponent();

        _imageTransformer = new ImageTransformer();
        _batchProcessor = new BatchProcessor(_imageTransformer);
        _profilerService = new ProfilerService();
        _repository = new ProcessingRepository(new DbConnectionFactory());

        BuildUi();
    }

    private void BuildUi()
    {
        Text = "Image Processing Profiler";
        Width = 1000;
        Height = 760;
        StartPosition = FormStartPosition.CenterScreen;

        Label lblTitle = new Label
        {
            Text = "Image Processing Profiler - Brightness / Medium Blend / Focus Stacking",
            Left = 30,
            Top = 25,
            Width = 900,
            Height = 30,
            Font = new Font("Segoe UI", 14, FontStyle.Bold)
        };

        Button btnSelectInput = new Button
        {
            Text = "Input Folder Seç",
            Left = 30,
            Top = 80,
            Width = 140,
            Height = 35
        };

        txtInputFolder = new TextBox
        {
            Left = 190,
            Top = 83,
            Width = 730,
            ReadOnly = true
        };

        Button btnSelectOutput = new Button
        {
            Text = "Output Folder Seç",
            Left = 30,
            Top = 130,
            Width = 140,
            Height = 35
        };

        txtOutputFolder = new TextBox
        {
            Left = 190,
            Top = 133,
            Width = 730,
            ReadOnly = true
        };

        Label lblBrightness = new Label
        {
            Text = "Brightness Amount:",
            Left = 30,
            Top = 190,
            Width = 150,
            Height = 25
        };

        numBrightness = new NumericUpDown
        {
            Left = 190,
            Top = 188,
            Width = 100,
            Minimum = -100,
            Maximum = 100,
            Value = 40
        };

        btnRunBrightnessSlow = new Button
        {
            Text = "Run Brightness Slow",
            Left = 30,
            Top = 240,
            Width = 220,
            Height = 45
        };

        btnRunBrightnessOptimized = new Button
        {
            Text = "Run Brightness Optimized",
            Left = 280,
            Top = 240,
            Width = 250,
            Height = 45
        };

        btnSaveResultsToDb = new Button
        {
            Text = "Save Results To DB",
            Left = 560,
            Top = 240,
            Width = 220,
            Height = 45
        };

        btnRunMediumBlendSlow = new Button
        {
            Text = "Run Medium Blend Slow",
            Left = 30,
            Top = 305,
            Width = 220,
            Height = 45
        };

        btnRunMediumBlendOptimized = new Button
        {
            Text = "Run Medium Blend Optimized",
            Left = 280,
            Top = 305,
            Width = 250,
            Height = 45
        };

        btnRunFocusStackSlow = new Button
        {
            Text = "Run Focus Stack Slow",
            Left = 30,
            Top = 370,
            Width = 220,
            Height = 45
        };

        btnRunFocusStackOptimized = new Button
        {
            Text = "Run Focus Stack Optimized",
            Left = 280,
            Top = 370,
            Width = 250,
            Height = 45
        };

        txtResult = new TextBox
        {
            Text = "Result: Henüz iþlem yapýlmadý.",
            Left = 30,
            Top = 445,
            Width = 900,
            Height = 240,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Consolas", 10, FontStyle.Regular)
        };

        btnSelectInput.Click += BtnSelectInput_Click;
        btnSelectOutput.Click += BtnSelectOutput_Click;

        btnRunBrightnessSlow.Click += BtnRunBrightnessSlow_Click;
        btnRunBrightnessOptimized.Click += BtnRunBrightnessOptimized_Click;

        btnRunMediumBlendSlow.Click += BtnRunMediumBlendSlow_Click;
        btnRunMediumBlendOptimized.Click += BtnRunMediumBlendOptimized_Click;

        btnRunFocusStackSlow.Click += BtnRunFocusStackSlow_Click;
        btnRunFocusStackOptimized.Click += BtnRunFocusStackOptimized_Click;

        btnSaveResultsToDb.Click += BtnSaveResultsToDb_Click;

        Controls.Add(lblTitle);
        Controls.Add(btnSelectInput);
        Controls.Add(txtInputFolder);
        Controls.Add(btnSelectOutput);
        Controls.Add(txtOutputFolder);
        Controls.Add(lblBrightness);
        Controls.Add(numBrightness);

        Controls.Add(btnRunBrightnessSlow);
        Controls.Add(btnRunBrightnessOptimized);
        Controls.Add(btnSaveResultsToDb);

        Controls.Add(btnRunMediumBlendSlow);
        Controls.Add(btnRunMediumBlendOptimized);

        Controls.Add(btnRunFocusStackSlow);
        Controls.Add(btnRunFocusStackOptimized);

        Controls.Add(txtResult);
    }

    private void BtnSelectInput_Click(object? sender, EventArgs e)
    {
        using FolderBrowserDialog dialog = new FolderBrowserDialog();

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            _inputFolder = dialog.SelectedPath;
            txtInputFolder.Text = _inputFolder;
        }
    }

    private void BtnSelectOutput_Click(object? sender, EventArgs e)
    {
        using FolderBrowserDialog dialog = new FolderBrowserDialog();

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            _outputFolder = dialog.SelectedPath;
            txtOutputFolder.Text = _outputFolder;
        }
    }

    private async void BtnRunBrightnessSlow_Click(object? sender, EventArgs e)
    {
        if (!ValidateFolders())
            return;

        SetButtonsEnabled(false);
        txtResult.Text = "Brightness Slow iþlemi yapýlýyor...";

        try
        {
            int processedCount = 0;
            int brightnessAmount = (int)numBrightness.Value;

            string outputFolder = Path.Combine(_outputFolder, "brightness_slow");

            ProfilerResult result = await Task.Run(() =>
                _profilerService.Measure(() =>
                {
                    processedCount = _batchProcessor.ProcessBrightnessBatchSlow(
                        _inputFolder,
                        outputFolder,
                        brightnessAmount);
                }));

            _lastBrightnessSlowResult = result;
            _lastBrightnessSlowCount = processedCount;

            ShowResults();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata oluþtu: " + ex.Message);
            txtResult.Text = "Result: Hata oluþtu.";
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private async void BtnRunBrightnessOptimized_Click(object? sender, EventArgs e)
    {
        if (!ValidateFolders())
            return;

        SetButtonsEnabled(false);
        txtResult.Text = "Brightness Optimized iþlemi yapýlýyor...";

        try
        {
            int processedCount = 0;
            int brightnessAmount = (int)numBrightness.Value;

            string outputFolder = Path.Combine(_outputFolder, "brightness_optimized");

            ProfilerResult result = await Task.Run(() =>
                _profilerService.Measure(() =>
                {
                    processedCount = _batchProcessor.ProcessBrightnessBatchOptimized(
                        _inputFolder,
                        outputFolder,
                        brightnessAmount);
                }));

            _lastBrightnessOptimizedResult = result;
            _lastBrightnessOptimizedCount = processedCount;

            ShowResults();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata oluþtu: " + ex.Message);
            txtResult.Text = "Result: Hata oluþtu.";
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private async void BtnRunMediumBlendSlow_Click(object? sender, EventArgs e)
    {
        if (!ValidateFolders())
            return;

        SetButtonsEnabled(false);
        txtResult.Text = "Medium Blend Slow iþlemi yapýlýyor...";

        try
        {
            int processedCount = 0;
            string outputFolder = Path.Combine(_outputFolder, "medium_blend_slow");

            ProfilerResult result = await Task.Run(() =>
                _profilerService.Measure(() =>
                {
                    processedCount = _batchProcessor.ProcessMediumBlendBatchSlow(
                        _inputFolder,
                        outputFolder);
                }));

            _lastMediumBlendSlowResult = result;
            _lastMediumBlendSlowCount = processedCount;

            ShowResults();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata oluþtu: " + ex.Message);
            txtResult.Text = "Result: Hata oluþtu.";
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private async void BtnRunMediumBlendOptimized_Click(object? sender, EventArgs e)
    {
        if (!ValidateFolders())
            return;

        SetButtonsEnabled(false);
        txtResult.Text = "Medium Blend Optimized iþlemi yapýlýyor...";

        try
        {
            int processedCount = 0;
            string outputFolder = Path.Combine(_outputFolder, "medium_blend_optimized");

            ProfilerResult result = await Task.Run(() =>
                _profilerService.Measure(() =>
                {
                    processedCount = _batchProcessor.ProcessMediumBlendBatchOptimized(
                        _inputFolder,
                        outputFolder);
                }));

            _lastMediumBlendOptimizedResult = result;
            _lastMediumBlendOptimizedCount = processedCount;

            ShowResults();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata oluþtu: " + ex.Message);
            txtResult.Text = "Result: Hata oluþtu.";
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private async void BtnRunFocusStackSlow_Click(object? sender, EventArgs e)
    {
        if (!ValidateFolders())
            return;

        SetButtonsEnabled(false);
        txtResult.Text = "Focus Stack Laplace Slow iþlemi yapýlýyor...";

        try
        {
            int processedCount = 0;
            string outputFolder = Path.Combine(_outputFolder, "focus_stack_laplace_slow");

            ProfilerResult result = await Task.Run(() =>
                _profilerService.Measure(() =>
                {
                    processedCount = _batchProcessor.ProcessFocusStackLaplaceSlow(
                        _inputFolder,
                        outputFolder);
                }));

            _lastFocusStackSlowResult = result;
            _lastFocusStackSlowCount = processedCount;

            ShowResults();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata oluþtu: " + ex.Message);
            txtResult.Text = "Result: Hata oluþtu.";
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private async void BtnRunFocusStackOptimized_Click(object? sender, EventArgs e)
    {
        if (!ValidateFolders())
            return;

        SetButtonsEnabled(false);
        txtResult.Text = "Focus Stack Laplace Optimized iþlemi yapýlýyor...";

        try
        {
            int processedCount = 0;
            string outputFolder = Path.Combine(_outputFolder, "focus_stack_laplace_optimized");

            ProfilerResult result = await Task.Run(() =>
                _profilerService.Measure(() =>
                {
                    processedCount = _batchProcessor.ProcessFocusStackLaplaceOptimized(
                        _inputFolder,
                        outputFolder);
                }));

            _lastFocusStackOptimizedResult = result;
            _lastFocusStackOptimizedCount = processedCount;

            ShowResults();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata oluþtu: " + ex.Message);
            txtResult.Text = "Result: Hata oluþtu.";
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private async void BtnSaveResultsToDb_Click(object? sender, EventArgs e)
    {
        SetButtonsEnabled(false);

        try
        {
            int savedCount = 0;

            savedCount += await SaveRunIfExistsAsync(
                "Brightness Slow",
                _lastBrightnessSlowResult,
                _lastBrightnessSlowCount,
                false);

            savedCount += await SaveRunIfExistsAsync(
                "Brightness Optimized",
                _lastBrightnessOptimizedResult,
                _lastBrightnessOptimizedCount,
                true);

            savedCount += await SaveRunIfExistsAsync(
                "Medium Blend Slow",
                _lastMediumBlendSlowResult,
                _lastMediumBlendSlowCount,
                false);

            savedCount += await SaveRunIfExistsAsync(
                "Medium Blend Optimized",
                _lastMediumBlendOptimizedResult,
                _lastMediumBlendOptimizedCount,
                true);

            savedCount += await SaveRunIfExistsAsync(
                "Focus Stack Laplace Slow",
                _lastFocusStackSlowResult,
                _lastFocusStackSlowCount,
                false);

            savedCount += await SaveRunIfExistsAsync(
                "Focus Stack Laplace Optimized",
                _lastFocusStackOptimizedResult,
                _lastFocusStackOptimizedCount,
                true);

            MessageBox.Show($"{savedCount} result database'e kaydedildi.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Database baðlantýsý kurulamadý.\n\n" +
                "Bu özellik için SQL Server Express kurulmalý ve database_setup.sql çalýþtýrýlmalýdýr.\n\n" +
                "Hata detayý:\n" + ex.Message);
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private async Task<int> SaveRunIfExistsAsync(
        string operationName,
        ProfilerResult? result,
        int imageCount,
        bool isOptimized)
    {
        if (result == null)
            return 0;

        var run = new ProcessingRun
        {
            OperationName = operationName,
            ImageCount = imageCount,
            DurationMs = result.DurationMs,
            AllocatedMemoryMb = result.AllocatedMemoryMb,
            WorkingSetMemoryMb = result.WorkingSetMemoryMb,
            IsOptimized = isOptimized
        };

        await _repository.InsertRunAsync(run);

        return 1;
    }

    private bool ValidateFolders()
    {
        if (string.IsNullOrWhiteSpace(_inputFolder))
        {
            MessageBox.Show("Önce input folder seçmelisin.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(_outputFolder))
        {
            _outputFolder = Path.Combine(_inputFolder, "output");
            Directory.CreateDirectory(_outputFolder);
            txtOutputFolder.Text = _outputFolder;
        }

        return true;
    }

    private void SetButtonsEnabled(bool enabled)
    {
        btnRunBrightnessSlow.Enabled = enabled;
        btnRunBrightnessOptimized.Enabled = enabled;

        btnRunMediumBlendSlow.Enabled = enabled;
        btnRunMediumBlendOptimized.Enabled = enabled;

        btnRunFocusStackSlow.Enabled = enabled;
        btnRunFocusStackOptimized.Enabled = enabled;

        btnSaveResultsToDb.Enabled = enabled;
    }

    private void ShowResults()
    {
        string text = "Result:\r\n\r\n";

        if (_lastBrightnessSlowResult != null)
        {
            text +=
                $"Brightness Slow\r\n" +
                $"Count: {_lastBrightnessSlowCount}\r\n" +
                $"Duration: {_lastBrightnessSlowResult.DurationMs} ms\r\n" +
                $"Allocated Memory: {_lastBrightnessSlowResult.AllocatedMemoryMb:F2} MB\r\n" +
                $"Working Set Memory: {_lastBrightnessSlowResult.WorkingSetMemoryMb:F2} MB\r\n\r\n";
        }

        if (_lastBrightnessOptimizedResult != null)
        {
            text +=
                $"Brightness Optimized\r\n" +
                $"Count: {_lastBrightnessOptimizedCount}\r\n" +
                $"Duration: {_lastBrightnessOptimizedResult.DurationMs} ms\r\n" +
                $"Allocated Memory: {_lastBrightnessOptimizedResult.AllocatedMemoryMb:F2} MB\r\n" +
                $"Working Set Memory: {_lastBrightnessOptimizedResult.WorkingSetMemoryMb:F2} MB\r\n\r\n";
        }

        if (_lastBrightnessSlowResult != null && _lastBrightnessOptimizedResult != null)
        {
            double speedUp =
                (double)_lastBrightnessSlowResult.DurationMs /
                Math.Max(1, _lastBrightnessOptimizedResult.DurationMs);

            text += $"Brightness Speed Up: {speedUp:F2}x faster\r\n\r\n";
        }

        if (_lastMediumBlendSlowResult != null)
        {
            text +=
                $"Medium Blend Slow\r\n" +
                $"Count: {_lastMediumBlendSlowCount}\r\n" +
                $"Duration: {_lastMediumBlendSlowResult.DurationMs} ms\r\n" +
                $"Allocated Memory: {_lastMediumBlendSlowResult.AllocatedMemoryMb:F2} MB\r\n" +
                $"Working Set Memory: {_lastMediumBlendSlowResult.WorkingSetMemoryMb:F2} MB\r\n\r\n";
        }

        if (_lastMediumBlendOptimizedResult != null)
        {
            text +=
                $"Medium Blend Optimized\r\n" +
                $"Count: {_lastMediumBlendOptimizedCount}\r\n" +
                $"Duration: {_lastMediumBlendOptimizedResult.DurationMs} ms\r\n" +
                $"Allocated Memory: {_lastMediumBlendOptimizedResult.AllocatedMemoryMb:F2} MB\r\n" +
                $"Working Set Memory: {_lastMediumBlendOptimizedResult.WorkingSetMemoryMb:F2} MB\r\n\r\n";
        }

        if (_lastMediumBlendSlowResult != null && _lastMediumBlendOptimizedResult != null)
        {
            double speedUp =
                (double)_lastMediumBlendSlowResult.DurationMs /
                Math.Max(1, _lastMediumBlendOptimizedResult.DurationMs);

            text += $"Medium Blend Speed Up: {speedUp:F2}x faster\r\n\r\n";
        }

        if (_lastFocusStackSlowResult != null)
        {
            text +=
                $"Focus Stack Laplace Slow\r\n" +
                $"Count: {_lastFocusStackSlowCount}\r\n" +
                $"Duration: {_lastFocusStackSlowResult.DurationMs} ms\r\n" +
                $"Allocated Memory: {_lastFocusStackSlowResult.AllocatedMemoryMb:F2} MB\r\n" +
                $"Working Set Memory: {_lastFocusStackSlowResult.WorkingSetMemoryMb:F2} MB\r\n\r\n";
        }

        if (_lastFocusStackOptimizedResult != null)
        {
            text +=
                $"Focus Stack Laplace Optimized\r\n" +
                $"Count: {_lastFocusStackOptimizedCount}\r\n" +
                $"Duration: {_lastFocusStackOptimizedResult.DurationMs} ms\r\n" +
                $"Allocated Memory: {_lastFocusStackOptimizedResult.AllocatedMemoryMb:F2} MB\r\n" +
                $"Working Set Memory: {_lastFocusStackOptimizedResult.WorkingSetMemoryMb:F2} MB\r\n\r\n";
        }

        if (_lastFocusStackSlowResult != null && _lastFocusStackOptimizedResult != null)
        {
            double speedUp =
                (double)_lastFocusStackSlowResult.DurationMs /
                Math.Max(1, _lastFocusStackOptimizedResult.DurationMs);

            text += $"Focus Stack Speed Up: {speedUp:F2}x faster\r\n";
        }

        txtResult.Text = text;
    }
}