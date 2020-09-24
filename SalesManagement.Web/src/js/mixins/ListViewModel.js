import Language from '../cls/Language';
import Api from '../cls/Api';

export default {
    created: function () {
        if (!this.$options.confirmModal) {
            this.$options.confirmModal = '#confirm-modal';
        }
    },
    data: function () {
        return {
            Items: [],
            Index: -1,
            PageSize: 10,
            PageIndex: 1,
            TotalPages: 0,
            TotalItems: 0,
            FormTitle: '',
            Item: this.$options.defaultItem
        };
    },
    mounted: function () {
        this.List();
    },
    computed: {
        Filters() {
            return {};
        },
        Message() {
            if (this.TotalItems <= 0) {
                return Language.translate('No results found');
            }
            var startIndex = (this.PageIndex - 1) * this.PageSize + 1;
            var endIndex = this.PageIndex * (this.PageSize > 0 ? this.PageSize : this.TotalItems);
            endIndex = endIndex <= this.TotalItems ? endIndex : this.TotalItems;
            return Language.translate('Showing results {0} - {1} of {2} | Page {3} of {4}', startIndex, endIndex, this.TotalItems, this.PageIndex, this.TotalPages);
        },
        PagingItems() {
            return [];
        }
    },
    watch: {
        Index(value) {
            if (value < 0 || value >= this.Items.length) {
                this.Item = $.extend(true, {}, this.$options.defaultItem || {});
            } else {
                this.Item = $.extend(true, {}, this.Items[this.Index]);
            }
        }
    },
    methods: {
        View(index) {
            this.Index = index;
            $(this.$options.viewModal).modal('show');
        },
        Edit(index) {
            this.Index = index;
            this.FormTitle = this.$options.formEditTitle;
            $(this.$options.editModal).modal('show');
        },
        Add() {
            this.Index = -1;
            this.FormTitle = this.$options.formAddTitle;
            $(this.$options.addModal).modal('show');
        },
        Reset() {
            if (this.Index === -1) {
                this.Index = 0;
                this.Index = -1;
                return;
            }
            var old = this.Index;
            this.Index = -1;
            this.Index = old;
        },
        Close() {
            this.Index = -1;
        },
        OnPageSizeChanged(size) {
            this.PageSize = size;
            this.PageIndex = 1;
            this.List();
        },
        ChangePage(index) {
            this.PageIndex = index;
            this.List();
        },
        Delete(index) {
            this.Index = index;
            $(this.$options.confirmModal).modal('show');
        },
        DeleteConfirmed(e) {
            $(e.target).button('loading');
            Api.post({
                url: this.$options.deleteUrl,
                context: this,
                data: { id: this.Item[this.$options.key] },
                success: function (data) {
                    if (typeof data === 'object') {
                        if (data.Success) {
                            this.List();
                        } else {
                            if (data.Errors) {
                                mainApp.Warning(null, data.Errors.join('<br/>'));
                            }
                        }
                    } else if (data) {
                        this.List();
                    }
                },
                complete: function () {
                    $(e.target).button('reset');
                    $(this.$options.confirmModal).modal('hide');
                }
            });
        },
        Search() {
            this.PageIndex = 1;
            this.List();
        },
        List() {
            var filters = this.Filters;
            filters.PageIndex = this.PageIndex;
            filters.PageSize = this.PageSize;
            Api.post({
                url: this.$options.listUrl,
                context: this,
                data: filters,
                success: function (data) {
                    this.Items = data.Items || [];
                    this.PageSize = data.PageSize;
                    this.PageIndex = data.PageIndex;
                    this.TotalPages = data.TotalPages;
                    this.TotalItems = data.TotalItems;
                }
            });
        }
    }
};