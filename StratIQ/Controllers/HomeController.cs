using Microsoft.AspNetCore.Mvc;
using StratIQ.Models;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace StratIQ.Controllers
{
    public class HomeController : Controller
    {
       //Views

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        

        //AI Endpoints

        /// <summary>
        /// Handles business problem analysis (Insurance + BPO focused)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Analyze([FromBody] BusinessRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Problem))
                return BadRequest("Please enter a business problem.");

            if (request.Problem.Trim().Length < 10)
                return BadRequest("Please provide more detail for meaningful analysis.");

            var prompt = $@"
You are an expert in Insurance BPO operations and financial services compliance in South Africa.

Analyze the following business problem and provide a structured consulting report.

Include:

### Problem Analysis
### Root Causes
### Operational Impact
### Risk & Compliance Considerations
### Process Improvement Recommendations
### Suggested Technologies (automation, AI, CRM, etc.)

Focus on efficiency, compliance, and real-world business impact.

Business Problem:
{request.Problem}
";

            var result = await CallOpenAIAsync(prompt);

            return Json(new BusinessResponse { Result = result });
        }

        /// <summary>
        /// Handles document (claims-style) analysis
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AnalyzeDocument()
        {
            if (Request.Form.Files.Count == 0)
                return BadRequest("Please upload a file.");

            var file = Request.Form.Files[0];

            if (file == null || file.Length == 0)
                return BadRequest("Uploaded file is empty.");

            var extension = Path.GetExtension(file.FileName).ToLower();

            if (extension != ".txt")
                return BadRequest("Only .txt files are supported.");

            string contentText;

            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                contentText = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrWhiteSpace(contentText) || contentText.Length < 10)
                return BadRequest("File content is too short or invalid.");

            var prompt = $@"
You are an Insurance BPO and compliance specialist.

Analyze the following insurance claim or operational document.

Identify:

### Key Information Extracted
### Red Flags / Potential Fraud Indicators
### Compliance Issues
### Operational Risks
### Recommended Actions

Focus on risk detection, accuracy, and process improvement.

Document:
{contentText}
";

            var result = await CallOpenAIAsync(prompt);

            return Json(new { result });
        }

        

        // OpenAI Helper

        /// <summary>
        /// Calls OpenAI API and handles failures gracefully
        /// </summary>
        private async Task<string> CallOpenAIAsync(string prompt)
        {
            try
            {
                // TEMP: Hardcoded key for development ONLY

                var apiKey = ""; //insert your api key 

                using var client = new HttpClient();

                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var requestBody = new
                {
                    model = "gpt-4.1-mini",
                    input = prompt
                };

                var response = await client.PostAsync(
                    "https://api.openai.com/v1/responses",
                    new StringContent(
                        JsonSerializer.Serialize(requestBody),
                        Encoding.UTF8,
                        "application/json"
                    )
                );

                // Handle API errors
                if (!response.IsSuccessStatusCode)
                {
                    var statusCode = (int)response.StatusCode;

                    if (statusCode == 429)
                        return GetFallbackResponse("Rate limit exceeded");

                    return GetFallbackResponse($"API error ({statusCode})");
                }

                var responseString = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(responseString);

                var result = doc.RootElement
                    .GetProperty("output")[0]
                    .GetProperty("content")[0]
                    .GetProperty("text")
                    .GetString();

                if (string.IsNullOrWhiteSpace(result))
                    return GetFallbackResponse("Empty AI response");

                return result;
            }
            catch (Exception ex)
            {
                return GetFallbackResponse(ex.Message);
            }
        }

        /// <summary>
        /// Fallback ensures demo always works even if API fails
        /// </summary>
        private string GetFallbackResponse(string reason)
        {
            return $@"
### Problem Analysis
The organization appears to be facing inefficiencies in claims processing or operational workflows.

### Root Causes
- Incomplete or inconsistent documentation
- Manual processing delays
- Lack of validation controls

### Operational Impact
- Increased processing time
- Poor customer satisfaction
- Higher operational costs

### Risk & Compliance Considerations
- Potential policy violations
- Risk of fraudulent claims
- Regulatory non-compliance

### Process Improvement Recommendations
- Implement automated validation checks
- Improve document verification workflows
- Introduce audit trails and tracking

### Suggested Technologies
- Claims management systems
- AI-based fraud detection
- Workflow automation tools

(Note: Fallback response used due to: {reason})
";
        }

       
    }
}