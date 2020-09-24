function debounce(func, wait, immediate) {
    var timeout;
    return function executedFunction() {
        var context = this;
        var args = arguments;
        var later = function () {
            timeout = null;
            if (!immediate) {
                func.apply(context, args);
            }
        };
        var callNow = immediate && !timeout;
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
        if (callNow) {
            func.apply(context, args);
        }
    };
}

export default {
    debounce,
    initialize() {
        $(document).ajaxStart(debounce(function () {
            $("#loading").show();
        }, 1000, true));

        $(document).ajaxStop(debounce(function () {
            $("#loading").hide();
        }, 1000, true));

        $('#login-modal, #message-modal').modal({
            backdrop: 'static',
            keyboard: false,
            focus: true,
            show: false
        });

        $(document).ajaxError(debounce(function (event, jqXHR, ajaxSettings, thrownError) {
            if (jqXHR.status === 401) {
                $('#login-modal').modal('show');
                return;
            }
            if (jqXHR.status === 403) {
                mainApp.Warning(null, thrownError);
                return;
            }
            if (jqXHR.status === 500) {
                mainApp.Error(null, thrownError);
                return;
            }
        }, 1000, true));
    },
    post(options) {
        options.method = 'POST';
        return this.ajax(options);
    },
    get(options) {
        options.method = 'GET';
        return this.ajax(options);
    },
    ajax(options) {
        if ($('#login-modal').hasClass('show') && !options.isLogin) {
            return false;
        }
        var extendedOptions = Object.assign({}, {
            dataType: 'json'
        }, options);
        extendedOptions.global = true;
        return $.ajax(extendedOptions);
    }
};