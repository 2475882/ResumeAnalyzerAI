using Microsoft.AspNetCore.Http;

namespace ResumeAnalyzerAI.Models
{
	public class ResumeUploadModel
	{
		public IFormFile? ResumeFile { get; set; }
	}
}
