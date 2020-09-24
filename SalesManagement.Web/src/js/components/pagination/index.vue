<template>
    <ul class="pagination justify-content-start mb-0" v-if="PageItems.length > 1">
        <li class="d-none d-sm-block mr-2 mr-sm-4">
            <div class="input-group">
                <div class="input-group-append">
                    <span class="input-group-text">{{ PageTitle('Page') }}</span>
                </div>
                <input type="text" v-model="page" class="form-control" style="width:4rem" />
                <div class="input-group-prepend">
                    <button class="btn btn-outline-blue" v-on:click="GoToPage">
                        <span class="fas icon-arrow-right"></span>
                    </button>
                </div>
            </div>
        </li>
        <li class="page-item" v-bind:class="{disabled: current === 1}">
            <a class="page-link" href="#" v-on:click="First" :title="PageTitle('First page')">
                <span class="fas icon-fast-backward"></span>
            </a>
        </li>
        <li class="page-item" v-bind:class="{disabled: current === 1}">
            <a class="page-link" href="#" v-on:click="Previous" :title="PageTitle('Previous page')">
                <span class="fas icon-step-backward"></span>
            </a>
        </li>
        <li v-for="item in PageItems" class="page-item" v-bind:class="{active: item === current,  disabled: item === '...'}">
            <span v-if="item === '...'" class="page-link">{{ item }}</span>
            <a v-else class="page-link" href="#" v-on:click="$emit('change', item)" :title="PageTitle('Page {0}', item)">{{ item }}</a>
        </li>
        <li class="page-item" v-bind:class="{disabled: current === total}">
            <a class="page-link" href="#" v-on:click="Next" :title="PageTitle('Next page')">
                <span class="fas icon-step-forward"></span>
            </a>
        </li>
        <li class="page-item" v-bind:class="{disabled: current === total}">
            <a class="page-link" href="#" v-on:click="Last" :title="PageTitle('Last page')">
                <span class="fas icon-fast-forward"></span>
            </a>
        </li>
    </ul>
</template>
<script src="./index.js"></script>