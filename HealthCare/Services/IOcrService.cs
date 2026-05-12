using System;
namespace HealthCare.Services
{
    public interface IOcrService
    {
        Task<(string Text, Dictionary<string, string> Fields)> ExtractTextAsync(Stream imageStream);
        //Task<(bool Match, double Confidence)> CompareFacesAsync(Stream idImageStream, Stream selfieStream);
    }
}

