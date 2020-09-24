<template>
    <div v-bind:class="field.class">
        <label v-bind:for="id" v-bind:class="field.label_class">{{ field.label_text }} <span v-if="field.required" class="required">*</span></label>
        <select v-bind:id="id" v-bind:class="field.input_class" v-bind:placeholder="field.placeholder" v-model="data.value" v-bind:multiple="field.multiple">
            <option></option>
            <option v-for="option in field.options" :value="option.value">{{ option.text }}</option>
        </select>
    </div>
</template>
<script>
    export default {
        props: {
            field: { required: true },
            data: { required: true }
        },
        data() {
            return {
                id: null
            };
        },
        mounted() {
            this.id = this.field.name + '_' + this._uid;
        }
    };
</script>
