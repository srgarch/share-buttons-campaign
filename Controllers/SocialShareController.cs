using Sitecore.DependencyInjection;
using Sitecore.Marketing.Definitions;
using Sitecore.Marketing.Definitions.Campaigns;
using Sitecore.SecurityModel;
using Sitecore.Web;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace SergMedium.ShareButtonsCampaign.Controllers
{
    public class SocialShareController : Controller
    {
        private readonly IDefinitionManager<ICampaignActivityDefinition> _definitionManager;

        public SocialShareController() : this(ServiceLocator.ServiceProvider.GetDefinitionManagerFactory().GetDefinitionManager<ICampaignActivityDefinition>())
        {
        }

        private SocialShareController(IDefinitionManager<ICampaignActivityDefinition> definitionManager)
        {
            _definitionManager = definitionManager;
        }

        public ActionResult FacebookButton()
        {
            // Predefined campaign name.
            const string campaignName = "Shared on Facebook";

            // Some predefined guid for the campaign activity.
            var campaignActivityId = new Guid("{366D1A3D-7344-4878-8BEB-49F8FC02770E}");

            var facebookCampaign = EnsureCampaign(campaignActivityId, campaignName);

            var shareUrl = $"{WebUtil.GetServerUrl()}/?sc_camp={facebookCampaign.Id:N}";
            ViewBag.ShareUrl = shareUrl;
            return View();
        }

        public ActionResult LinkedinButton()
        {
            // Predefined campaign name.
            const string campaignName = "Shared on Linkedin";

            // Some predefined guid for the campaign activity.
            var campaignActivityId = new Guid("{5D41F1B4-76DD-4F3B-D10C-0C39506355EB}");

            var linkedinCampaign = EnsureCampaign(campaignActivityId, campaignName);

            var shareUrl = $"{WebUtil.GetServerUrl()}/?sc_camp={linkedinCampaign.Id:N}";
            ViewBag.ShareUrl = shareUrl;
            return View();
        }

        public ActionResult TwitterButton()
        {
            // Predefined campaign name.
            const string campaignName = "Shared on Twitter";

            // Some predefined guid for the campaign activity.
            var campaignActivityId = new Guid("{A9FAEF67-8CF5-4D41-D3D6-F745C4C981C5}");

            var twitterCampaign = EnsureCampaign(campaignActivityId, campaignName);

            var shareUrl = $"{WebUtil.GetServerUrl()}/?sc_camp={twitterCampaign.Id:N}";
            ViewBag.ShareUrl = shareUrl;
            return View();
        }

        private ICampaignActivityDefinition EnsureCampaign(Guid campaignActivityId, string campaignName)
        {
            // Try to get the campaign activity definition with the specified ID and culture.
            var campaignActivityDefinition = _definitionManager.Get(campaignActivityId, CultureInfo.GetCultureInfo("en"));

            if (campaignActivityDefinition != null)
            {
                // Campaign with the same ID and culture already exists, so we can update it or return.
                return campaignActivityDefinition;
            }

            // Create a new campaign activity definition with the specified ID, name, and culture.
            campaignActivityDefinition = new CampaignActivityDefinition(campaignActivityId, $"{campaignName}-{campaignActivityId}", CultureInfo.GetCultureInfo("en"), campaignName, DateTime.UtcNow, "sitecore\\admin");

            using (new SecurityDisabler())
            {
                _definitionManager.SaveAsync(campaignActivityDefinition).GetAwaiter().GetResult();
                _definitionManager.ActivateAsync(campaignActivityId).GetAwaiter().GetResult();
            }

            return campaignActivityDefinition;
        }
    }
}