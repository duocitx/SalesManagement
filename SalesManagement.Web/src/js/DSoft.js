import VeeValidate from 'vee-validate';
import Popper from 'popper.js';

// Classes
import Language from './cls/Language';
import Button from './cls/LoadingButton';
import Api from './cls/Api';

// Components
import ContextMenu from './components/context-menu/index.vue';
import Switch from './components/switch/index.vue';
import PageSize from './components/page-size/index.vue';
import Pagination from './components/pagination/index.vue';
import DSoftEditor from './components/editor/index.vue';
import Suggestion from './components/suggestion/index.vue';
import Form from './components/form/index.vue';
import Clock from './components/clock/index.vue';
import Select from './components/select/index.vue';
import InputNumber from './components/input-number/index.vue';
import DateTimePicker from './components/datetime-picker/index.vue';
import FilterForm from './components/filter-form/index.vue';

// Directive
import FromNow from './directives/fromNow';

// Mixins
import ListMixin from './mixins/ListViewModel';
import FormMixin from './mixins/FormViewModel';

// Filters
import DateFilter from './filters/date';
import TimeFilter from './filters/time';
import DateTimeFilter from './filters/datetime';
import TranslateFilter from './filters/translate';
import Number from './filters/number';

const DSoft = {
    install(Vue) {
        // Components
        Vue.component(ContextMenu.name, ContextMenu);
        Vue.component(Switch.name, Switch);
        Vue.component(PageSize.name, PageSize);
        Vue.component(Pagination.name, Pagination);
        Vue.component(DSoftEditor.name, DSoftEditor);
        Vue.component(Suggestion.name, Suggestion);
        Vue.component(Form.name, Form);
        Vue.component(Clock.name, Clock);
        Vue.component(Select.name, Select);
        Vue.component(InputNumber.name, InputNumber);
        Vue.component(DateTimePicker.name, DateTimePicker);
        Vue.component(FilterForm.name, FilterForm);

        // Directives
        Vue.directive(FromNow.name, FromNow);

        // Filters
        Vue.filter(DateFilter.name, DateFilter.filter);
        Vue.filter(TimeFilter.name, TimeFilter.filter);
        Vue.filter(DateTimeFilter.name, DateTimeFilter.filter);
        Vue.filter(TranslateFilter.name, TranslateFilter.filter);
        Vue.filter(Number.name, Number.filter);
    },
    Mixins: {
        List: ListMixin,
        Form: FormMixin
    }
};

const formatFileSize = (size) => {
    const units = ['Byte', 'KB', 'MB', 'GB', 'TB', 'PB', 'EB', 'ZB', 'YB'];
    const threshold = 1024;
    size = Number(size) * threshold;
    const i = size === 0 ? 0 : Math.floor(Math.log(size) / Math.log(threshold));
    return `${(size / Math.pow(threshold, i)).toFixed(2) * 1} ${units[i]}`;
};

