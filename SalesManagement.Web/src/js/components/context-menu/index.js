var createBodyClickListener = require('./hide-events');

export default {
    name: 'dsoft-context-menu',
    props: {
        id: {
            type: String,
            default: 'default-context'
        }
    },
    data() {
        return {
            locals: {},
            align: 'left',
            top: 0,
            left: 0,
            visible: false,
            bodyClickListener: createBodyClickListener(
                (e) => {
                    let isOpen = !!this.visible;

                    if (isOpen && e.keyCode === 27) {
                        this.visible = false;
                        this.$emit('context-cancel', this.locals);
                        e.stopPropagation();
                    }

                    let outsideClick = isOpen && !this.$el.contains(e.target);

                    if (outsideClick) {
                        if (e.which !== 1 && e.type !== 'scroll') {
                            e.preventDefault();
                            e.stopPropagation();
                            return false;
                        } else {
                            this.visible = false;
                            this.$emit('context-cancel', this.locals);
                            e.stopPropagation();
                        }
                    } else {
                        this.visible = false;
                        this.$emit('context-close', this.locals);
                    }
                }
            )
        };
    },
    methods: {
        setPositionFromEvent(e) {
            e = e || window.event;

            const scrollingElement = document.scrollingElement || document.documentElement;

            if (e.pageX || e.pageY) {
                this.left = e.pageX;
                this.top = e.pageY - scrollingElement.scrollTop;
            } else if (e.clientX || e.clientY) {
                this.left = e.clientX + scrollingElement.scrollLeft;
                this.top = e.clientY + scrollingElement.scrollTop;
            }


            this.$nextTick(() => {
                const menu = this.$el;
                const minHeight = (menu.style.minHeight || menu.style.height).replace('px', '') || 32;
                const minWidth = (menu.style.minWidth || menu.style.width).replace('px', '') || 32;
                const scrollHeight = menu.scrollHeight || minHeight;
                const scrollWidth = menu.scrollWidth || minWidth;

                const largestHeight = window.innerHeight - scrollHeight - 25;
                const largestWidth = window.innerWidth - scrollWidth - 25;

                if (this.top > largestHeight) this.top = largestHeight;
                if (this.left > largestWidth) this.left = largestWidth;
            });
            return e;
        },

        open(e, data) {
            if (this.visible) this.visible = false;
            this.visible = true;
            this.$emit('context-open', this.locals = data || {});
            this.setPositionFromEvent(e);
            this.$el.setAttribute('tab-index', -1);
            this.bodyClickListener.start();
            return this;
        }
    },
    watch: {
        visible(newVal, oldVal) {
            if (oldVal === true && newVal === false) {
                this.bodyClickListener.stop((e) => {
                });
            }
        }
    }
};
