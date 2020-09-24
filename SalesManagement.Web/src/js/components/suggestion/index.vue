<template>
    <div class="suggestion">
        <div class="form-control d-flex flex-wrap" v-bind="$attrs">
            <div v-for="(item, index) in selectedItems" class="border p-2 m-1 d-flex align-items-center">
                <slot name="selected" :item="item">{{ item }}</slot>
                <button class="close text-hover-danger ml-1" @click.prevent="removeItem(index)">&times;</button>
            </div>
            <input type="text" class="flex-fill border-0"
                   v-on:keydown="onKeyDown"
                   v-on:blur="hideItems"
                   v-on:focus="showResults"
                   v-model="query"
                   :placeholder="extendedOptions.placeholder" />
        </div>
        <div class="list-group" v-show="displayItems.length > 0 && showItems === true">
            <button type="button" class="list-group-item list-group-item-action" :key="item[extendedOptions.key]"
                    v-for="(item, index) in displayItems"
                    @click.prevent="selectItem(index)"
                    v-bind:class="{'active': activeItemIndex === index}">
                <slot name="item" :item="item">
                    {{ item }}
                </slot>
            </button>
        </div>
    </div>
</template>

<script src="./index.js"></script>