const messages = {
    _default: (field) => `Giá trị của ${Language.translate(field)} không đúng.`,
    after: (field, [target]) => `${Language.translate(field)} phải xuất hiện sau ${Language.translate(target)}.`,
    alpha_dash: (field) => `${Language.translate(field)} có thể chứa các kí tự chữ (A-Z a-z), số (0-9), gạch ngang (-) và gạch dưới (_).`,
    alpha_num: (field) => `${Language.translate(field)} chỉ có thể chứa các kí tự chữ và số.`,
    alpha_spaces: (field) => `${Language.translate(field)} chỉ có thế chứa các kí tự và khoảng trắng`,
    alpha: (field) => `${Language.translate(field)} chỉ có thể chứa các kí tự chữ.`,
    before: (field, [target]) => `${Language.translate(field)} phải xuất hiện trước ${Language.translate(target)}.`,
    between: (field, [min, max]) => `${Language.translate(field)} phải có giá trị nằm trong khoảng giữa ${min} và ${max}.`,
    confirmed: (field, [confirmedField]) => `${Language.translate(field)} khác với ${Language.translate(confirmedField)}.`,
    credit_card: (field) => `Đã điền ${Language.translate(field)} không chính xác.`,
    date_between: (field, [min, max]) => `${Language.translate(field)} phải có giá trị nằm trong khoảng giữa  ${min} và ${max}.`,
    date_format: (field, [format]) => `${Language.translate(field)} phải có giá trị dưới định dạng ${format}.`,
    decimal: (field, [decimals = '*'] = []) => `${Language.translate(field)} chỉ có thể chứa các kí tự số và dấu thập phân ${decimals === '*' ? '' : decimals}.`,
    digits: (field, [length]) => `Trường ${Language.translate(field)} chỉ có thể chứa các kí tự số và bắt buộc phải có độ dài là ${length}.`,
    dimensions: (field, [width, height]) => `${Language.translate(field)} phải có chiều rộng ${width} pixels và chiều cao ${height} pixels.`,
    email: (field) => `${Language.translate(field)} phải là một địa chỉ email hợp lệ.`,
    ext: (field) => `${Language.translate(field)} phải là một tệp.`,
    image: (field) => `Trường ${Language.translate(field)} phải là một ảnh.`,
    in: (field) => `${Language.translate(field)} phải là một giá trị.`,
    ip: (field) => `${Language.translate(field)} phải là một địa chỉ ip hợp lệ.`,
    max: (field, [length]) => `${Language.translate(field)} không thể có nhiều hơn ${length} kí tự.`,
    max_value: (field, [max]) => `${Language.translate(field)} phải nhỏ hơn hoặc bằng ${max}.`,
    mimes: (field) => `${Language.translate(field)} phải chứa kiểu tệp phù hợp.`,
    min: (field, [length]) => `${Language.translate(field)} phải chứa ít nhất ${length} kí tự.`,
    min_value: (field, [min]) => `${Language.translate(field)} phải lớn hơn hoặc bằng ${min}.`,
    not_in: (field) => `${Language.translate(field)} phải chứa một giá trị hợp lệ.`,
    numeric: (field) => `${Language.translate(field)} chỉ có thể có các kí tự số.`,
    regex: (field) => `${Language.translate(field)} có định dạng không đúng.`,
    required: (field) => `${Language.translate(field)} là bắt buộc.`,
    size: (field, [size]) => `${Language.translate(field)} chỉ có thể chứa tệp nhỏ hơn ${formatFileSize(size)}.`,
    url: (field) => `${Language.translate(field)} không phải là một địa chỉ URL hợp lệ.`
};

const locale = {
    name: 'vi',
    messages,
    attributes: {}
};

VeeValidate.Validator.localize({ [locale.name]: locale });

const validateConfiguration = {
    errorBagName: 'errors',
    fieldsBagName: 'formFields',
    delay: 0,
    locale: 'vi',
    dictionary: null,
    strict: true,
    classes: false,
    classNames: {
        touched: 'touched',
        untouched: 'untouched',
        valid: 'is-valid',
        invalid: 'is-invalid',
        pristine: 'pristine',
        dirty: 'dirty'
    },
    events: 'blur',
    inject: true,
    validity: false,
    aria: true,
    i18n: null,
    i18nRootKey: 'validations'
};

$.extend(true, $.fn.datetimepicker.defaults, {
    icons: {
        time: 'far icon-clock',
        date: 'far icon-calendar',
        up: 'fas icon-arrow-up',
        down: 'fas icon-arrow-down',
        previous: 'fas icon-chevron-left',
        next: 'fas icon-chevron-right',
        today: 'fas icon-calendar-check',
        clear: 'far icon-trash-alt',
        close: 'far icon-times-circle'
    }
});

Vue.use(DSoft);
Vue.use(VeeValidate, validateConfiguration);

moment.locale('vi');

Button.init($);

Api.initialize();

