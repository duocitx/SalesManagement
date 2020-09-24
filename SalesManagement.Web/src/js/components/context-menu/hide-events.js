
module.exports = function createBodyClickListener(fn) {
    let isListening = false;

    /* === public api ========================================== */
    return {
        get isListening() {
            return isListening;
        },

        start(cb) {
            window.addEventListener('scroll', _onclick, true);
            window.addEventListener('click', _onclick, true);
            window.addEventListener('keyup', _onescape, true);
            isListening = true;
            if (typeof cb === 'function') cb();
        },

        stop(cb) {
            window.removeEventListener('scroll', _onclick, true);
            window.removeEventListener('click', _onclick, true);
            window.removeEventListener('keyup', _onescape, true);
            isListening = false;
            if (typeof cb === 'function') cb();
        }
    };

    /* === private helpers ===================================== */
    function _onclick(e) {
        e.preventDefault();
        if (typeof fn === 'function') fn(e);
    }

    function _onescape(e) {
        if (e.keyCode === 27) _onclick(e);
    }
};
