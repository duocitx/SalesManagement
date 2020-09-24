import Api from './Api';

var _locale = 'vi-VN';

function getMessage(key) {
    var messages = localStorage.getItem("__DSOFT_MESSAGES");
    if (messages === null || messages === undefined) {
        messages = {};
        localStorage.setItem("__DSOFT_MESSAGES", JSON.stringify({}));
    } else {
        messages = JSON.parse(messages);
    }
    if (_locale in messages && key in messages[_locale]) {
        return messages[_locale][key];
    }
    var result = key;
    Api.get({
        url: '/system/translate/api/find',
        async: false,
        dataType: 'text',
        data: {
            culture: _locale,
            name: key
        },
        success: function (data) {
            result = data;
            if (!(_locale in messages)) {
                messages[_locale] = {};
            }
            messages[_locale][key] = result;
            localStorage.setItem("__DSOFT_MESSAGES", JSON.stringify(messages));
        }
    });
    return result;
}

export default {
    setLocale (locale) {
        _locale = locale;
    },
    translate (key, ...args) {
        return getMessage(key).replace(/{(\d+)}/g, function (match, number) {
            return typeof args[number] !== 'undefined' ? args[number] : match;
        });
    },
    clear() {
        localStorage.setItem("__DSOFT_MESSAGES", JSON.stringify({}));
    }
};