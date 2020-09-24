<template>
    <div v-bind:class="field.class">
        <label v-bind:for="id" v-bind:class="field.label_class">{{ field.label_text }} <span v-if="field.required" class="required">*</span></label>
        <input v-bind:id="id" v-bind:class="field.input_class" v-bind:type="field.input_type" v-bind:placeholder="field.placeholder" v-model="data.value" />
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
