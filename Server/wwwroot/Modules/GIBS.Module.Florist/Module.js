/* Module Script */
var GIBS = GIBS || {};

if (GIBS.Florist && GIBS.Florist.observer) {
    GIBS.Florist.observer.disconnect();
}

GIBS.Florist = {
    titleElement: null,
    pageTitle: null,
    syncPageTitle: function () {
        var element = document.querySelector("[data-gibs-florist-page-title]");
        var title = element ? element.getAttribute("data-gibs-florist-page-title") : null;

        if (element !== this.titleElement || title !== this.pageTitle) {
            this.titleElement = element;
            this.pageTitle = title;
            if (title && title.trim()) {
                document.title = title;
            }
        }
    }
};

GIBS.Florist.observer = new MutationObserver(function () {
    GIBS.Florist.syncPageTitle();
});
GIBS.Florist.observer.observe(document.documentElement, {
    childList: true,
    subtree: true,
    attributes: true,
    attributeFilter: ["data-gibs-florist-page-title"]
});
GIBS.Florist.syncPageTitle();