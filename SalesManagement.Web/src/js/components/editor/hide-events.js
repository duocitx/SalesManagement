module.exports = function createBodyClickListener(fn) {
    let isListening = false;

    function _onclick(e) {
        e.preventDefault();
        if (typeof fn === 'function') {
            fn(e);
        }
    }

    return {
        get isListening() {
            return isListening;
        },
        start(cb) {
            window.addEventListener('click', _onclick, true);
            isListening = true;
            if (typeof cb === 'function') {
                cb();
            }
        },
        stop(cb) {
            window.removeEventListener('click', _onclick, true);
            isListening = false;
            if (typeof cb === 'function') {
                cb();
            }
        }
    };
};