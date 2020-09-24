export default {
    name: 'time',
    filter: function (value, use24) {
        if (!value) {
            return '';
        }
        var date = moment(value);
        return date.isValid() ? date.format(use24 ? 'HH:mm' : 'hh:mm A') : '';
    }
};