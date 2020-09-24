import accounting from '../../vendor/accounting';

const languages = {
    'vi-VN': {
        symbol: 'đ',
        thousand: '.',
        decimal: ','
    },
    'en-US': {
        symbol: '$',
        thousand: ',',
        decimal: '.'
    },
    'en-GB': {
        symbol: '$',
        thousand: ',',
        decimal: '.'
    }
};

export default {
    name: 'dsoft-input-number',
    props: {
        precision: {
            type: Number,
            default: 0,
            required: false
        },
        language: {
            type: String,
            default: 'vi-VN',
            required: false
        },
        currency: {
            type: Boolean,
            default: false,
            required: false
        },
        value: {
            type: Number,
            default: 0,
            required: true
        },
        placeholder: {
            type: String,
            default: '',
            required: false
        },
        readOnly: {
            type: Boolean,
            default: false,
            required: false
        },
        readOnlyClass: {
            type: String,
            default: '',
            required: false
        },
        currencySymbolPosition: {
            type: String,
            default: 'prefix',
            required: false
        },
        minimum: {
            type: Number,
            default: 0,
            required: false
        },
        maximum: {
            type: Number,
            default: Number.MAX_SAFE_INTEGER,
            required: false
        }
    },
    model: {
        prop: 'value',
        event: 'input'
    },
    data() {
        var amount = this.format(this.value);
        return {
            amount
        };
    },
    watch: {
        value(newValue) {
            if (newValue < this.minimum) {
                this.$emit('input', this.minimum);
            } else if (newValue > this.maximum) {
                this.$emit('input', this.maximum);
            }
            else {
                this.amount = this.format(newValue);
            }
        },
        amount(newValue) {
            let value = this.unformat(newValue);
            if (value < this.minimum) {
                value = this.minimum;
            } else if (value > this.maximum) {
                value = this.maximum;
            }
            this.$emit('input', value);
            this.amount = this.format(value);
        }
    },
    methods: {
        format(value) {
            let setting = languages[this.language];
            if (this.currency) {
                let format = this.currencySymbolPosition === 'prefix' ? '%s %v' : '%v %s';
                return accounting.formatMoney(value, setting.symbol, this.precision, setting.thousand, setting.decimal, format);
            }
            return accounting.formatNumber(value, this.precision, setting.thousand, setting.decimal);
        },
        unformat(value) {
            return accounting.unformat(value, languages[this.language].decimal);
        }
    }
};