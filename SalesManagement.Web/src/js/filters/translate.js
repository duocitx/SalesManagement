import Language from '../cls/Language';
import accounting from '../vendor/accounting';

export default {
    name: "translate",
    filter: function (value, ...params) {
        if (value === 0) {
            return 0;
        }
        if (value === false) {
            return false;
        }
        if (!value) {
            return "";
        }
        for (var i = 0, n = params.length; i < n; i++) {
            if (!isNaN(params[i])) {
                params[i] = accounting.formatNumber(params[i], 0, '.', ',');
            }
        }
        return Language.translate(value, ...params);
    }
}