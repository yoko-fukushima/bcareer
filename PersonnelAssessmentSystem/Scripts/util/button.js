let button = {};

button.getLinkFromBreadCrumb = function() {
    const links = $(".l-breadcrumb li a");
    if (links.length === 0) {
        return '#'
    } else if (links.length === 1) {
        return links[0].href;
    } else if (links.length >= 2) {
        return links[links.length - 1].href;
    }
};

button.backToBreadCrumb = function () {
    const link = button.getLinkFromBreadCrumb();
    window.location.href = link;
};

button.backToHistory = function () {
    history.back();
};