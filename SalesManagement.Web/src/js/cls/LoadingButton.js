import Language from './Language';

class Button {
    constructor(element) {
        this.$element = $(element);
        this.originalText = this.$element.html();
        this.loadingText = this.$element.data('loading-text') || "<i class='fa fa-spinner fa-spin'></i> " + Language.translate("Processing...");
    }
    loading(action) {
        this.$element.html(this.loadingText).prop('disabled', true);
        if (action) {
            $(action).prop('disabled', true);
        }
    }
    reset(action) {
        this.$element.html(this.originalText).prop('disabled', false);
        if (action) {
            $(action).prop('disabled', false);
        }
    }
}

export default {
    init($) {
        $.fn.button = function (state) {
            return this.each(function () {
                var $this = $(this);

                var button = $this.data('button');
                if (!button) {
                    button = new Button($this);
                    $this.data('button', button);
                }
                button[state]();
            });
        };
    }
};