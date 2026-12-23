
using Hindustancopperlimited.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Web.Mvc;

namespace Hindustancopperlimited.Helpers
{
    public static class BreadcrumbConfig
    {
        private class PageInfo
        {
            public string CategoryEn { get; set; }
            public string CategoryHi { get; set; }

            public string GroupEn { get; set; }
            public string GroupHi { get; set; }

            public string TitleEn { get; set; }
            public string TitleHi { get; set; }
        }

        private static PageInfo P(
            string categoryEn,
            string categoryHi,
            string titleEn,
            string titleHi,
            string groupEn = null,
            string groupHi = null)
        {
            return new PageInfo
            {
                CategoryEn = categoryEn,
                CategoryHi = categoryHi,
                GroupEn = groupEn,
                GroupHi = groupHi,
                TitleEn = titleEn,
                TitleHi = titleHi
            };
        }

        // Controller/action based central configuration.
        // Hindi controllers are normalized before lookup.

        private static readonly Dictionary<string, PageInfo> Pages =
            new Dictionary<string, PageInfo>(
                StringComparer.OrdinalIgnoreCase)
        {
            // ==========================================
            // ABOUT HCL
            // ==========================================

            { "Page/CompanyProfile",
                P("About HCL", "एचसीएल के बारे में",
                  "Company Profile", "कंपनी प्रोफ़ाइल") },

            { "Page/MinisterSecretary",
                P("About HCL", "एचसीएल के बारे में",
                  "Minister & Secretary", "मंत्री एवं सचिव") },

            { "Page/TheBoard",
                P("About HCL", "एचसीएल के बारे में",
                  "The Board", "निदेशक मंडल") },

            { "Page/ManagementPhilosophy",
                P("About HCL", "एचसीएल के बारे में",
                  "Management Philosophy", "प्रबंधन दर्शन") },

            { "Page/ManagementKeyExecutives",
                P("About HCL", "एचसीएल के बारे में",
                  "Management Key Executives", "प्रबंधन के प्रमुख अधिकारी") },

            { "Page/PlantsandOffices",
                P("About HCL", "एचसीएल के बारे में",
                  "Plants", "संयंत्र") },

            { "Page/SalesOffices",
                P("About HCL", "एचसीएल के बारे में",
                  "Offices", "कार्यालय") },

            { "Page/Career_new",
                P("About HCL", "एचसीएल के बारे में",
                  "Career", "करियर") },

            { "Page/ExEmployeeCorner",
                P("About HCL", "एचसीएल के बारे में",
                  "Ex-Employee Corner", "पूर्व कर्मचारी अनुभाग") },

            { "Page/VisionandMission",
                P("About HCL", "एचसीएल के बारे में",
                  "Vision & Mission", "दृष्टि एवं मिशन") },

            { "Page/EmployeeSection",
                P("About HCL", "एचसीएल के बारे में",
                  "Employee Section", "कर्मचारी अनुभाग") },

            { "Page/Achievements",
                P("About HCL", "एचसीएल के बारे में",
                  "Achievements", "उपलब्धियाँ") },


            // ==========================================
            // BUSINESS & PRODUCT
            // ==========================================

            // Business Services

            { "Page/PriceCircular",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Price Circular", "मूल्य परिपत्र",
                  "Business Services", "व्यावसायिक सेवाएँ") },

            { "Spotbooking/Login",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Spot Booking", "स्पॉट बुकिंग",
                  "Business Services", "व्यावसायिक सेवाएँ") },

