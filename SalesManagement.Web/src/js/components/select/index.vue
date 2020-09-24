<template>
    <div class="dsoft-select" v-bind:class="{'multiple': is_multiple}">
        <div class="select-control">
            <div class="form-control clearfix" @click.prevent="toggleShow">
                <template v-if="selectedValues.length > 0">
                    <div v-for="(selectedValue, index) in selectedValues" class="d-flex align-items-center" v-bind:class="{'border p-1 mb-1 mr-1 float-left': is_multiple}">
                        <div class="flex-grow-1">
                            <slot name="selected" :item="selectedValue">{{ selectedValue[extendedOptions.text] }}</slot>
                        </div>
                        <button class="close text-hover-danger ml-1" v-if="!required || is_multiple"
                                @click.stop.prevent="removeItem(index)"
                                ref="removeItemButton">
                            &times;
                        </button>
                    </div>
                </template>
                <div v-else class="text-muted">{{ placeholder }}</div>
            </div>
            <a class="show-options close" v-if="!is_multiple" @click.prevent="toggleShow">
                <i class="fas icon-chevron-up" v-if="showItems"></i>
                <i class="fas icon-chevron-down" v-else></i>
            </a>
        </div>
        <div class="select-options pb-2" v-show="showItems" @scroll="onScrollHandler">
            <div class="select-option-search m-2">
                <input type="text" class="form-control"
                       v-on:keydown="onKeyDown"
                       v-model="query" ref="selectSearchControl" :placeholder="extendedOptions.placeholder" />
            </div>
            <template v-if="displayItems.length > 0">
                <div class="select-option p-2" :key="item[extendedOptions.key]"
                     v-for="(item, index) in displayItems"
                     @click.prevent="selectItem(index)"
                     v-bind:class="{'active': activeItemIndex === index, 'selected': isSelected(item)}">
                    <slot name="item" :item="item">
                        {{ item[extendedOptions.text] }}
                    </slot>
                </div>
            </template>
            <div class="loading text-center" v-else-if="extendedOptions.ajax.is_loading">{{ 'Loading...' | translate }}</div>
            <template v-else>
                <div class="p-2">{{ 'No results found' | translate }}</div>
            </template>
        </div>
    </div>
</template>

<script src="./index.js"></script>