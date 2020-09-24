export default {
    name: 'dsoft-clock',
    inheritAttributes: true,
    start: 0,
    interval: 0,
    props: ['value'],
    data() {
        let time = moment(this.value);
        return {
            time
        };
    },
    methods: {
        tick() {
            this.addTime(1, 's');
        },
        addTime(number, key) {
            var time = this.time.add(number, key);
            this.setTime(time);
        },
        setTime(time) {
            this.$set(this.time, time);
        }
    },
    beforeCreate: function () {
        this.start = moment();
    },
    mounted: function () {
        var milliseconds = moment.duration(moment().diff(this.start)).asMilliseconds();
        this.addTime(milliseconds, 'ms');
        this.interval = setInterval(this.tick, 1000);
    },
    destroyed: function () {
        clearInterval(this.interval);
    }
};