            { "Page/Feedback",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Feedback & Business", "प्रतिक्रिया एवं व्यवसाय",
                  "Business Services", "व्यावसायिक सेवाएँ") },

            { "Page/MarketingPolicy",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Marketing Policy", "विपणन नीति",
                  "Business Services", "व्यावसायिक सेवाएँ") },

            // Our Products

            { "Page/ContinuousCastCopperRod",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Continuous Cast Copper Rod", "कंटीन्यूअस कास्ट कॉपर रॉड",
                  "Our Products", "हमारे उत्पाद") },

            { "Page/CopperCathode",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Copper Cathode", "कॉपर कैथोड",
                  "Our Products", "हमारे उत्पाद") },

            { "Page/CopperConcentrate",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Copper Concentrate", "कॉपर सांद्र",
                  "Our Products", "हमारे उत्पाद") },

            { "Page/CopperSulpahte",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Copper Sulphate", "कॉपर सल्फेट",
                  "Our Products", "हमारे उत्पाद") },

            { "Page/SulphuricAcid",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Sulphuric Acid", "सल्फ्यूरिक अम्ल",
                  "Our Products", "हमारे उत्पाद") },

            { "Page/Reverts",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Reverts", "रिवर्ट्स",
                  "Our Products", "हमारे उत्पाद") },

            { "Page/AnodeSlime",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Anode Slime", "एनोड स्लाइम",
                  "Our Products", "हमारे उत्पाद") },

            { "Page/NickelHydroxide",
                P("Business & Product", "व्यवसाय एवं उत्पाद",
                  "Nickel Cathode", "निकल कैथोड",
                  "Our Products", "हमारे उत्पाद") },


            // ==========================================
            // FINANCIAL
            // ==========================================

            { "Page/TenYearsataGlance",
                P("Financial", "वित्तीय",
                  "10 Years at a Glance", "10 वर्ष एक नज़र में") },

            { "Page/SalesVolume",
                P("Financial", "वित्तीय",
                  "Sales Volume", "बिक्री मात्रा") },

            { "Page/SalesRevenue",
                P("Financial", "वित्तीय",
                  "Sales Revenue", "बिक्री राजस्व") },

            { "Page/ProductionReport",
                P("Financial", "वित्तीय",
                  "Production Report", "उत्पादन रिपोर्ट") },


            // ==========================================
            // TENDER
            // ==========================================

            { "Page/TenderList",
                P("Tender", "निविदा",
                  "Tender List", "निविदा सूची") },

            { "Page/LMETenderList",
                P("Tender", "निविदा",
                  "LME Tender List", "एलएमई निविदा सूची") },

            { "Page/BillServices",
                P("Tender", "निविदा",
                  "Bill Services", "बिल सेवाएँ") },

            { "Page/Billpurchase",
                P("Tender", "निविदा",
                  "Bill Purchase", "बिल क्रय") },

            { "VendorRegistration/New",
                P("Tender", "निविदा",
                  "Vendor Registration", "विक्रेता पंजीकरण") },

            { "VendorRegistration/login",
                P("Tender", "निविदा",
                  "Vendor Login", "विक्रेता लॉगिन") },

            { "Page/ContractsPurchase",
                P("Tender", "निविदा",
                  "Contracts Purchase", "अनुबंध क्रय") },

            { "Page/IndependentExternalMonitor",
                P("Tender", "निविदा",
                  "Independent External Monitor (IEM)",
                  "स्वतंत्र बाह्य निगरानीकर्ता (आईईएम)") },

            { "Page/BlackListedVendors",
                P("Tender", "निविदा",
                  "Black Listed Vendors", "काली सूची में डाले गए विक्रेता") },


            // ==========================================
            // INVESTORS
            // ==========================================

            { "Page/InvestorRelations",
                P("Investors", "निवेशक",
                  "Disclosures under Regulation 46 of the LODR",
                  "एलओडीआर के विनियम 46 के अंतर्गत प्रकटीकरण") },


            // ==========================================
            // NEWS & NOTICES
            // ==========================================

            // Notices

            { "Page/Legal",
                P("News & Notices", "समाचार एवं सूचनाएँ",
                  "Legal", "विधिक",
                  "Notices", "सूचनाएँ") },

            { "Page/Other",
                P("News & Notices", "समाचार एवं सूचनाएँ",
                  "Other Notices", "अन्य सूचनाएँ",
                  "Notices", "सूचनाएँ") },

            // News & Media

            { "Page/MOUwithGOI",
                P("News & Notices", "समाचार एवं सूचनाएँ",
                  "MOU with GOI", "भारत सरकार के साथ एमओयू",
                  "News & Media", "समाचार एवं मीडिया") },

            { "Page/PressRelease",
                P("News & Notices", "समाचार एवं सूचनाएँ",
                  "Press Release", "प्रेस विज्ञप्ति",
                  "News & Media", "समाचार एवं मीडिया") },

            { "Page/CopperCommune",
                P("News & Notices", "समाचार एवं सूचनाएँ",
                  "Copper Commune", "कॉपर कम्यून",
                  "News & Media", "समाचार एवं मीडिया") },

            { "Page/HouseJournals",
                P("News & Notices", "समाचार एवं सूचनाएँ",
                  "House Journals", "गृह पत्रिकाएँ",
                  "News & Media", "समाचार एवं मीडिया") },

            { "Page/PhotoGallery",
                P("News & Notices", "समाचार एवं सूचनाएँ",
                  "Photo Gallery", "फोटो गैलरी",
                  "News & Media", "समाचार एवं मीडिया") },

            { "Page/Announcement",
                P("News & Notices", "समाचार एवं सूचनाएँ",
                  "Announcements", "घोषणाएँ",
                  "News & Media", "समाचार एवं मीडिया") },


            // ==========================================
            // SERVICES
            // ==========================================

            { "Services/TownOptions",
                P("Services", "सेवाएँ",
                  "Town Administration", "नगर प्रशासन") },


            // ==========================================
            // VIGILANCE
            // ==========================================

            { "Vigilance/Vigilance",
                P("Vigilance", "सतर्कता",
                  "Vigilance Info", "सतर्कता जानकारी") },

            { "Vigilance/Profile_of_CVO_HCL",
                P("Vigilance", "सतर्कता",
                  "Profile of CVO HCL",
                  "मुख्य सतर्कता अधिकारी, एचसीएल का प्रोफ़ाइल") },

            { "Vigilance/Notice_Article",
                P("Vigilance", "सतर्कता",
                  "Notice / Articles", "सूचना / लेख") },

            { "Vigilance/complaint",
                P("Vigilance", "सतर्कता",
                  "Lodge Complaint", "शिकायत दर्ज करें") },

            { "Vigilance/Status_Complaint",
                P("Vigilance", "सतर्कता",
                  "Status of Complaint", "शिकायत की स्थिति") },

            { "Vigilance/login",
                P("Vigilance", "सतर्कता",
                  "Admin Login", "एडमिन लॉगिन") },

            { "Vigilance/contactUs_Vigilance",
                P("Vigilance", "सतर्कता",
                  "Contact Us", "संपर्क करें") },


            // ==========================================
            // FOOTER - USEFUL LINKS
            // ==========================================

            { "Page/ContactUs",
                P("Useful Links", "उपयोगी लिंक",
                  "Contact Us", "संपर्क करें") },

            { "Home/WebsitePolicies",
                P("Useful Links", "उपयोगी लिंक",
                  "Website Policies", "वेबसाइट नीतियाँ") },

            { "Page/RelatedLink",
                P("Useful Links", "उपयोगी लिंक",
                  "Related Links", "संबंधित लिंक") },

            { "Page/ArcrivedTenderList",
                P("Useful Links", "उपयोगी लिंक",
                  "Archives", "पुरालेख") },

            { "Page/SiteMap",
                P("Useful Links", "उपयोगी लिंक",
                  "Sitemap", "साइटमैप") }

        };


        // ==========================================
        // PUBLIC METHOD
        // ==========================================

        public static List<BreadcrumbItem> Get(
            string controller,
            string action,
            UrlHelper url,
            bool? hindiOverride = null)
        {
            var result = new List<BreadcrumbItem>();

            if (string.IsNullOrWhiteSpace(controller) ||
                string.IsNullOrWhiteSpace(action))
            {
                return result;
            }

            // Determine language.
            bool isHindi = hindiOverride ??
                (
                    controller.StartsWith(
                        "Hindi",
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    Thread.CurrentThread.CurrentUICulture
                        .TwoLetterISOLanguageName.Equals(
                            "hi",
                            StringComparison.OrdinalIgnoreCase)
                );

            // Normalize Hindi controller names.
            string normalizedController = controller;

            if (controller.StartsWith(
                "HindiPage",
                StringComparison.OrdinalIgnoreCase))
            {
                normalizedController = "Page";
            }
            else if (controller.StartsWith(
                "HindiVigilance",
                StringComparison.OrdinalIgnoreCase))
            {
                normalizedController = "Vigilance";
            }

            // Homepage should not show breadcrumbs.
            bool isHome =
                (
                    normalizedController.Equals(
                        "Home",
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    normalizedController.Equals(
                        "Page",
                        StringComparison.OrdinalIgnoreCase)
                )
                &&
                action.Equals(
                    "Index",
                    StringComparison.OrdinalIgnoreCase);

            if (isHome)
                return result;

            string homeTitle = isHindi
                ? "मुखपृष्ठ"
                : "Home";

            string homeUrl = isHindi
    ? url.Action("Index", "HindiPage")
    : url.Action("Index", "Home");

            result.Add(new BreadcrumbItem
            {
                Title = homeTitle,
                Url = homeUrl,
                IsClickable = true,
                IsCurrentPage = false
            });

            // Normalize special Hindi action name.
            string normalizedAction = action;

            if (action.Equals(
                "HindiProfile_of_CVO_HCL",
                StringComparison.OrdinalIgnoreCase))
            {
                normalizedAction = "Profile_of_CVO_HCL";
            }

            string key = normalizedController +
                         "/" + normalizedAction;

            PageInfo page;

            if (!Pages.TryGetValue(key, out page))
            {
                // Unknown pages are not assigned an
                // incorrect technical parent category.
                return result;
            }

            string category = isHindi
                ? page.CategoryHi
                : page.CategoryEn;

            string group = isHindi
                ? page.GroupHi
                : page.GroupEn;

            string title = isHindi
                ? page.TitleHi
                : page.TitleEn;

            // Main navigation category.
            result.Add(new BreadcrumbItem
            {
                Title = category,
                IsClickable = false,
                IsCurrentPage = false
            });

            // Dropdown subgroup, if available.
            if (!string.IsNullOrWhiteSpace(group))
            {
                result.Add(new BreadcrumbItem
                {
                    Title = group,
                    IsClickable = false,
                    IsCurrentPage = false
                });
            }

            // Current page.
            result.Add(new BreadcrumbItem
            {
                Title = title,
                IsClickable = false,
                IsCurrentPage = true
            });

            return result;
        }
    }
}
