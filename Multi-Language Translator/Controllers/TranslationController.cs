using Microsoft.AspNetCore.Mvc;
using LanguageTranslator.Models;
using LanguageTranslator.Services;

namespace LanguageTranslator.Controllers
{
    public class TranslationController : Controller
    {
        private readonly ITranslationService _translationService;

        public TranslationController(ITranslationService translationService)
        {
            _translationService = translationService;
        }

        public IActionResult Index()
        {
            var model = new TranslationRequest();
            ViewBag.Languages = _translationService.GetSupportedLanguages();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Translate(TranslationRequest request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Languages = _translationService.GetSupportedLanguages();
                return View("Index", request);
            }

            var result = await _translationService.TranslateTextAsync(request);

            ViewBag.Languages = _translationService.GetSupportedLanguages();
            ViewBag.TranslationResult = result;

            return View("Index", request);
        }
    }
}