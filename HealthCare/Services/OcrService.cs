using System;
using SkiaSharp;
using System.Text.RegularExpressions;
using Tesseract;
using System.Drawing;

namespace HealthCare.Services
{
    public class OcrService : IOcrService
    {
        private readonly TesseractEngine _engine;
        private readonly ILogger<OcrService> _logger;
        //private readonly FaceRecognition _faceRecognition;


        public OcrService(IConfiguration configuration, ILogger<OcrService> logger)
        {
            var dataPath = Path.Combine(Directory.GetCurrentDirectory(), configuration["TesseractDataPath"]);
            if (string.IsNullOrEmpty(dataPath) || !Directory.Exists(dataPath))
            {
                _logger.LogError("Tesseract data path {DataPath} not found or invalid. Creating directory.", dataPath);
                Directory.CreateDirectory(dataPath); // Create if it doesn't exist
                //_faceRecognition = FaceRecognition.Create("./face_models"); // Adjust path
            }

            _engine = new TesseractEngine(dataPath, "eng+khm", EngineMode.Default);
            _logger = logger;
        }

        //public async Task<(bool Match, double Confidence)> CompareFacesAsync(Stream idImageStream, Stream selfieStream)
        //{
        //    try
        //    {
        //        using var idBitmap = new Bitmap(idImageStream);
        //        using var selfieBitmap = new Bitmap(selfieStream);

        //        using var idImage = FaceRecognition.LoadImage(idBitmap);
        //        using var selfieImage = FaceRecognition.LoadImage(selfieBitmap);

        //        var idFaces = _faceRecognition.FaceEncodings(idImage).ToList();
        //        var selfieFaces = _faceRecognition.FaceEncodings(selfieImage).ToList();

        //        if (!idFaces.Any() || !selfieFaces.Any())
        //        {
        //            _logger.LogWarning("No faces detected in one or both images.");
        //            return (false, 0.0);
        //        }

        //        var matchResult = _faceRecognition.CompareFace(idFaces.First(), selfieFaces.First());
        //        var confidence = matchResult ? 0.95 : 0.0; // Adjust threshold

        //        _logger.LogInformation("Face comparison completed. Match: {Match}, Confidence: {Confidence}", matchResult, confidence);
        //        return (matchResult, confidence);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Face comparison failed.");
        //        throw;
        //    }
        //}

        public async Task<(string Text, Dictionary<string, string> Fields)> ExtractTextAsync(Stream imageStream)
        {
            try
            {
                using var bitmap = SKBitmap.Decode(imageStream);
                if (bitmap == null)
                    throw new InvalidOperationException("Failed to decode image.");

                using var grayscale = new SKBitmap(bitmap.Width, bitmap.Height);
                using var canvas = new SKCanvas(grayscale);
                using var paint = new SKPaint
                {
                    ColorFilter = SKColorFilter.CreateColorMatrix(new float[]
                    {
                    0.33f, 0.33f, 0.33f, 0, 0,
                    0.33f, 0.33f, 0.33f, 0, 0,
                    0.33f, 0.33f, 0.33f, 0, 0,
                    0,     0,     0,     1, 0
                    })
                };
                canvas.DrawBitmap(bitmap, 0, 0, paint);

                using var stream = new MemoryStream();
                grayscale.Encode(stream, SKEncodedImageFormat.Png, 100);
                using var pix = Pix.LoadFromMemory(stream.ToArray());

                using var page = _engine.Process(pix);
                var text = page.GetText().Trim();

                var fields = new Dictionary<string, string>
            {
                { "FullName", ExtractField(text, @"Name:\s*(.+?)(?:\n|$)") },
                { "DateOfBirth", ExtractField(text, @"Date of Birth:\s*(\d{2}/\d{2}/\d{4})") },
                { "IdNumber", ExtractField(text, @"ID Number:\s*(\w+\d+\w*)") },
                { "Address", ExtractField(text, @"Address:\s*(.+?)(?:\n|$)") }
            };

                _logger.LogInformation("OCR completed. Text length: {Length}", text.Length);
                return (text, fields);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OCR processing failed.");
                throw;
            }
        }

        private string ExtractField(string text, string pattern)
        {
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return match.Success ? match.Groups[1].Value.Trim() : string.Empty;
        }
    }
}

