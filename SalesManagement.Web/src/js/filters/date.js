export default {
    name: 'date',
    filter: function (value, format) {
        if (!value) {
            return '';
        }
        format = (format || '').replace(/[HhkaAmsSzTgwdGWEx]/, '');
        if (!format) {
            format = 'DD/MM/YYYY';
        }
        var date = moment(value);
        return date.isValid() ? date.format(format) : '';
    }
};