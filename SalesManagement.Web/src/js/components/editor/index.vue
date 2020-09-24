<template lang="html">
    <div class="card p-0 m-0 border-0 bg-none" v-if="isEditing">
        <div class="card-body p-0 m-0 border-0">
            <input class="form-control" v-model="newValue" />
        </div>
        <div class="card-footer p-0 m-0 border-0 bg-transparent">
            <button class="btn btn-sm btn-primary" type="button" v-on:click="update">
                <i class="fas icon-save"></i> {{ buttonUpdateText }}
            </button>
            <button class="btn btn-sm btn-danger" type="button" v-on:click="cancel">
                <i class="fas icon-ban"></i> {{ buttonCancelText }}
            </button>
        </div>
    </div>
    <div v-else class="w-100 h-100 position-relative" v-on:click="edit">{{ value }}</div>
</template>
<script src="./index.js"></script>