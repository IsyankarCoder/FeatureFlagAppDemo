using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.Mvc;

namespace FeatureFlagAppDemo.Controllers
{
    public class CheckoutController 
        : Controller
    {
        private readonly IFeatureManager _featureManager;
        public CheckoutController(IFeatureManager featureManager)
        {
            _featureManager = featureManager;
        }


        public async Task<IActionResult> Index()
        {
            if (await _featureManager.IsEnabledAsync("NewCheckout"))
            {
                return View("NewCheckout");
            }
            return View("OldCheckout");
        }

        [FeatureGate("NewCheckout")]
        public IActionResult NewCheckout()
        {
            return View();
        }
    }
}
