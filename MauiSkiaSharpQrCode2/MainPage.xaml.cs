using SkiaSharp;
using SkiaSharp.QrCode;
using SkiaSharp.QrCode.Image;
using System.Diagnostics;

namespace MauiSkiaSharpQrCode2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            QRCodeImage1.Source = await GenerateArtQrCodeAsync1("Test 1");
            QRCodeImage2.Source = await GenerateArtQrCodeAsync2("Test 2");
            QRCodeImage3.Source = await GenerateArtQrCodeAsync3("Test 3");
            QRCodeImage4.Source = await GenerateArtQrCodeAsync4("Test 4");
        }

        // RoundedRectangleFinderPatternShape
        public static async Task<ImageSource?> GenerateArtQrCodeAsync1(string text)
        {
            var gradient = new GradientOptions(
                [SKColors.Blue, SKColors.Purple, SKColors.Pink],
                GradientDirection.TopLeftToBottomRight,
                [0f, 0.5f, 1f]);

            var qrCode = new QRCodeImageBuilder(text)
                .WithSize(800, 800)
                .WithErrorCorrection(ECCLevel.H)
                .WithColors(codeColor: SKColor.Parse("FF000000"),
                    backgroundColor: SKColor.Parse("00FFFF00"),
                    clearColor: SKColors.Transparent)
                .WithGradient(gradient)
                .WithFinderPatternShape(RoundedRectangleFinderPatternShape.Default)
                .WithModuleShape(RoundedRectangleModuleShape.Default, sizePercent: 0.9f);

            var pngBytes = qrCode.ToByteArray();

            // Return ImageSource for the generated PNG file
            return ImageSource.FromStream(() => new MemoryStream(pngBytes, writable: false));
        }

        // CircleFinderPatternShape
        public static async Task<ImageSource?> GenerateArtQrCodeAsync2(string text)
        {
            var gradient = new GradientOptions(
                [SKColors.Blue, SKColors.Purple, SKColors.Pink],
                GradientDirection.TopLeftToBottomRight,
                [0f, 0.5f, 1f]);

            var pngBytes = new QRCodeImageBuilder(text)
                .WithSize(800, 800)
                .WithErrorCorrection(ECCLevel.H)
                .WithColors(codeColor: SKColor.Parse("FF000000"),
                    backgroundColor: SKColor.Parse("00FFFF00"),
                    clearColor: SKColors.Transparent)
                .WithGradient(gradient)
                .WithFinderPatternShape(CircleFinderPatternShape.Default)
                .WithModuleShape(CircleModuleShape.Default, sizePercent: 0.9f)
                .ToByteArray();

            // Save the generated QR code as a PNG file
            try
            {
                var filePath = Path.Combine(FileSystem.Current.CacheDirectory, "art_qrcode_circle.png");
                await File.WriteAllBytesAsync(filePath, pngBytes);

                // Open the saved PNG file using the default image viewer
                await Launcher.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(filePath)
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error saving QR code file: " + ex.Message);
            }

            // Return ImageSource for the generated PNG file
            return ImageSource.FromStream(() => new MemoryStream(pngBytes, writable: false));
        }

        // RectangleFinderPatternShape
        public static async Task<ImageSource?> GenerateArtQrCodeAsync3(string text)
        {
            var gradient = new GradientOptions(
                [SKColors.Blue, SKColors.Purple, SKColors.Pink],
                GradientDirection.TopLeftToBottomRight,
                [0f, 0.5f, 1f]);

            var qrCode = new QRCodeImageBuilder(text)
                .WithSize(800, 800)
                .WithErrorCorrection(ECCLevel.H)
                .WithColors(codeColor: SKColor.Parse("FF000000"),
                    backgroundColor: SKColor.Parse("00FFFFFF"),
                    clearColor: SKColors.Transparent)
                .WithGradient(gradient)
                .WithFinderPatternShape(RectangleFinderPatternShape.Default)
                .WithModuleShape(RectangleModuleShape.Default, sizePercent: 0.9f);

            var pngBytes = qrCode.ToByteArray();

            // Return ImageSource for the generated PNG file
            return ImageSource.FromStream(() => new MemoryStream(pngBytes, writable: false));
        }


        // Background color is correct when not using the 'WithFinderPatternShape'
        public static async Task<ImageSource?> GenerateArtQrCodeAsync4(string text)
        {
            var gradient = new GradientOptions(
                [SKColors.Blue, SKColors.Purple, SKColors.Pink],
                GradientDirection.TopLeftToBottomRight,
                [0f, 0.5f, 1f]);

            var qrCode = new QRCodeImageBuilder(text)
                .WithSize(800, 800)
                .WithErrorCorrection(ECCLevel.H)
                .WithColors(codeColor: SKColor.Parse("FF000000"),
                    backgroundColor: SKColor.Parse("00FFFFFF"),
                    clearColor: SKColors.Transparent).WithGradient(gradient)
                .WithModuleShape(RectangleModuleShape.Default, sizePercent: 0.9f);
            var pngBytes = qrCode.ToByteArray();

            // Return ImageSource for the generated PNG file
            return ImageSource.FromStream(() => new MemoryStream(pngBytes, writable: false));
        }
    }
}
