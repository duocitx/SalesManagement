export default {
    name: 'fromNow',
    update: function (timestamp) {
        this.el.innerHTML = moment(timestamp).fromNow();
        if (!this.interval) {
            this.interval = setInterval(() => {
                this.el.innerHTML = moment(timestamp).fromNow();
            }, 1000);
        }
    },
    unbind: function () {
        if (this.interval) {
            clearInterval(this.interval);
            this.interval = 0;
        }
    }
};