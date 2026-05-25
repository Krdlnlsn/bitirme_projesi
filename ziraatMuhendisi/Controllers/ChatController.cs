using System.Threading.Tasks;
using AgricultureChatbot.Application.Services;
using AgricultureChatbot.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace AgricultureChatbot.Controllers
{
    /// <summary>
    /// Teknik Şartname V2 – Bölüm 3 ve 4.1
    /// Ziraat Mühendisi API
    /// Sorumlu: Emirhan
    ///
    /// POST /api/chat
    /// Giriş : { "label": "domates_erken_yaniklik", "question": "Hangi ilacı kullanmalıyım?", "confidence": 0.94, "mode": "engineer" }
    /// Çıkış : { "answer": "...", "redirectToFarmer": false }
    ///
    /// mode = "engineer" → Ziraat Mühendisi (teknik, ilaç, tedavi)
    /// mode = "farmer"   → Çiftçi (pratik, geleneksel, sulama, hasat vb.)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ChatController : ControllerBase
    {
        private readonly AgricultureChatbotService _chatbotService;

        public ChatController(AgricultureChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        /// <summary>
        /// Görüntü modeli çıktısına (label + confidence) ve kullanıcı sorusuna göre
        /// seçilen persona'dan (Ziraat Mühendisi veya Çiftçi) yanıt döndürür.
        /// </summary>
        /// <param name="request">Label, Question, Confidence, Mode</param>
        /// <returns>{ "answer": "...", "redirectToFarmer": bool }</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ChatAnswer), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Post([FromBody] ChatRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            ChatAnswer answer;

            if (string.Equals(request.Mode, "farmer", System.StringComparison.OrdinalIgnoreCase))
                answer = await _chatbotService.GetFarmerAnswerAsync(request);
            else
                answer = await _chatbotService.GetEngineerAnswerAsync(request);

            return Ok(answer);
        }
    }
}
