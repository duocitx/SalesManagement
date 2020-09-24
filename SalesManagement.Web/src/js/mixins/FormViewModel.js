import Api from '../cls/Api';

export default {
    created: function () {
    },
    methods: {
        __Save: function (e, callback) {
            this.$validator.validateAll().then((result) => {
                if (result) {
                    $(e.target).button('loading');
                    Api.post({
                        url: this.$options.saveUrl,
                        context: this,
                        data: this.Item,
                        success: function (data) {
                            $(e.target).button('reset');
                            if (typeof callback === 'function') {
                                callback(data);
                            }
                        },
                        error: function (xhr) {
                            $(e.target).button('reset');
                            if (xhr.status === 400) {
                                this.errors = xhr.responseJSON;
                                for (var field in xhr.responseJSON) {
                                    this.errors.set(field, xhr.responseJSON[field]);
                                }
                            } else {
                                //showError();
                            }
                        }
                    });
                }
            });
        },
        Save: function (e) {
            var self = this;
            this.__Save(e, function (data) {
                if (data.Success) {
                    window.location.href = self.$options.baseUrl;
                } else {
                    if (data.Errors) {
                        mainApp.Warning(null, data.Errors.join('<br/>'));
                    }
                }
            });
        },
        SaveAndNew: function (e) {
            var self = this;
            this.__Save(e, function (data) {
                if (data.Success) {
                    window.location.href = self.$options.addUrl;
                } else {
                    if (data.Errors) {
                        mainApp.Warning(null, data.Errors.join('<br/>'));
                    }
                }
            });
        }
    }
};