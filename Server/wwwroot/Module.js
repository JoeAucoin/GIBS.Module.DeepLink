/* Module Script */
var GIBS = GIBS || {};

GIBS.DeepLink = GIBS.DeepLink || {};

GIBS.DeepLink.trackClick = function (endpoint) {
    if (!endpoint) {
        return;
    }

    var pingUrl = endpoint + (endpoint.indexOf('?') === -1 ? '?' : '&') + 't=' + Date.now();
    var img = new Image();
    img.src = pingUrl;
};

GIBS.DeepLink.initializeTracking = function () {
    if (GIBS.DeepLink._initialized) {
        return;
    }

    document.addEventListener('pointerdown', function (event) {
        var link = event.target.closest('a.module-tracked-link[data-track-url]');
        if (!link) {
            return;
        }

        if (link.dataset.clickTracked === '1') {
            return;
        }

        link.dataset.clickTracked = '1';
        setTimeout(function () { link.dataset.clickTracked = '0'; }, 1000);

        var endpoint = link.getAttribute('data-track-url');
        GIBS.DeepLink.trackClick(endpoint);
    }, true);

    GIBS.DeepLink._initialized = true;
};

GIBS.DeepLink.initializeTracking();