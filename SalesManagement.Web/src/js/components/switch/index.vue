<template lang="html">
    <label :class="classes">
        <input type="checkbox" class="switch-input" :checked="checked" @change="checkboxChanged($event)" />
        <span class="switch-slider" :data-checked="dOn" :data-unchecked="dOff"></span>
    </label>
</template>
<script src="./index.js"></script>