var popup = {
    open: function (url, title, w, h) {
        var dualScreenLeft = window.screenLeft !== undefined ? window.screenLeft : window.screenX;
        var dualScreenTop = window.screenTop !== undefined ? window.screenTop : window.screenY;
        var width = window.innerWidth ? window.innerWidth : document.documentElement.clientWidth ? document.documentElement.clientWidth : screen.width;
        var height = window.innerHeight ? window.innerHeight : document.documentElement.clientHeight ? document.documentElement.clientHeight : screen.height;
        var systemZoom = width / window.screen.availWidth;
        var left = (width - w) / 2 / systemZoom + dualScreenLeft;
        var top = (height - h) / 2 / systemZoom + dualScreenTop;
        window.open(url, title, 'toolbar=no,location=no,directories=no,status=no,menubar=no,resizable=no,scrollbars=no,copyhistory=no,width=' + w / systemZoom + ',height=' + h / systemZoom + ',top=' + top + ',left=' + left, true);
    }
};

window.Popper = Popper;
window.DSoft = DSoft;
window.Language = Language;
window.Api = Api;
window.popup = popup;

window.createApplication = function (options) {
    if (options.production) {
        $(window).on('contextmenu', function () {
            return false;
        });
        $(window).on('keydown', function (e) {
            if (
                e.key === 'F12' ||
                e.key === 'I' && e.ctrlKey === true && e.shiftKey === true ||
                e.key === 'u' && e.ctrlKey === true) {
                e.preventDefault();
                e.stopImmediatePropagation();
            }
        });
    }
    if (options.clock) {
        new Vue({
            el: options.clock.element,
            data: function () {
                return {
                    now: options.clock.now
                };
            }
        });
    }
    return new Vue({
        el: options.element,
        data: function () {
            return {
                Notices: [],
                Account: options.user,
                Token: '',
                Message: '',
                Notice: {
                    Title: 'Notice',
                    Message: '',
                    Type: 'default'
                }
            };
        },
        computed: {
            NoticeModalType: function () {
                return 'modal-' + this.Notice.Type;
            },
            NoticeButtonType: function () {
                if (this.Notice.Type === 'default') {
                    return 'btn-primary';
                }
                return 'btn-' + this.Notice.Type;
            }
        },
        methods: {
            Login: function (e) {
                this.$validator.validateAll().then((result) => {
                    if (result) {
                        $(options.login.button).button('loading');
                        this.Message = '';
                        Api.post({
                            context: this,
                            isLogin: true,
                            url: options.login.url,
                            data: { account: this.Account, token: this.Token },
                            success: function (response) {
                                $(options.login.button).button('reset');
                                if (!response.Success) {
                                    this.Message = response.Data;
                                    return;
                                }
                                $(options.login.modal).modal('hide');
                            },
                            error: function (xhr) {
                                $(options.login.button).button('reset');
                                if (xhr.status === 400) {
                                    this.errors = xhr.responseJSON;
                                    for (var field in xhr.responseJSON) {
                                        this.errors.set(field, xhr.responseJSON[field]);
                                    }
                                }
                            }
                        });
                    }
                });
            },
            ShowMessage: function (title, message) {
                this.Notice.Title = title || 'Notice';
                this.Notice.Message = message;
                this.Notice.Type = 'default';
                $(options.message.modal).modal('show');
            },
            Info: function (title, message) {
                this.Notice.Title = title || 'Info';
                this.Notice.Message = message;
                this.Notice.Type = 'primary';
                $(options.message.modal).modal('show');
            },
            Warning: function (title, message) {
                this.Notice.Title = title || 'Warning';
                this.Notice.Message = message;
                this.Notice.Type = 'warning';
                $(options.message.modal).modal('show');
            },
            Error: function (title, message) {
                this.Notice.Title = title || 'Error';
                this.Notice.Message = message;
                this.Notice.Type = 'danger';
                $(options.message.modal).modal('show');
            }
        }
    });
};