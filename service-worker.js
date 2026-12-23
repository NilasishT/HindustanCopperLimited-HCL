
const CACHE_VERSION = "dbim-v1";

const PAGE_CACHE = `${CACHE_VERSION}-pages`;
const STATIC_CACHE = `${CACHE_VERSION}-static`;

const OFFLINE_URL = "/offline.html";


// --------------------------------------------------
// INSTALL
// --------------------------------------------------

self.addEventListener("install", (event) => {

    event.waitUntil(
        caches.open(PAGE_CACHE)
            .then((cache) => cache.add(OFFLINE_URL))
            .then(() => self.skipWaiting())
    );

});



// --------------------------------------------------
// ACTIVATE
// --------------------------------------------------

self.addEventListener("activate", (event) => {

    event.waitUntil(

        caches.keys()

            .then((keys) => {

                return Promise.all(

                    keys.map((key) => {

                        if (
                            key.startsWith("dbim-") &&
                            key !== PAGE_CACHE &&
                            key !== STATIC_CACHE
                        ) {

                            return caches.delete(key);

                        }

                    })

                );

            })

            .then(() => self.clients.claim())

            .then(() => cacheInitialHomepage())

    );

});



// --------------------------------------------------
// EXCLUDED PAGES
// --------------------------------------------------

function isExcludedPage(path) {

    const excludedPaths = [
        "/account",
        "/manage",
        "/admin",
        "/login",
        "/logout"
    ];

    const lowerPath = path.toLowerCase();

    return excludedPaths.some((item) => {
        return lowerPath === item ||
            lowerPath.startsWith(item + "/");
    });

}


// --------------------------------------------------
// CHECK WHETHER A PAGE CAN BE CACHED
// --------------------------------------------------

function isApprovedPublicPage(path) {

    const approvedPages = [

        // =========================
        // HOME
        // =========================
        "/",
        "/HindiPage/Index",
        "/Home",
        "/Home/Index",
        "/Home/WebsitePolicies",

        // =========================
        // ENGLISH - PAGE CONTROLLER
        // =========================
        "/Page/CompanyProfile",
        "/Page/MinisterSecretary",
        "/Page/TheBoard",
        "/Page/ManagementPhilosophy",
        "/Page/ManagementKeyExecutives",
        "/Page/PlantsandOffices",
        "/Page/SalesOffices",
        "/Page/Career_new",
        "/Page/ExEmployeeCorner",
        "/Page/VisionandMission",
        "/Page/Achievements",

        // Business & Products
        "/Page/PriceCircular",
        "/Page/Feedback",
        "/Page/MarketingPolicy",
        "/Page/ContinuousCastCopperRod",
        "/Page/CopperCathode",
        "/Page/CopperConcentrate",
        "/Page/CopperSulpahte",
        "/Page/SulphuricAcid",
        "/Page/Reverts",
        "/Page/AnodeSlime",
        "/Page/NickelHydroxide",

        // Financial
        "/Page/TenYearsataGlance",
        "/Page/SalesVolume",
        "/Page/SalesRevenue",
        "/Page/ProductionReport",

        // Tender
        "/Page/TenderList",
        "/Page/LMETenderList",
        "/Page/BillServices",
        "/Page/Billpurchase",
        "/Page/ContractsPurchase",
        "/Page/IndependentExternalMonitor",
        "/Page/BlackListedVendors",

        // Investors
        "/Page/InvestorRelations",

        // News & Notices
        "/Page/Legal",
        "/Page/Other",
        "/Page/MOUwithGOI",
        "/Page/PressRelease",
        "/Page/CopperCommune",
        "/Page/HouseJournals",
        "/Page/PhotoGallery",
        "/Page/Announcement",

        // Footer
        "/Page/ArcrivedTenderList",
        "/Page/SiteMap",
        "/Page/ContactUs",
        "/Page/RelatedLink",

        // =========================
        // HINDI - HINDIPAGE CONTROLLER
        // =========================

        "/HindiPage/CompanyProfile",
        "/HindiPage/MinisterSecretary",
        "/HindiPage/TheBoard",
        "/HindiPage/ManagementPhilosophy",
        "/HindiPage/ManagementKeyExecutives",
        "/HindiPage/PlantsandOffices",
        "/HindiPage/SalesOffices",
        "/HindiPage/Career_new",
        "/HindiPage/ExEmployeeCorner",
        "/HindiPage/VisionandMission",
        "/HindiPage/Achievements",

        // Business & Products
        "/HindiPage/PriceCircular",
        "/HindiPage/Feedback",
        "/HindiPage/MarketingPolicy",
        "/HindiPage/ContinuousCastCopperRod",
        "/HindiPage/CopperCathode",
        "/HindiPage/CopperConcentrate",
        "/HindiPage/CopperSulpahte",
        "/HindiPage/SulphuricAcid",
        "/HindiPage/Reverts",
        "/HindiPage/AnodeSlime",
        "/HindiPage/NickelHydroxide",

        // Financial
        "/HindiPage/TenYearsataGlance",
        "/HindiPage/SalesVolume",
        "/HindiPage/SalesRevenue",
        "/HindiPage/ProductionReport",

        // Tender
        "/HindiPage/TenderList",
        "/HindiPage/LMETenderList",
        "/HindiPage/BillServices",
        "/HindiPage/Billpurchase",
        "/HindiPage/ContractsPurchase",
        "/HindiPage/IndependentExternalMonitor",
        "/HindiPage/BlackListedVendors",

        // Investors
        "/HindiPage/InvestorRelations",

        // News & Notices
        "/HindiPage/Legal",
        "/HindiPage/Other",
        "/HindiPage/MOUwithGOI",
        "/HindiPage/PressRelease",
        "/HindiPage/CopperCommune",
        "/HindiPage/HouseJournals",
        "/HindiPage/PhotoGallery",
        "/HindiPage/Announcement",

        // Hindi Footer
        "/HindiPage/SiteMap",
        "/HindiPage/ContactUs",
        "/HindiPage/RelatedLink",

        // =========================
        // SERVICES
        // =========================
        "/Services/TownOptions",

        // =========================
        // ENGLISH VIGILANCE
        // =========================
        "/Vigilance/Vigilance",
        "/Vigilance/Profile_of_CVO_HCL",
        "/Vigilance/Notice_Article",
        "/Vigilance/complaint",
        "/Vigilance/Status_Complaint",
        "/Vigilance/contactUs_Vigilance",

        // =========================
        // HINDI VIGILANCE
        // =========================
        "/HindiVigilance/Vigilance",
        "/HindiVigilance/HindiProfile_of_CVO_HCL",
        "/HindiVigilance/Notice_Article",
        "/HindiVigilance/complaint",
        "/HindiVigilance/Status_Complaint",
        "/HindiVigilance/contactUs_Vigilance",

        // =========================
        // VENDOR REGISTRATION
        // =========================
        "/VendorRegistration/New"

    ];

    if (!path) {
        return false;
    }

    // Normalize URL path
    const currentPath = path
        .split("?")[0]
        .split("#")[0]
        .replace(/\/+$/, "")
        .toLowerCase() || "/";

    return approvedPages.some(function (page) {

        const approvedPath = page
            .replace(/\/+$/, "")
            .toLowerCase() || "/";

        return currentPath === approvedPath;

    });

}




