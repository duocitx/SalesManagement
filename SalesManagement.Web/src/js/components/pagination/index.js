import Language from '../../cls/Language';

export default {
    name: 'dsoft-pagination',
    props: {
        from: {
            type: Number,
            required: true
        },
        size: {
            type: Number,
            default: 5
        },
        total: {
            type: Number,
            required: true
        },
        current: {
            type: Number,
            default: 1
        }
    },
    data() {
        return {
            page: ''
        };
    },
    computed: {
        PageItems: function () {
            var items = [];
            var from = this.from;
            var end = this.from + this.size - 1;
            var isEndSetted = false;
            if (from < 1) {
                from = 1;
                end = this.size;
                isEndSetted = true;
            }
            else if (from > this.total) {
                from = this.total;
            }
            if (end > this.total) {
                end = this.total;
                if (!isEndSetted) {
                    from = end - this.size + 1;
                    if (from < 1) {
                        from = 1;
                    }
                }
            }

            if (from > 3) {
                items.push('...');
            } else {
                from = 1;
            }
            for (from; from <= end; from++) {
                items.push(from);
            }
            if (this.total - end > 3) {
                items.push('...');
            } else {
                for (from; from <= this.total; from++) {
                    items.push(from);
                }
            }
            return items;
        }
    },
    methods: {
        First() {
            this.$emit('change', 1);
        },
        Previous() {
            if (this.current === 1) {
                return;
            }
            this.$emit('change', this.current - 1);
        },
        Next() {
            if (this.current === this.total) {
                return;
            }
            this.$emit('change', this.current + 1);
        },
        Last() {
            this.$emit('change', this.total);
        },
        PageTitle(key, page) {
            return Language.translate(key, page);
        },
        GoToPage() {
            var p = parseInt(this.page);
            if (isNaN(p) || p < 1 || p > this.total) {
                this.page = '';
            }
            this.$emit('change', p);
        }
    }
};