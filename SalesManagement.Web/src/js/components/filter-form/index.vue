<template>
    <div class="input-group">
        <input class="form-control input-group"
               v-bind:value="value"
               v-on:input="$emit('input', $event.target.value)"
               v-on:keypress.enter="search" />
        <div class="input-group-append">
            <button class="btn btn-outline-secondary" type="button"
                    v-bind:title="filterTitle"
                    v-on:click="toggleShow">
                <span class="fas icon-filter"></span>
            </button>
            <div class="dropdown-menu dropdown-menu-right" style="min-width: 458px;right: 0;left: auto"
                 v-bind:class="{'show': show}">
                <div class="form-body px-4 py-3">
                    <slot></slot>
                    <button class="btn btn-outline-primary"
                            v-bind:title="searchTitle"
                            v-on:click="search">
                        <i class="fas icon-search"></i>
                    </button>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
    export default {
        name: 'dsoft-filter-form',
        props: {
            value: {
                type: String,
                default: ''
            },
            filterTitle: {
                type: String,
                default: ''
            },
            searchTitle: {
                type: String,
                default: ''
            }
        },
        data() {
            return {
                show: false
            }
        },
        mounted() {
            window.addEventListener('click', this.hideOnOutsideClick, true);
            window.addEventListener('touchstart', this.hideOnOutsideClick, true);
        },
        beforeDestroy() {
            window.removeEventListener('click', this.hideOnOutsideClick, true);
            window.removeEventListener('touchstart', this.hideOnOutsideClick, true);
        },
        methods: {
            search() {
                this.$emit('search');
                this.show = false;
            },
            toggleShow() {
                if (this.show) {
                    this.show = false;
                } else {
                    this.show = true;
                }
            },
            hideOnOutsideClick(e) {
                let isOpen = !!this.show;
                let outsideClick = isOpen && !this.$el.contains(e.target);
                if (outsideClick) {
                    this.show = false;
                }
            }
        }
    }
</script>