import accounting from '../vendor/accounting';

export default {
    name: 'number',
    filter: function (value, precision = 0, thousand = '.', decimal = ',') {
        if (value === undefined || value === null) {
            return '';
        }
        return accounting.formatNumber(value, precision, thousand, decimal);
    }
};