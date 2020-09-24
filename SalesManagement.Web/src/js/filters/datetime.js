export default {
    name: 'datetime',
    filter: function (value, format) {
        if (!value) {
            return '';
        }
        var date = moment(value);
        return date.isValid() ? date.format(format || 'DD/MM/YYYY HH:mm:ss') : '';
    }
}