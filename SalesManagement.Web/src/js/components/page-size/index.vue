<template>
    <select class="form-control d-none d-sm-block" v-model="PageSize" style="width:4rem">
        <option v-for="item in PageSizeItems">{{ item }}</option>
    </select>
</template>
<script src="./index.js"></script>