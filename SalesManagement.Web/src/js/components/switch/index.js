export default {
    name: 'dsoft-switch',
    props: {
        value: {
            type: Boolean,
            required: true
        },
        dOn: {
            type: String,
            default: 'On'
        },
        dOff: {
            type: String,
            default: 'Off'
        },
        dType: {
            type: String,
            default: 'default'
        },
        dPill: {
            type: Boolean,
            default: false
        },
        dOutline: {
            type: Boolean,
            default: false
        },
        dOutlineAlternative: {
            type: Boolean,
            default: false
        },
        dSize: {
            type: String,
            default: ''
        },
        dColor: {
            type: String,
            default: 'primary'
        }
    },
    data() {
        return {
            checked: this.value
        };
    },
    watch: {
        value(newVal) {
            this.checked = newVal;
        }
    },
    computed: {
        classes() {
            var classes = ['switch', 'switch-' + this.dType];
            if (this.dPill) {
                classes.push('switch-pill');
            }
            if (this.dSize !== '') {
                classes.push('switch-' + this.dSize);
            }
            var outline = 'switch-' + this.dColor;
            if (this.dOutline) {
                outline += '-outline';
                if (this.dOutlineAlternative) {
                    outline += '-alt';
                }
            }
            classes.push(outline);
            return classes.join(' ');
        }
    },
    methods: {
        checkboxChanged(e) {
            this.checked = e.currentTarget.checked;
            this.$emit('input', this.checked);
            this.$emit('toggle', this.checked);
        }
    }
};