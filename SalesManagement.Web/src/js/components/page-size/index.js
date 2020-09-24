const PageSizeItems = [5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 100];
export default {
    name: 'dsoft-page-size',
    props: {
        size: {
            type: Number,
            default: 10
        }
    },
    data: function () {
        return {
            PageSize: PageSizeItems.indexOf(this.size) === -1 ? 10 : this.size,
            PageSizeItems: PageSizeItems
        };
    },
    watch: {
        PageSize: function (val) {
            this.$emit('change', parseInt(val));
        }
    }
};