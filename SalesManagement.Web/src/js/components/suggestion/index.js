import Api from '../../cls/Api';

const defaultOptions = {
    placeholder: '',
    key: 'Id',
    items: [],
    isAjax: false,
    ajax: {
        url: null,
        method: 'GET',
        min_length: 1,
        data: {}
    }
};

export default {
    name: 'dsoft-suggestion',
    inheritAttributes: true,
    props: {
        options: {
            type: Object,
            default: {}
        },
        onSelectedItems: {
            type: Function
        },
        onSelectedItem: {
            type: Function
        },
        value: {
            type: [Array, Object]
        }
    },
    data() {
        var extendedOptions = Object.assign({}, defaultOptions, this.options);
        const multiple = Array.isArray(this.value);
        var selectedItems = this.value ? (multiple ? this.value : [this.value]) : [];
        return {
            extendedOptions,
            query: '',
            selectedItems,
            displayItems: [],
            showItems: false,
            activeItemIndex: -1,
            multiple
        }
    },
    watch: {
        query: function (newValue) {
            this.onQueryChanged(newValue);
        },
        value: {
            handler: function (newValue) {
                console.log('Value changed', newValue);
                this.selectedItems = newValue ? (this.multiple ? newValue : [newValue]) : [];
            },
            deep: true
        },
        options: {
            handler: function (newValue) {
                this.extendedOptions = Object.assign({}, defaultOptions, newValue);
            },
            deep: true
        }
    },
    methods: {
        hideItems() {
            setTimeout(() => {
                this.showItems = false;
            }, 150);
        },
        showResults() {
            this.onQueryChanged(this.query);
        },
        onKeyDown(e) {
            if (this.showItems == false) {
                this.showItems = true;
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
            const item = this.selectedItems[index];
            if (!item) {
                return;
            }
            this.$delete(this.selectedItems, index);
            this.displayItems.push(item);
        },
        selectItem(index) {
            let item = null
            if (typeof index === 'undefined') {
                if (this.activeItemIndex === -1) {
                    return
                }
                item = this.displayItems[this.activeItemIndex]
                index = this.activeItemIndex;
            } else {
                item = this.displayItems[index]
            }
            if (!item) {
                return
            }
            if (this.multiple === true) {
                this.selectedItems.push(item);
                if (typeof this.onSelectedItems === 'function') {
                    this.onSelectedItems(this.selectedItems);
                }
            } else {
                if (this.selectedItems.length > 0) {
                    this.displayItems = [...this.displayItems, ...this.selectedItems];
                }
                this.selectedItems = [item];
                if (typeof this.onSelectedItem === 'function') {
                    this.onSelectedItem(this.selectedItems[0]);
                }
            }
            this.$delete(this.displayItems, index);
            this.hideItems();
            this.query = '';
            this.activeItemIndex = -1;
        },
        highlightItem(directive) {
            if (this.displayItems.length === 0) {
                return;
            }
            let self = this;
            let selectedIndex = this.displayItems.findIndex((item, index) => {
                return index === self.activeItemIndex
            })
            if (selectedIndex === -1) {
                if (directive == 'down') {
                    selectedIndex = 0;
                } else {
                    selectedIndex = this.displayItems.length - 1;
                }
            } else {
                if (directive == 'down') {
                    selectedIndex++
                    if (selectedIndex === this.displayItems.length) {
                        selectedIndex = 0;
                    }
                } else {
                    selectedIndex--
                    if (selectedIndex < 0) {
                        selectedIndex = this.displayItems.length - 1;
                    }
                }
            }

            this.activeItemIndex = selectedIndex;
        },
        setItems(items) {
            this.displayItems = items;
            this.activeItemIndex = -1;
            this.showItems = true;
        },
        onQueryChanged(value) {
            this.displayItems = [];
            if (this.extendedOptions.isAjax) {
                if (!this.extendedOptions.ajax.url) {
                    return;
                }
                if (value.trim().length === this.extendedOptions.ajax.min_length) {
                    return;
                }
                var result = null;
                var indices = [];
                for (var i = 0, n = this.selectedItems.legnth; i < n; i++) {
                    indices.push(this.selectedItems[i][this.extendedOptions.key]);
                }
                var data = this.extendedOptions.ajax.data;
                data.q = value;
                data.n = indices;
                Api.ajax({
                    url: this.extendedOptions.ajax.url,
                    async: false,
                    type: this.extendedOptions.ajax.method,
                    data: data,
                    success: function (data) {
                        result = data;
                    }
                });
                if (typeof result === 'undefined' || typeof result === 'boolean' || result === null) {
                    return;
                }
                if (result instanceof Array) {
                    this.setItems(result);
                }
            } else {
                let self = this;
                var found = this.extendedOptions.items.filter(function (item) {
                    let selected = self.selectedItems.find(function (s) {
                        return s[self.extendedOptions.key] === item[self.extendedOptions.key];
                    });
                    if (selected) {
                        return false;
                    }
                    var exists = false;
                    for (var prop in item) {
                        if (prop !== self.extendedOptions.key) {
                            exists = item[prop].toLowerCase().includes(value.toLowerCase());
                            if (exists) {
                                break;
                            }
                        }
                    }
                    return exists;
                });
                this.setItems(found);
            }
        }
    }
};