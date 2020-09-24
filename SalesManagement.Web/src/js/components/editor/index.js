var createBodyClickListener = require('./hide-events');

export default {
    name: 'dsoft-editor',
    props: {
        value: {
            type: String
        },
        buttonUpdateText: {
            type: String,
            default: 'Update'
        },
        buttonCancelText: {
            type: String,
            default: 'Cancel'
        }
    },
    data() {
        return {
            newValue: null,
            isEditing: false,
            bodyClickListener: createBodyClickListener((e) => {
                let isEditing = !!this.isEditing;
                let outsideClick = isEditing && !this.$el.contains(e.target);
                if (outsideClick) {
                    this.isEditing = false;
                }
            })
        };
    },
    methods: {
        edit: function () {
            if (this.isEditing) {
                this.isEditing = false;
            }
            this.newValue = this.value;
            this.isEditing = true;
            this.bodyClickListener.start();
            return this;
        },
        update: function () {
            this.$emit('update', {
                oldValue: this.value,
                newValue: this.newValue
            });
            this.cancel();
        },
        cancel: function () {
            if (!this.isEditing) {
                this.isEditing = true;
            }
            this.isEditing = false;
        }
    },
    watch: {
        isEditing(newValue, oldValue) {
            if (oldValue === true && newValue === false) {
                this.bodyClickListener.stop();
            }
        }
    }
};