function canCachePage(request, response, url) {

    const cacheControl =
        response.headers.get("Cache-Control") || "";

    const vary =
        response.headers.get("Vary") || "";

    // Never cache sensitive or excluded routes.
    if (isExcludedPage(url.pathname)) {
        console.warn("[SW] Excluded page:", url.pathname);
        return false;
    }

    // Only explicitly approved public pages.
    if (!isApprovedPublicPage(url.pathname)) {
        console.warn("[SW] Page not approved for offline:", url.pathname);
        return false;
    }

    if (!response.ok || response.type !== "basic") {
        console.warn("[SW] Invalid response:", url.pathname);
        return false;
    }

    // Never override no-store.
    if (/no-store/i.test(cacheControl)) {
        console.warn("[SW] no-store prevents caching:", url.pathname);
        return false;
    }

    // Allow Vary: * only for the two public home-page routes.
    const normalizedPath =
        url.pathname.replace(/\/+$/, "") || "/";

    const isHomePage =
        normalizedPath === "/" ||
        normalizedPath.toLowerCase() === "/home";

    if (vary.trim() === "*" && !isHomePage) {
        console.warn("[SW] Vary * prevents caching:", url.pathname);
        return false;
    }

    // Query-string pages are not cached.
    if (url.search) {
        console.warn("[SW] Query URL not cached:", url.pathname);
        return false;
    }

    return true;
}



// --------------------------------------------------
// NORMALIZE PAGE CACHE KEY
// --------------------------------------------------

function getPageCacheKey(url) {

    const normalizedPath =
        url.pathname.replace(/\/+$/, "") || "/";

    return new Request(
        url.origin + normalizedPath,
        {
            method: "GET"
        }
    );

}


// --------------------------------------------------
// SAVE PAGE WITHOUT BREAKING NETWORK RESPONSE
// --------------------------------------------------


