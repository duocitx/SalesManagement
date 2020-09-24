<template>
    <div>
        <template v-for="field in fields">
            <component :is="'dsoft-' + field.type" :field="field" :data.sync="data[field.name]"></component>
        </template>
    </div>
</template>
<script>
    import Input from './elements/input.vue';
    import Textarea from './elements/textarea.vue';
    import Select from './elements/select.vue';

    export default {
        name: 'dsoft-form',
        components: {
            dsoftInput: Input,
            dsoftTextarea: Textarea,
            dsoftSelect: Select
        },
        props: {
            fields: { required: true },
            data: { required: true }
        }
    }
</script>