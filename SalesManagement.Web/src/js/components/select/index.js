import Api from '../../cls/Api';
import { Array } from 'core-js';
var createBodyClickListener = require('./hide-events');

const defaultOptions = {
    key: 'Id',
    text: 'Title',
    items: [],
    ajax: {
        url: null,
        method: 'POST',
        page_size: 10,
        data: {}
    }
};

export default {
    name: 'dsoft-select',
    inheritAttributes: true,
    props: {
        options: {
            type: Object,
            default: () => { }
        },
        value: {
            required: true
        },
        placeholder: {
            type: String
        },
        required: {
            type: Boolean,
            default: () => false
        },
        excludes: {
            type: Array,
            default: () => []
        }
    },
    model: {
        event: 'change',
        prop: 'value'
    },
    data() {
        var extendedOptions = this.buildOptions(this.options);
        var is_multiple = Array.isArray(this.value);
        return {
            extendedOptions,
            is_multiple,
            query: '',
            displayItems: extendedOptions.items,
            showItems: false,
            activeItemIndex: -1,
            bodyClickListener: createBodyClickListener(
                (e) => {
                    let isOpen = !!this.showItems;

                    if (isOpen && e.keyCode === 27) {
                        this.showItems = false;
                        e.preventDefault();
                        e.stopPropagation();
                    }

                    let outsideClick = isOpen && !this.$el.contains(e.target);

                    if (outsideClick) {
                        this.showItems = false;
                    }
                }
            )
        };
    },
    computed: {
        selectedValues() {
            if (this.is_multiple) {
                return this.value;
            }
            if (this.value === null || this.value === undefined) {
                return [];
            }
            return [this.value];
        }
    },
    watch: {
        query(newValue) {
            this.onQueryChanged(newValue);
        },
        options: {
            handler(newValue) {
                this.extendedOptions = this.buildOptions(newValue);
                this.extendedOptions.ajax.page_index = 1;
                this.displayItems = this.extendedOptions.items;
                if (this.ajaxXHR) {
                    this.ajaxXHR.abort();
                }
                if (this.showItems) {
                    this.showOptions();
                }
            },
            deep: true
        },
        showItems(newVal, oldVal) {
            if (oldVal === true && newVal === false) {
                this.bodyClickListener.stop((e) => {
                });
            }
        },
        excludes() {
            this.extendedOptions.ajax.page_index = 1;
            if (this.ajaxXHR) {
                this.ajaxXHR.abort();
            }
            this.displayItems = [];
            this.filterItems(this.query);
        }
    },
    beforeMount() {
        this.onQueryChanged = Api.debounce(this.onQueryChanged, 100);
    },
    methods: {
        isSelected(item) {
            if (this.value === null || this.value === undefined) {
                return false;
            }
            if (this.is_multiple) {
                return this.value.some(v => {
                    return v[this.extendedOptions.key] === item[this.extendedOptions.key];
                });
            }
            return this.value[this.extendedOptions.key] === item[this.extendedOptions.key];
        },
        toggleShow() {
            if (!this.showItems) {
                this.showOptions();
            } else {
                this.showItems = false;
            }
        },
        showOptions() {
            if (this.showItems) {
                this.showItems = false;
            }
            this.showItems = true;
            setTimeout(() => {
                this.$refs.selectSearchControl.focus();
                if (this.extendedOptions.ajax.url && this.extendedOptions.ajax.page_index === 1) {
                    this.filterItems(this.query);
                }
            }, 10);
            this.bodyClickListener.start();
        },
        onKeyDown(e) {
            if (this.showItems === false) {
                this.showOptions();
            }
            switch (e.code) {
                case 'ArrowDown':
                    this.highlightItem('down');
                    e.preventDefault();
                    break;
                case 'ArrowUp':
                    this.highlightItem('up');
                    e.preventDefault();
                    break;
                case 'Enter':
                    this.selectItem();
                    e.preventDefault();
                    break;
                default:
                    return true;
            }
        },
        removeItem(index) {
            if (this.is_multiple) {
                var value = this.value;
                value.splice(index, 1);
                this.$emit('change', value);
            } else {
                this.$emit('change', null);
            }
        },
        selectItem(index) {
            let item = null;
            if (typeof index === 'undefined') {
                if (this.activeItemIndex === -1) {
                    return;
                }
                index = this.activeItemIndex;
            }
            item = this.displayItems[index];
            if (!item || this.isSelected(item)) {
                return;
            }
            var value = this.value;
            if (this.is_multiple) {
                value.push(item);
            } else {
                value = item;
            }
            this.$emit('change', value);
            this.showItems = false;
            this.activeItemIndex = -1;
        },
        highlightItem(directive) {
            if (this.displayItems.length === 0) {
                return;
            }
            let self = this;
            let selectedIndex = this.displayItems.findIndex((item, index) => {
                return index === self.activeItemIndex;
            });
            if (selectedIndex === -1) {
                if (directive === 'down') {
                    selectedIndex = 0;
                } else {
                    selectedIndex = this.displayItems.length - 1;
                }
            } else {
                if (directive === 'down') {
                    selectedIndex++;
                    if (selectedIndex === this.displayItems.length) {
                        selectedIndex = 0;
                    }
                } else {
                    selectedIndex--;
                    if (selectedIndex < 0) {
                        selectedIndex = this.displayItems.length - 1;
                    }
                }
            }

            this.activeItemIndex = selectedIndex;
        },
        setItems(items) {
            this.displayItems = items.filter((value) => {
                return !this.excludes.includes(value[this.extendedOptions.key]);
            });
            this.activeItemIndex = -1;
        },
        onQueryChanged(value) {
            this.extendedOptions.ajax.page_index = 1;
            if (this.ajaxXHR) {
                this.ajaxXHR.abort();
            }
            this.displayItems = [];
            this.filterItems(value);
            this.showOptions();
        },
        filterItems(value) {
            if (this.extendedOptions.ajax.url) {
                if (this.extendedOptions.ajax.page_index > 1 && !this.extendedOptions.ajax.load_more) {
                    return;
                }
                var result = null;
                var data = Object.assign({}, this.extendedOptions.ajax.data);
                data.query = value;
                data.pageIndex = this.extendedOptions.ajax.page_index;
                data.pageSize = this.extendedOptions.ajax.page_size;
                if (this.excludes) {
                    data.excludes = this.excludes;
                }
                this.ajaxXHR = Api.ajax({
                    context: this,
                    url: this.extendedOptions.ajax.url,
                    async: false,
                    type: this.extendedOptions.ajax.method,
                    data: data,
                    start: function () {
                        this.extendedOptions.ajax.is_loading = true;
                    },
                    stop: function () {
                        this.extendedOptions.ajax.is_loading = false;
                    },
                    success: function (data) {
                        result = data;
                    }
                });
                if (result !== null) {
                    if (result.Error) {
                        mainApp.Warning(null, result.Error);
                        return;
                    }
                    this.extendedOptions.ajax.page_index = this.extendedOptions.ajax.page_index + 1;
                    this.extendedOptions.ajax.load_more = false;
                    if (Array.isArray(result.Items)) {
                        this.extendedOptions.ajax.load_more = result.Items.length > 0 && result.Items.length === this.extendedOptions.ajax.page_size;
                        var items = [...this.displayItems, ...result.Items];
                        this.setItems(items);
                    }
                }
            } else {
                var found = this.extendedOptions.items.filter(this.extendedOptions.filter);
                this.setItems(found);
            }
        },
        buildOptions(options) {
            var extendedOptions = Object.assign({}, defaultOptions, options);
            extendedOptions.ajax = Object.assign({}, defaultOptions.ajax, options.ajax || {});
            if (options.ajax) {
                extendedOptions.ajax.data = Object.assign({}, defaultOptions.ajax.data, options.ajax.data || {});
            }
            if (typeof extendedOptions.filter !== 'function') {
                extendedOptions.filter = (item) => {
                    if (!this.query) {
                        return true;
                    }
                    return item[this.extendedOptions.text].toLowerCase().includes(this.query.toLowerCase());
                };
            }

            extendedOptions.ajax.page_index = 1;
            extendedOptions.ajax.load_more = false;
            extendedOptions.ajax.is_loading = false;

            if (extendedOptions.ajax.page_size < 7) {
                extendedOptions.ajax.page_size = 7;
            }

            return extendedOptions;
        },
        onScrollHandler(e) {
            if (!this.extendedOptions.ajax.url || this.extendedOptions.ajax.is_loading) {
                return;
            }
            var isEnd = e.currentTarget.scrollTop >= e.currentTarget.scrollHeight - e.currentTarget.offsetHeight;

            if (isEnd) {
                this.filterItems(this.query);
            }
        }
    }
};