async function savePage(request, response, url) {

    try {

        if (!canCachePage(request, response, url)) {
            return;
        }

        const cache = await caches.open(PAGE_CACHE);

        const cacheKey = getPageCacheKey(url);

        let responseToCache = response.clone();

        const normalizedPath =
            url.pathname.replace(/\/+$/, "") || "/";

        const isHomePage =
            normalizedPath === "/" ||
            normalizedPath.toLowerCase() === "/home";

        // Remove Vary: * only from the cached copy
        // of the public home pages.
        if (
            isHomePage &&
            response.headers.get("Vary")?.trim() === "*"
        ) {

            const headers = new Headers(response.headers);

            headers.delete("Vary");

            responseToCache = new Response(
                response.clone().body,
                {
                    status: response.status,
                    statusText: response.statusText,
                    headers: headers
                }
            );

            console.log(
                "[SW] Vary removed from cached copy:",
                url.pathname
            );
        }

        await cache.put(
            cacheKey,
            responseToCache
        );

        console.log(
            "[SW] SUCCESSFULLY CACHED PAGE:",
            cacheKey.url
        );

    }
    catch (error) {

        console.error(
            "[SW] PAGE CACHE FAILED:",
            request.url,
            error
        );

    }

}



// --------------------------------------------------
// CACHE INITIAL HOMEPAGE
// --------------------------------------------------

async function cacheInitialHomepage() {

    try {

        const homepageURL = new URL(
            "/",
            self.location.origin
        );

        const request = new Request(
            homepageURL.href,
            {
                method: "GET",
                credentials: "same-origin"
            }
        );

        const response = await fetch(request);

        if (!response.ok || response.type !== "basic") {

            console.warn(
                "[SW] Initial homepage response invalid."
            );

            return;

        }

        await savePage(
            request,
            response,
            homepageURL
        );

        console.log(
            "[SW] Initial homepage cached successfully."
        );

    }
    catch (error) {

        console.warn(
            "[SW] Initial homepage caching failed:",
            error
        );

    }

}



// --------------------------------------------------
// HANDLE PAGE NAVIGATION
// --------------------------------------------------

async function handleNavigation(request, url) {

    try {

        // First try the actual server.
        const response = await fetch(request);

        // Save eligible pages.
        await savePage(request, response, url);

        // Always return the original server response.
        return response;

    }
    catch (networkError) {

        console.warn(
            "[SW] Network unavailable:",
            url.pathname
        );

        const pageCache = await caches.open(PAGE_CACHE);

        // Use normalized cache key.
        const cacheKey = getPageCacheKey(url);

        const cachedPage = await pageCache.match(cacheKey);

        if (cachedPage) {

            console.log(
                "[SW] SERVING CACHED PAGE:",
                cacheKey.url
            );

            return cachedPage;

        }

        // Show offline fallback.
        const offlinePage = await pageCache.match(OFFLINE_URL);

        if (offlinePage) {
            return offlinePage;
        }

        return new Response(
            "You are offline. Please try again when your connection is available.",
            {
                status: 503,
                headers: {
                    "Content-Type": "text/plain; charset=utf-8"
                }
            }
        );

    }

}


// --------------------------------------------------
// HANDLE STATIC FILES
// --------------------------------------------------

async function handleStaticResource(request) {

    try {

        // Online: fetch the latest resource.
        const response = await fetch(request);

        if (response.ok && response.type === "basic") {

            try {

                const cache = await caches.open(STATIC_CACHE);

                await cache.put(
                    request,
                    response.clone()
                );

            }
            catch (cacheError) {

                console.warn(
                    "[SW] Static cache error:",
                    request.url,
                    cacheError
                );

            }

        }

        return response;

    }
    catch (networkError) {

        // Offline: use previously cached resource.
        const cache = await caches.open(STATIC_CACHE);

        const cachedResource = await cache.match(request);

        if (cachedResource) {
            return cachedResource;
        }

        return new Response(
            "",
            {
                status: 503,
                statusText: "Resource unavailable offline"
            }
        );

    }

}


// --------------------------------------------------
// FETCH HANDLER
// --------------------------------------------------

self.addEventListener("fetch", (event) => {

    const request = event.request;

    // Only GET requests.
    if (request.method !== "GET") {
        return;
    }

    const url = new URL(request.url);

    // Only same-origin requests.
    if (url.origin !== self.location.origin) {
        return;
    }

    // Page navigation.
    if (request.mode === "navigate") {

        event.respondWith(
            handleNavigation(request, url)
        );

        return;
    }

    // Static files.
    const staticDestinations = [
        "style",
        "script",
        "image",
        "font"
    ];

    if (staticDestinations.includes(request.destination)) {

        event.respondWith(
            handleStaticResource(request)
        );

    }

});
