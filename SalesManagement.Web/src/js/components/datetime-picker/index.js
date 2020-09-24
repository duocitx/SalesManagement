import events from './events';

export default {
    name: 'dsoft-datetime-picker',
    props: {
        value: {
            default: null,
            required: true,
            validator(value) {
                return value === null || value instanceof Date || typeof value === 'string' || value instanceof String || value instanceof moment;
            }
        },
        // http://eonasdan.github.io/bootstrap-datetimepicker/Options/
        config: {
            type: Object,
            default: () => ({})
        },
        /**
         * You can set this to true when component is wrapped in input-group
         * Note: inline and wrap mode wont work together
         */
        wrap: {
            type: Boolean,
            default: false
        }
    },
    data() {
        return {
            dp: null,
            // jQuery DOM
            elem: null,
            value: null
        };
    },
    computed: {
        inputValue: {
            get() {
                return moment(this.value).format(this.dp.format());
            },
            set(val) {
                let valueFormatted;
                if (val) {
                    valueFormatted = moment(val, this.dp.format()).toISOString(true);
                } else {
                    valueFormatted = moment().toISOString(true);
                }
                this.$emit('input', valueFormatted);
            }
        }
    },
    mounted() {
        // Return early if date-picker is already loaded
        /* istanbul ignore if */
        if (this.dp) return;
        // Handle wrapped input
        this.elem = jQuery(this.wrap ? this.$el.parentNode : this.$el);
        // Init date-picker
        this.elem.datetimepicker(this.config);
        // Store data control
        this.dp = this.elem.data('DateTimePicker');
        // Set initial value
        this.dp.date(moment(this.value));
        // Watch for changes
        this.elem.on('dp.change', this.onChange);
        // Register remaining events
        this.registerEvents();
    },
    watch: {
        /**
         * Listen to change from outside of component and update DOM
         *
         * @param {any} newValue new value changed
         */
        value(newValue) {
            this.dp && this.dp.date(this.inputValue || null, this.dp.format());
        },
        /**
         * Watch for any change in options and set them
         *
         * @param newConfig Object
         */
        config: {
            deep: true,
            handler(newConfig) {
                this.dp && this.dp.options(newConfig);
                this.dp.date(moment(this.inputValue, this.dp.format()));
            }
        }
    },
    methods: {
        /**
         * Update v-model upon change triggered by date-picker itself
         *
         * @param {any} event the model change event
         */
        onChange(event) {
            let formattedDate = event.date ? event.date.format(this.dp.format()) : null;
            this.inputValue = formattedDate;
        },
        /**
         * Emit all available events
         */
        registerEvents() {
            events.forEach((name) => {
                this.elem.on(`dp.${name}`, (...args) => {
                    this.$emit(`dp-${name}`, ...args);
                });
            });
        }
    },
    /**
     * Free up memory
     */
    beforeDestroy() {
        /* istanbul ignore else */
        if (this.dp) {
            this.dp.destroy();
            this.dp = null;
            this.elem = null;
        }
    }
};