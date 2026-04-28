using Microsoft.FeatureManagement;

namespace FeatureFlagAppDemo
{
    public class CheckoutService
    {
        private readonly IFeatureManager _featureManager;

        public CheckoutService(IFeatureManager featureManager)
        {
            _featureManager = featureManager;
        }

        public async Task<string> GetCheckoutVersion()
        {
            var enabled = await _featureManager.IsEnabledAsync("NewCheckout");
            Console.WriteLine($"NewCheckout: {enabled}");
            if (enabled)
                return "new";
            return "old";
        }

    }
}
