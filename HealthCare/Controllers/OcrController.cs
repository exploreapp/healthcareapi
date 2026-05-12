//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using HealthCare.Models.response;
//using HealthCare.Services;
//using Microsoft.AspNetCore.Mvc;

//// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

//namespace HealthCare.Controllers
//{
//    //[ApiController]
//    [Route("api/[controller]")]
//    public class OcrController : ControllerBase
//    {
//        private readonly IOcrService _ocrService;
//        private readonly ILogger<OcrController> _logger;

//        public OcrController(IOcrService ocrService, ILogger<OcrController> logger)
//        {
//            _ocrService = ocrService;
//            _logger = logger;
//        }

//        [HttpPost("verify")]
//        [Consumes("multipart/form-data")]
//        public async Task<IActionResult> VerifyKyc([FromForm] IFormFile idDocument, [FromForm] IFormFile selfie)
//        {
//            if (idDocument == null || selfie == null)
//                return BadRequest("Both ID document and selfie are required.");

//            if (!idDocument.ContentType.StartsWith("image/") || !selfie.ContentType.StartsWith("image/"))
//                return BadRequest("Only image files (e.g., JPEG, PNG) are supported.");

//            try
//            {
//                using var idStream = idDocument.OpenReadStream();
//                var (rawText, fields) = await _ocrService.ExtractTextAsync(idStream);

//                idStream.Position = 0;
//                using var selfieStream = selfie.OpenReadStream();
//                //var (faceMatch, confidence) = await _ocrService.CompareFacesAsync(idStream, selfieStream);

//                //var result = new KycResult
//                //{
//                //    FullName = fields["FullName"],
//                //    DateOfBirth = fields["DateOfBirth"],
//                //    IdNumber = fields["IdNumber"],
//                //    Address = fields["Address"],
//                //    RawText = rawText,
//                //    FaceMatch = faceMatch,
//                //    FaceMatchConfidence = confidence
//                //};

//                return Ok();

//                //_logger.LogInformation("KYC verification completed for {IdFileName}, {SelfieFileName}", idDocument.FileName, selfie.FileName);
//                //return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "KYC verification failed for {IdFileName}, {SelfieFileName}", idDocument.FileName, selfie.FileName);
//                return StatusCode(500, $"Error: {ex.Message}");
//            }
//        }
//    }
//}

